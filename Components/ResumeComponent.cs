using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;

namespace ClassSlideSync.Plugin.Components;

/// <summary>
/// CI 主界面上的「课件续页」小组件（2026-11-29）。
///
/// 造型照 CSH 原版悬浮卡的紧凑态来：左边一根强调色竖条 + 大页码，右边科目与「共 N 页 · 课次时间」，
/// 卡片底色跟 CI 主题走（浅色近白、深色近黑），不再是一块灰 chip。
///
/// 数据一律来自 ClassSoftwareHub 的本机接口，这里只负责画。
/// </summary>
[ComponentInfo("a7e4b9c1-2d58-4f36-8b90-6c1d3e5f7a24", "课件续页",
    "\uE8A5", "显示 ClassSoftwareHub 里的课件页码、剩余时间与放映状态。")]
public class ResumeComponent : ComponentBase
{
    private readonly Border _root = new();
    private readonly Border _accent = new() { Width = 3, CornerRadius = new CornerRadius(2) };
    private readonly TextBlock _pageNo = new();
    private readonly TextBlock _subject = new();
    private readonly TextBlock _meta = new();

    private readonly CshClient _csh = new();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(900) };

    private Color _accentColor = Color.FromRgb(0x00, 0x67, 0xC0);

    public ResumeComponent()
    {
        _pageNo.FontSize = 16;
        _pageNo.FontWeight = FontWeight.Bold;
        _pageNo.VerticalAlignment = VerticalAlignment.Center;
        _pageNo.MinWidth = 18;
        _pageNo.TextAlignment = TextAlignment.Center;

        _subject.FontSize = 12;
        _subject.FontWeight = FontWeight.SemiBold;
        _subject.TextTrimming = TextTrimming.CharacterEllipsis;

        _meta.FontSize = 10.5;
        _meta.Opacity = 0.62;
        _meta.TextTrimming = TextTrimming.CharacterEllipsis;

        var text = new StackPanel
        {
            Spacing = 1,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(6, 0, 0, 0),
            Children = { _subject, _meta },
        };

        var left = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 5,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { _accent, _pageNo },
        };

        var body = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*"),
            VerticalAlignment = VerticalAlignment.Stretch,
        };
        Grid.SetColumn(left, 0);
        Grid.SetColumn(text, 1);
        body.Children.Add(left);
        body.Children.Add(text);

        _root.Padding = new Thickness(2, 0, 2, 0);
        _root.Margin = new Thickness(0);
        _root.Background = Brushes.Transparent;
        _root.BorderThickness = new Thickness(0);
        _root.CornerRadius = new CornerRadius(8);
        _root.Child = body;
        _root.MinWidth = 0;
        _root.HorizontalAlignment = HorizontalAlignment.Stretch;
        _root.VerticalAlignment = VerticalAlignment.Stretch;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        Content = _root;

        _pageNo.Text = "–";
        _subject.Text = "课件续页";
        _meta.Text = "CSH 未运行";

        ApplyTheme();
        _root.SizeChanged += (_, _) => ApplyTheme();

        AttachedToVisualTree += (_, _) => { ApplyTheme(); _timer.Start(); Refresh(); };
        DetachedFromVisualTree += (_, _) => _timer.Stop();
        _timer.Tick += (_, _) => Refresh();
    }

    /// <summary>底色/文字跟随 CI 主题；强调色优先用 CSH 给的（和原版悬浮卡一致）。</summary>
    private void ApplyTheme()
    {
        var dark = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;

        // 底色交给 CI 自己的组件卡；这里只决定文字/强调色

        var fg = dark ? Colors.White : Color.FromRgb(0x1A, 0x1A, 0x1A);
        _subject.Foreground = new SolidColorBrush(fg);
        _meta.Foreground = new SolidColorBrush(fg);
        _accent.Background = new SolidColorBrush(_accentColor);
        _pageNo.Foreground = new SolidColorBrush(_accentColor);
    }

    private void Refresh()
    {
        try
        {
            var s = _csh.GetStatus();

            if (!s.Ok)
            {
                _pageNo.Text = "–";
                _subject.Text = "课件续页";
                _meta.Text = "CSH 未运行";
                return;
            }

            if (!string.IsNullOrWhiteSpace(s.Accent) && Color.TryParse(s.Accent, out var c))
            {
                _accentColor = c;
                ApplyTheme();
            }

            _pageNo.Text = s.Total > 0 ? s.Slide.ToString() : "–";
            _subject.Text = s.Title;

            var parts = new System.Collections.Generic.List<string>();
            if (s.Total > 0) parts.Add($"共 {s.Total} 页");
            if (!string.IsNullOrEmpty(s.Time)) parts.Add(s.Time);
            parts.Add(s.Playing ? "放映中" : "等待放映");
            _meta.Text = string.Join(" · ", parts);
        }
        catch { }
    }
}
