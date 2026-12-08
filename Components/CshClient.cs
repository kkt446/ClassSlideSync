using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace ClassSlideSync.Plugin.Components;

/// <summary>
/// 与 ClassSoftwareHub 本机的课件续页接口打交道。
///
/// 地址与令牌都从 CSH 落在 <c>%LOCALAPPDATA%\ClassSoftwareHub\slidesync\SyncSettings.json</c>
/// 里的 <c>ApiPort</c> / <c>ApiToken</c> 读 —— 插件不自己算命，也不写那个文件。
///
/// ⚠️ 刻意**不引 System.Text.Json**：CI 插件包里带的是 net8 运行时的 8.0 版，
/// 而 PluginSdk 拉进来的是 9.0，两者一混就 FileNotFound（第一版就是这么崩的）。
/// 这里只取几个扁平字段，用正则足够，还能少一个依赖。
/// </summary>
internal sealed class CshClient
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(3) };
    private string _base = "";
    private string _token = "";

    public sealed record Snapshot(bool Ok, bool Playing, int Slide, int Total, string Subject, string File, string Time, string Accent)
    {
        public static readonly Snapshot Empty = new(false, false, 0, 0, "", "", "", "");
        public string Title => !string.IsNullOrWhiteSpace(Subject) ? Subject
            : !string.IsNullOrWhiteSpace(File) ? Path.GetFileNameWithoutExtension(File)
            : "课件续页";
        public string PageText => Total > 0 ? $"{Slide} / {Total} 页" : "页码未知";
    }

    private void RefreshEndpoint()
    {
        try
        {
            var file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ClassSoftwareHub", "slidesync", "SyncSettings.json");
            if (!File.Exists(file)) { _base = ""; _token = ""; return; }

            var text = File.ReadAllText(file);
            var port = 47822;
            var m = Regex.Match(text, "\"ApiPort\"\\s*:\\s*(\\d+)");
            if (m.Success && int.TryParse(m.Groups[1].Value, out var pv) && pv >= 1024 && pv <= 65535) port = pv;

            var t = Regex.Match(text, "\"ApiToken\"\\s*:\\s*\"([^\"]*)\"");
            _base = "http://127.0.0.1:" + port;
            _token = t.Success ? t.Groups[1].Value : "";
        }
        catch { _base = ""; _token = ""; }
    }

    public Snapshot GetStatus()
    {
        RefreshEndpoint();
        if (_base.Length == 0) return Snapshot.Empty;

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, _base + "/api/slidesync/status");
            req.Headers.TryAddWithoutValidation("X-Api-Token", _token);
            using var resp = _http.Send(req);
            if (!resp.IsSuccessStatusCode) return Snapshot.Empty;

            var json = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();

            var lessonTime = "";
            var lesson = Regex.Match(json, "\"lesson\"\\s*:\\s*\\{(.*?)\\}", RegexOptions.Singleline);
            if (lesson.Success)
            {
                var tm = Regex.Match(lesson.Groups[1].Value, "\"time\"\\s*:\\s*\"([^\"]*)\"");
                if (tm.Success) lessonTime = tm.Groups[1].Value;
            }

            var accent = "";
            var look = Regex.Match(json, "\"appearance\"\\s*:\\s*\\{(.*?)\\}", RegexOptions.Singleline);
            if (look.Success)
            {
                var am = Regex.Match(look.Groups[1].Value, "\"accent\"\\s*:\\s*\"(#?[0-9A-Fa-f]{3,8})\"");
                if (am.Success) accent = am.Groups[1].Value.StartsWith("#") ? am.Groups[1].Value : "#" + am.Groups[1].Value;
            }

            return new Snapshot(
                Ok: json.Contains("\"ok\":true"),
                Playing: json.Contains("\"playing\":true"),
                Slide: IntOf(json, "slide"),
                Total: IntOf(json, "total"),
                Subject: StrOf(json, "subject"),
                File: StrOf(json, "file"),
                Time: lessonTime,
                Accent: accent);
        }
        catch { return Snapshot.Empty; }
    }

    /// <summary>「续页」：CSH 那边有完整状态机，这里只发一个动词。</summary>
    public bool Resume()
    {
        RefreshEndpoint();
        if (_base.Length == 0) return false;
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, _base + "/api/slidesync/resume");
            req.Headers.TryAddWithoutValidation("X-Api-Token", _token);
            req.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            using var resp = _http.Send(req);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    private static int IntOf(string json, string name)
    {
        var m = Regex.Match(json, "\"" + name + "\"\\s*:\\s*(-?\\d+)");
        return m.Success && int.TryParse(m.Groups[1].Value, out var v) ? v : 0;
    }

    private static string StrOf(string json, string name)
    {
        var m = Regex.Match(json, "\"" + name + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
        return m.Success ? Regex.Unescape(m.Groups[1].Value) : "";
    }
}
