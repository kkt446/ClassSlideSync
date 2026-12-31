# 课件续页

**记住每份课件讲到第几页。下次打开同一份课件，点一下就从那一页接着讲。**

[![课件续页：上次停在哪，就从哪接着讲（ClassIsland 插件）](images/cover.jpg)](https://www.bilibili.com/video/BV19Xng6uEWf)

▶ 点开上图看演示（B 站，28 秒）

支持 PowerPoint、WPS 演示、希沃白板 ｜ 需要 ClassIsland 2.1.0.1 及以上（含 2.2 预览） ｜ Windows 10 及以上 / Linux x64 ｜ 只在本地记，不联网

## 下载插件

ClassIsland 2.1.x 和 2.2 预览用的是两代 Avalonia（11 / 12），程序二进制不通用，所以按宿主任选一个包导入即可：

| 你的 ClassIsland | 下载 |
| --- | --- |
| 2.2 预览（2.1.2.0） | [ClassSlideSync.Plugin.net10.cipx · 最新版](https://github.com/KKT446/ClassSlideSync/releases/latest/download/ClassSlideSync.Plugin.net10.cipx) |
| 2.1.x（2.1.0.1 及以上，Windows / Linux 同一个包） | [ClassSlideSync.Plugin.cipx · 最新版](https://github.com/KKT446/ClassSlideSync/releases/latest/download/ClassSlideSync.Plugin.cipx) |

> Linux 上还要按 `tools/linux-adapters/` 装一个页码适配器。

> 还没装 ClassIsland 的话：去 [ClassIsland Releases · latest](https://github.com/ClassIsland/ClassIsland/releases/latest) 下 Windows 的 `ClassIsland_app_windows_x64_full_folder.zip`，或 Linux 的 `ClassIsland_app_linux_x64_selfContained_folder.zip`（也可以直接装 `ClassIsland_app_linux_x64_selfContained_deb.deb`）。

> 兼容性：2.2（2.1.2.0 开发者预览）用 `ClassSlideSync.Plugin.net10.cipx`，2.1.0.1 – 2.1.x 用 `ClassSlideSync.Plugin.cipx`。装错包的表现是设置页打不开或插件加载失败，换另一个包即可。

## 安装

1. ClassIsland → **应用设置 → 插件 → 导入插件包**，按上表选对应版本的 `.cipx`（2.1.x 也可以在插件市场里直接搜「课件续页」）。
2. 打开任意一份课件：屏幕边上会弹出小窗，写着「上次停在第 N 页」。
3. 进 **应用设置 → 插件 → 课件续页** 可以调卡片样式、配学科文件夹、跑一遍新手引导。

## 怎么用

1. 打开课件（双击文件，或者先开 PowerPoint/WPS 再打开课件都行）。
   屏幕右侧会自动弹出小窗，写着文件名、**上次停在第几页**。
2. 点小窗里高亮的那行「点击从第 N 页开始放映」——立刻全屏，从第 N 页接着讲。
3. 15 秒没碰它会自动贴到屏幕边缘，收成一条小竖条，不挡板书：
   - 想再打开，点那条小竖条；
   - 不想让它占地方，点小窗右上角的箭头 `❯` 收回。**收回以后就一直收着**——翻页不会把它再弹开（页码照样记着）。
4. 想换个地方待着：**按住卡片直接拖到你要的位置**，松手就贴到最近的那条边并记下来，下次启动还在那儿。
5. 下课、或者把演示软件关掉，卡片自动消失，**屏幕上不留东西**。

## 学科课件文件夹（上课自动打开）

- 在「应用设置 → 插件 → 课件续页 → 学科课件文件夹」里一行一行配：**科目名 → 文件夹**。
  科目名按 ClassIsland 课表里的科目写（语文 / 数学 / 英语 / 心/数 …）；写全名或简称都能认出来。
- 配好以后，**每节课一开始，插件就把这一科的课件文件夹打开**，直接挑课件就行；同一节课只开一次。
- 没配过的科目、或者文件夹不在了，插件不动手，只在 `app.log` 里记一行。

## 行为细则

- **检测到演示软件就显示**：PowerPoint / WPS 在跑、并且课件打开着，就显示卡片（默认不分上不上课）。
- **跟课表启停**：上课前 2 分钟开始待命（可改），下课后再盯 2 分钟，把"最后停在第几页"记完。
- **只看不改**：插件只读取课件的页数和当前页码，不会改动、也不会把课件上传到任何地方。
- **改过的课件会认出来**：同一份课件内容改过（指纹不同）时，会提示"文件在那之后被改过，页码可能已偏移"。
- **停在最后一页也算数**：讲到最后一页直接结束放映、或者直接关掉文件，也会记成"停在第 N 页"，下次打开就能一键跳回去。
- **翻页不打扰**：卡片收起后，翻页只更新页码，不会自动展开。
- **用完不留尾巴**：插件用完就放开 PowerPoint / WPS 的自动化引用，空闲时降频，不会让 WPS 关不掉。
- **历史保留 21 天**（可改），过期记录每天自动清一次。

## 设置项（应用设置 → 插件 → 课件续页）

- **检测到 PPT 就显示卡片**：开（默认）= 只要课件开着就显示，不管上不上课；关 = 只在课表时段内显示，下课铃一响就隐藏（后台仍继续记页码）。
- **提前多少秒待命**：默认 120 秒（上课前 2 分钟）。
- **下课后保留多久**：默认 120 秒，这段时间只是让插件继续盯着课件、把页码记完（卡片本身下课就隐藏）。
- **学科课件文件夹**：科目 → 文件夹对照表（可加行、可删行），**上课自动打开文件夹**默认开。
- **自动贴边 / 多少秒后贴边**：默认开、15 秒。
- **卡片贴左边还是右边**、垂直位置（也可以直接拖动卡片改）、大小、圆角、字体、透明度、跟随 ClassIsland 主题、显示哪几行（文件名 / 页码 / 上下文 / 状态行 / 跳转行）、点卡片跳页开关。
- **历史保留天数**、**诊断日志**（排查用，平时关着，关了 `app.log` 几乎不写东西）。
- **打开课件时默认用哪个软件**（高级选项）：自动（跟随系统默认程序，默认）/ PowerPoint / WPS 演示。点「打开并接着讲」和自动化打开课件都按这个来；选定的软件没装时自动退回系统默认程序。

## 自测用的测试课件

- 插件里带了一份 `test\纯页码课件.pptx`（10 页，每页只有一个大页码、一种底色，没有任何说明文字），装好就能拿它试功能，随便改随便删。仓库里另有一份带用法说明的 `test\测试课件.pptx`，那是开发自测用的。
- 自测四步：
  1. 放映它，屏幕边上应出现卡片，写「共 10 页」；
  2. 翻到第 5 页，点卡片右上角 `❯` 收起，再往后翻两页——卡片**不应该**自己弹开；
  3. 结束放映（或者直接关掉文件），等两秒；`app.log` 里应出现 `session recorded: 纯页码课件.pptx pages …`，末尾页数就是刚才停的那页（**包括停在最后一页**的情况）；
  4. 再打开同一份文件，卡片应写「上次停在第 N 页」，点那一行直接跳到第 N 页。
- 想验证另外两件事：
  - **拖动记忆**：把卡片拖到别处，`app.log` 会写 `card moved: side=… v=…%`；重启 ClassIsland 后卡片应回到那个位置。
  - **上课自动开文件夹**：上课时间到，`app.log` 会写 `subject folder: opened …`，并弹出该科目的资源管理器窗口。

## 数据放在哪

ClassIsland 数据目录下：

- `Config\Plugins\ClassSlideSync.Plugin\ledger.json` —— 历史台账（哪个文件、哪节课、从第几页到第几页）。删掉它就等于清空历史，不影响本插件正常使用。
- `Config\Plugins\ClassSlideSync.Plugin\app.log` —— 运行日志（诊断日志开着时才详细）。
- `Config\Plugins\ClassSlideSync.Plugin\SyncSettings.json` —— 本插件的设置。

## 仓库结构

```
Plugin.cs                       插件入口：注册设置页、自动化行动/触发器、组件
Core/                           不放窗口的一切：台账、引擎、桥接、版式计算、平台兼容
  Ledger.cs                     历史台账（JSON、原子写、按课件归并）
  SessionEngine.cs              状态机：检测放映 → 记页码 → 落盘（250 ms 循环 + 看门狗）
  PptBridge.cs                  PowerPoint / WPS 的 COM 桥（Windows）
  SeewoBridge.cs                希沃白板本机 MCP 桥（Windows）
  LinuxSlideSource.cs           Linux 文件桥 ~/.local/share/classslidesync/
  Appearance.cs                 颜色、DPI、主题解析
  SyncSettings.cs               全部设置项 + 变更通知
Services/SlideSyncService.cs    把课表、引擎、卡片、面板、通知串起来
Ui/                             窗口层
  NativeOverlayCard.cs          Windows 浮层卡片（Win32 分层窗口 + GDI 自绘）
  LinuxCardWindow.cs            Linux 浮层卡片（Avalonia）
  ControlPanel.axaml(.cs)       控制面板：课件库 / 设置 / 关于
Views/SettingsPages/            宿主设置页（应用设置 → 插件 → 课件续页）
Components/                     主界面组件「课件进度」
Automation/                     自动化行动、触发器、设置抽屉
tools/                          构建期与随包工具
  ToastHelper/                  通知 helper（独立进程，见 csproj 的子工程目标）
  linux-adapters/               Linux 适配器：libreoffice/（UNO）、wps/（加载项）
  make-icon.py / make-sample-pptx.py / shot.ps1
test/                           自测课件（纯页码课件.pptx 等）
docs/reports/                   本地审计与测试报告（不入库）
```

## 已知限制

- 刚打开课件的一两秒里，WPS 的自动化接口还没就绪：卡片会先靠窗口标题认出课件、直接显示「上次停在第 N 页」，但**实时页码**要等接口就绪后才跟上。接口超过 4 秒不回话时，插件会暂停 6 秒再试（`app.log` 里记 `slow COM: …`），这段时间卡片不卡、只是页码不刷新。
- ClassIsland 若以管理员身份运行（例如装了「以管理员身份启动」），而 PowerPoint/WPS 是普通权限，Windows 禁止跨权限读取 COM，插件读不到实时页码。默认会在启动后用普通权限自动重启一次 ClassIsland（设置 → 高级选项 → 「以管理员身份运行时自动降权重启」可关）；关掉后卡片会说明原因并提供「切换到课件窗口」，此时关掉「以管理员身份启动」再重启 ClassIsland 即恢复完整功能。
- Windows 上跟踪 PowerPoint 与 WPS 演示；Linux 上靠随包适配器跟踪 LibreOffice Impress（WPS Linux 属实验性）。其他演示软件不支持。
- Linux 上页码要靠随包适配器（`tools/linux-adapters/`）：LibreOffice Impress 已实测可用，WPS Linux 只在 12.1.2 上验证到「加载项被登记但不执行」，属实验性。

## 更新日志

### 1.2.8.0（2026-11-18）

- 新增「打开课件时默认用哪个软件」（设置 → 高级选项 / 控制面板 → 设置 → 高级选项）：自动（跟随系统默认程序，默认）/ PowerPoint / WPS 演示。点「打开并接着讲」、自动化「打开上次未讲完的课件」、以及跳页时拉起演示软件，都按这个偏好来；选定的软件没装时自动退回系统默认程序，不会打不开课件

### 1.2.7.3（2026-11-18）

- 修掉 2.2（net10）下打开课件时整个 ClassIsland 卡死闪退（`0xc0000409`）：ROT 里枚举演示软件时，`IMoniker.GetDisplayName` 的 `object` 形参在 .NET 10 按 VARIANT 封送，系统 moniker 却按接口指针使用，写坏调用方栈触发 fastfail。参数改为 `IBindCtx`/`IMoniker` 强类型，2.1 与 2.2 都好用

### 1.2.7.2（2026-11-18）

- 兼容 ClassIsland 2.2（2.1.2.0 开发者预览）：宿主升级到 Avalonia 12 + FluentAvalonia 3.0，设置页原先会报「未知错误」打不开。设置页与控制面板不再依赖 FluentAvalonia 的展开卡片，改为插件自绘的同款卡片，两代宿主通用
- 新增 2.2 专用安装包 `ClassSlideSync.Plugin.net10.cipx`；2.1.x 继续用 `ClassSlideSync.Plugin.cipx`，两个包功能一致
- 卡片左侧图标改用 ClassIsland 自带的 FluentIcon，不再出现方框

### 1.2.7.1（2026-11-15）

- 修掉 WPS 下点「从第 N 页接着讲」没反应：结束放映后 WPS 的自动化服务（`wpp.exe`）会退出，插件手里剩一个死引用，跳页时只会等到「拿不到 Presentations 集合」。现在发现引用已死就丢掉，点按钮时先重连，连不上就用 WPS 重新打开课件并跳到该页（沙箱实测 1.3–1.5 秒开始放映）
- 两个套件都装着的机器上，兜底启动按屏幕上正在用的套件选：WPS 环境下不会再误启动 Microsoft PowerPoint
- 空闲巡检也会清掉死引用，卡片先靠窗口标题认出课件，下一次点跳页由上面的兜底接管

### 1.2.7.0（2026-11-15）

- 新增「以管理员身份运行时自动降权重启」：启动时发现 ClassIsland 被抬到管理员权限，就自动关闭并以普通权限重新打开（约 3–5 秒），之后读页、跳页恢复正常。开关在 设置 → 高级选项，默认打开
- 降权重启用的是当前登录用户自己的普通权限令牌（优先 UAC 过滤令牌，退回 explorer 的主令牌），不降权到其他账户，也不改 ClassIsland 的任何文件；配了 `CLASSSLIDESYNC_DEELEVATED=1` 环境变量和 150 秒时间戳双重防重入，不会来回重启
- 失败时（拿不到普通权限令牌、启动器被安全软件拦下）只写一行 `app.log` 并保持原样，不会把 ClassIsland 关掉起不来

### 1.2.6.1（2026-11-11）

- 修掉「点开『高级选项』就闪退」：这是 FluentAvalonia 2.4.1 的展开动画在嵌套卡片第一次被测量时解引用了尚未挂到合成器的 Border（`ExpanderExt.HandleExpanderTemplateApplied` 空引用）。设置页和控制面板里的「高级选项」子卡片改为不参与该动画，展开/收起与内容都不变

### 1.2.6.0（2026-11-11）

- 主页小组件标题从「课件续页」改为「剩余约x分钟」（放映中且能估算时），空闲仍显示「课件续页」
- 设置精简：运行时机 / 学科课件文件夹 / 显示内容 / 交互 收进设置页与控制面板底部的「高级选项」，日常只留基本与卡片外观
- 新增三条自动化触发器：「课件剩余约 N 分钟时」「打开课件时」「关闭课件时」
- 修掉「打开安装插件前就用过、未进缓存区的课件，卡片仍显示一个页码且可跳转」：没有可信记录时不再拿旧会话冒充眼前课件的进度
- 新增「讲完再打开 = 从头开始」：缓存区记录停在最后一页的课件，再次打开时卡片按钮显示「从头开始」并跳到第 1 页
- 缓存区不再自动清空：原「历史保留天数」改为「课前回看天数」，只影响课前推荐往回找多久；手动清空仍可用
- 修掉「ClassIsland 以管理员身份启动时识别不到普通权限的 Office、卡片灰死在『正在识别课件…』且按钮点了没反应」：检测到权限分裂时卡片给出原因，并把按钮换成仍可点的「切换到课件窗口」。要恢复实时读页请关掉「以管理员身份启动」后重启 ClassIsland（Windows 禁止跨权限 COM，插件无法绕过）

### 1.2.5.0（2026-11-08）

- 修掉「PowerPoint（Office 2024 LTSC / 点击运行版）打开课件后插件识别不到，卡片一直停在『正在识别课件…』」（issue #1）：重新启用运行对象表（ROT）枚举来发现并择优附着演示实例
- 修掉两处 COM 接口 vtable 槽位错位（`IMoniker.Hash` 被误放到末尾、`IRunningObjectTable.GetObject` 落到了 `GetTimeOfLastChange` 的槽位）——这正是 2026-10-24 识别课件时闪退（coreclr 访问冲突）的根因；此前为绕开闪退把 ROT 枚举整个关掉，致使 LTSC 上只剩 `GetActiveObject`、附着不上老师开着的课件
- 槽位顺序已对照 Windows SDK `objidl.idl` 与 .NET `ComTypes` 校正；隔离环境验证：ROT 枚举 → `GetDisplayName` → `GetObject` → 附着 → 读课件全链路通过，无访问冲突

### 1.2.4.1（2026-11-05）

- 修掉「台账文件坏一次，全部记录被清空」：坏文件改名留档为 `ledger.json.corrupt-时间戳`，不会再被空台账覆盖；文件被占用（杀软、网盘同步）时进入只读，不再反复重试
- 修掉「改一次颜色，不透明度滑块就失效」：颜色统一按 `#AARRGGBB` 解析，6 位与 8 位混用不再把通道错位一格
- 修掉「课件挪过目录就认错文件」：按文件名加内容指纹匹配，`第3课1` 与 `第3课2` 不再被当成同一份
- Linux 卡片不再抢键盘焦点（放映不被打断），关掉显示开关后按钮与进度条不再被裁掉
- 引擎重启时释放旧桥、通知失败重试、面板窗口资源回收等若干稳定性修复

### 1.2.4.0（2026-10-31）

- 新增 Linux 支持：ClassIsland 在 Linux 上现在会显示浮层卡片（Avalonia 绘制，版式与 Windows 一致），页码通过文件桥 `~/.local/share/classslidesync/current.json` 获取
- 新增 LibreOffice Impress 适配器（UNO）：随包 `tools/linux-adapters/libreoffice/`，`slidesync_lo.py` 每轮把「第几页 / 共几页 / 是否放映」写进桥文件
- Linux 上点卡片按钮会真的翻页：插件写 `command.json`，适配器执行 `gotoSlide`，实测放映第 7 页 → 点击 → 落到第 3 页
- 新增 WPS Linux 加载项（实验性）：随包 `tools/linux-adapters/wps/`，WPS 12.1.2 能登记该加载项但不执行脚本，暂不可用
- 修复若干 bug

### 1.2.3.0（2026-10-31）

- 打开学科课件文件夹的时机可选：上课开始时、上课前 N 分钟、下课后 N 分钟
- 设置里的滑条标出出厂默认值，下拉默认项标「（推荐）」
- 修掉控制面板「立即跳转 / 打开文件夹」点了没反应（两处静默早退）
- 兼容 ClassIsland 2.0.x：2.0.0–2.0.2 缺教程系统时自动跳过，其余功能照常
- 插件可在 Linux 上加载并明确提示「本平台不可用」，不再崩


### 1.2.2.0（2026-10-25）

- **每页停留单独记**：翻页时结算上一页停了多久，存进 `dwell.json`（按课件、按科目都能算）；同一页来回翻，秒数和次数都累加
- **「还剩约几分钟」改用实测速度**：本次课实测（够 3 页且够 60 秒才采用）→ 这份课件历史 → 全库 → 60 秒/页，四档回退，夹在 8–600 秒之间
- **课件改过也能对齐页码**：读两份课件每一页的文字做匹配，删页/插页按上下文平移投票定页；实在对不上就直说「改得太多，页码对不上」，不再瞎跳
- **课件移动/改名自动认回**：按内容和文件名在科目文件夹里找，找到就把整份历史迁过去；两份都像时宁可不动
- **药丸按科目着色**：内置 14 科配色，设置里可逐科改；药丸里的页码也能单独关掉
- **主界面组件「课件进度」**：设置 → 主界面 → 编辑组件 里能拖进任意一行，没课件时自动隐藏
- 自动化新增触发器「讲到第 X 页」，以及跳到指定页、打开课件文件夹、清除当前课件记录三个行动；「发一条 Windows 提示」支持自定义标题、正文、时长、置顶和 `{deck}{page}{total}{remaining}` 占位符

### 1.2.1.6（2026-10-25）

- **卡片改版**：整卡 236×176（比原来矮 26px），大页码配「共 N 页 / 还剩 N 页 · 约 M 分钟」两行；整行实心按钮、底部进度条。
- **收起把手改到屏幕外侧**：原来在卡片内侧的箭头，现在是一条贴着屏幕边缘的竖带（和卡片等高），收起来之后药丸竖着显示进度，一眼就知道讲到哪。
- **新增控制面板**：卡片右上角齿轮打开独立窗口，分「课件库 / 设置 / 关于」三页；课件库可按科目筛选、搜索、翻页，设置页把插件全部开关搬了进去，窗口大小和位置会记住。
- **提前预备**：上课前 2 分钟，如果这一科上次没讲完，卡片会自己亮起来，写着上次停在第几页，点一下直接打开课件并跳到那一页。
- **下课提醒**：下课且课件已经退出时，弹一条 Windows 通知，写上这节课记到了第几页、还剩几页。
- **历史写清节次**：每条记录显示「周三 第 3 节 · 15:20 · 第 5 → 8 页」，不再只是一串时间。
- **同名课件会问一句**：两份同名但内容不同的课件，点进去先问「哪一份？」，选错了也不会跳到另一份。
- **导出记录**：控制面板里一键导出整本台账成 CSV（Excel 直接能开）。
- **接入 ClassIsland 自动化**：动作有打开上次未讲完的课件、让卡片显示/隐藏、跳到指定页、打开课件文件夹、清除当前课件记录，还有「发一条 Windows 提示」——标题、正文、时长、是否置顶都能自己写，正文里可以用 `{deck}` `{page}` `{total}` `{remaining}` 占位；规则是「上次课件没讲完」。
- **修掉「删记录没删好」**：以前删一份课件的记录只清掉一条，现在按课件名匹配台账桶，一次把这份课件的全部记录清空。
- **修掉「控制面板打不开」**：面板不再要求正在上课，什么时候都能打开。



### 1.2.9.5（2026-12-22）
- **修「关掉一份 PPT 再打开另一份」后状态串台**：
  - 悬浮卡片不再显示上一份课件的进度：放映结束 / 课件关掉后，只要快照里没有放映也没有打开的课件，引擎会把当前课件路径与页数一起清掉（`ClearDeckState()`）；换到新课件后也不会再拿刚结束的那份旧记录去顶 `Previous`（`PickRecord` 的旧记录回退加了 `!deckOpen` 条件）。
  - 主界面组件「课件进度」在编辑视图（已打开课件但还没放映）也会显示大页码：有台账时显示「上次停在第 N 页」的 N，没有台账时仍留「–」并写「已打开课件」；放映中照旧显示当前页。
- **重构**（行为不变）：`SessionEngine.Step()` 拆成 `HandlePendingJump` / `EnsureBridge` / `VerifyBridge` / `ReattachIfBetter` / `ShouldPollSnapshot` / `TryReadSnapshot` / `HandleSnapshot` 几个小方法；`DeckProgressComponent` 里页码和副标题的文案抽成 `FormatLivePage` / `FormatIdlePage` / `FormatLiveLine` / `FormatOpenLine` 四个纯函数。

### 1.2.9.4（2026-12-19）

- **WPS 演示（Windows）兼容修正（issue #4）**：
  - `SlideShowSettings.Run()` 成功但返回空对象时，`StartShow` / `JumpToSlide` 不再当成失败：改为轮询 `SlideShowWindows.Count` 等放映窗口出现（最多 9 秒、200ms 一拍），只有抛异常才算失败；窗口出现后留住 `SlideShowWindow` 引用（`keepAliveShow`）。
  - `GotoSlide` 的两参数调用被拒时依次退：先按设定（`0` 保留目标页动画 / `-1` 重播），失败试另一个取值，再失败退到单参数 `GotoSlide(index)`。
  - `Snapshot` 的诊断行带上 `progId=`（WPS 的 `Application.Name` 会谎报成 Microsoft PowerPoint，不能拿它认身份）；`TryCall` 的报错文本带上 HRESULT（如 `(0x80004005)`），日志能分清「成员不存在」和「调用被拒」。
  - 说明：三条放映视图路线与三条页码通道在更早版本已具备（`SlideShowWindows.Item(1).View` → `…Presentation.SlideShowWindow.View` → `ActivePresentation.SlideShowWindow.View`；`View.CurrentShowPosition` → `View.Slide.SlideIndex` → `Presentation.SlideShowWindow.View.CurrentShowPosition`）。

### 1.2.9.3（2026-12-04）
- **修 issue #2：末页再按一次「下一页」把 EndSlide 记成 SlideCount+1**。PowerPoint 在末页之后会进入
  黑屏态，`View.CurrentShowPosition` 返回 `SlideCount + 1`（10 页课件给 11）。三处一起夹紧：
  - `PptBridge.Snapshot()`：`Current > SlideCount` 时夹到 `SlideCount`（日志里会多一段 `clamp=11->10`）；
  - `SessionEngine.Advance()`：`highest` / `lastSlide` / 每页停留 tracker 都用夹过的值；
  - `SessionEngine.EndSession()`：`EndSlide` 再按 `SlideCount` 兜一次。
- **存量脏数据自动修正**：`Ledger.Load()` 后跑 `SanitizeSlides()`，把历史记录里
  `EndSlide > SlideCount` 的条目夹回去，并写一行 `ledger sanitized: N record(s) ...`。
  页数未知（`SlideCount <= 0`）的记录不动。

### 1.2.9.2（2026-12-04）
- **修 net10 包（ClassIsland 2.2 / Avalonia 12）「识别不到课件」**：两个工程都显式打开
  `<BuiltInComInteropSupport>true</BuiltInComInteropSupport>`，`PptBridge.Connect()` 首次附着前再补一次
  `AppContext.SetSwitch("System.Runtime.InteropServices.BuiltInComInteropSupport", true)`。
  .NET 8 起，非 `-windows` TFM 的工程默认可能没启用内置 COM 互操作，RCW 创建失败 →
  表现正是「设置和组件都能开、课件永远识别不到」。

### 1.2.9.1（2026-12-03）
- **「识别不到课件」可诊断了**：桌面明明有演示窗口、却连不上 COM 时，`Connect()` 会再等两拍重试（最多 ~800ms），
  仍旧失败就把 `ROT 遍历 + GetActiveObject` 的完整结果写进 `app.log`（每个会话一条，前缀 `识别不到课件｜`）。
- 定位 Office 2016 / 32 位 Office / 刚启动时的附着失败问题用；不影响正常路径。

### 1.2.9.0（2026-12-03）
- **主界面组件「课件进度」换造型**：和 ClassSoftwareHub 本体里的「课件续页」小组件统一 ——
  左边强调竖条 + 大页码（强调色），右边科目/课件名 + 「共 N 页 · 剩余约 x 分钟 · 放映中」。
  字体仍跟宿主资源键走，用户改主界面字号时自动跟着变。

### 1.2.1.5（2026-10-24）

- 修复若干 bug。

### 1.2.0.0（2026-10-18）

- **新增「打开过的课件」面板**：点卡片右上角的文件夹图标，列出所有讲过的课件；点一份进去是它的历史，点某条记录直接跳到那份文件的对应页。
- **新增「历史 · N 次」**：卡片底部一行，点开是这份课件讲过的每一次（页码、时间、讲了多久），点一条就跳回去。
- **新增新手引导**：插件设置页里有「新手引导」，分步介绍卡片怎么用、历史怎么翻、数据存在哪。
- **新增内置示例课件**：`test\纯页码课件.pptx`，10 页纯页码，想试功能可以直接拿它放一遍。
- **新增希沃白板支持**：在希沃白板里放映时也能记住页码、点卡片跳转。
- 修复若干个掉面的 bug。

### 1.1.0.0（2026-10-17）

- **修掉「打开WPS，插件悬浮窗需等待最多20秒才出现的bug」**：此前每张卡片都注册同一个窗口类名，第二张卡片会沿用第一张（已经销毁）窗口的消息过程，消息全落空；同时窗口过程委托只被卡片实例引用，实例一回收委托就被 GC 带走，下一条窗口消息会让整个 ClassIsland 进程当场终止（Windows 事件日志里是 `A callback was made on a garbage collected delegate of type '…NativeOverlayCard+WndProcDelegate::Invoke'`）。现在每张卡片用独立类名，委托使用静态引用。
- **修掉「课件关掉后再打开，插件仍需等待最多15秒才出现的bug才有反应」**：以前使用 PowerPoint/WPS 的自动化接口判断有没有在放映，而接口在 WPS 刚启动时插口仍在但无响应"接受调用但不回话"，现在使用梁圣赔我的21.54元调用ds4.1flash在后台检测WPS的进程及准备其他方案。
- **课件打开插件立即响应**：新增按窗口标题识别课件，打开文件后立刻显示文件名与「上次停在第 N 页」，不用再等"正在识别课件…"。
- 释放自动化引用时不再强制 GC（改用 `Marshal.FinalReleaseComObject`），避免释放竞态。
- 引擎线程还在调用自动化接口时不再释放引用，避免 WPS 卡死坠机。

### 1.0.1.0（2026-10-15）

- 第一个版本：记录每份课件的讲授进度，下次打开同一份课件时，在屏幕边上显示「上次停在第几页」，点一下就从那一页接着放映；支持 PowerPoint 与 WPS 演示。
