# ChatGPTdragongirl · 龙娘桌宠

A free, multilingual dragon girl avatar for ChatGPT and Codex on Windows. She blinks and changes expressions as you chat or run tools.

**v1.13.0** · English · 简体中文 · 繁體中文 · 日本語

![龙娘十种表情](DragonFaces.png)

## Language / 语言 / 語言 / 言語

The avatar follows your Windows display language and falls back to English. Right-click its system tray icon and choose **Language / 语言 / 言語**. Your selection is saved locally. This setting controls the avatar UI, not the language of ChatGPT replies.

- 简体中文：右键单击系统托盘中的龙娘图标，选择「语言」。试试「做出开心的表情」。
- 繁體中文：在系統匣的白龍圖示上按右鍵，選擇「语言」。試試「請顯示關懷」。
- English: Right-click the tray icon and choose **Language**. Try “Look happy”.
- 日本語：通知領域の白竜アイコンを右クリックし、「言語」を選びます。「笑って」と送ってみてください。

## Quick start

Requires Windows 10/11 x64, .NET Framework 4.8 and a Codex CLI with local plugin support. Review the source, unsigned executable and hooks before installation.

~~~powershell
git clone https://github.com/LuneSponight/ChatGPTdragongirl.git
cd ChatGPTdragongirl
codex plugin marketplace add .
codex plugin add dragon-avatar@dragon-local
~~~

Enable **White Dragon** in Codex, review the hooks in Settings, then start a local session. Drag to move, hover and drag a corner to resize, or click the dots to preview expressions. The avatar hides when you switch apps. Foreground detection reads visible status and reply text locally via Windows UI Automation. Disable it in the tray menu if you prefer hook events alone. Expression matching depends on the client and language. The local rules have wider coverage in Simplified Chinese.

## 功能

改进了「思考」和「工作」的识别。主窗口显示「正在思考」时，普通按钮和历史任务文字不会优先触发「工作」。打开文件对话框时，头像继续跟随主窗口状态，挡住弹窗时暂时隐藏。

窗口缩小时，头像会自动移回可见区域，恢复置顶时不会抢走输入焦点。切换到其他应用时，头像仍会隐藏。

开启前台识别后，插件还会根据搜索、绘图和代码执行等状态提示判断是否正在调用工具。生成回复时显示「思考」，调用工具时切换到「工作」，工具结束后继续「思考」。工具事件缺失或界面提示不可读时，表情可能延迟或误判。点开头像旁的省略号菜单，可查看「界面思考」「界面工具」「工具钩子」等状态来源。

八种睁眼表情使用九帧眼睑过渡，单次眨眼约 285 毫秒。开心和愧疚保留原画。

## 举例

| 场景 | 表现 |
| --- | --- |
| 发送「做出急切的样子」 | 生成时思考，结束后优先显示急切，即使回答只有「好的」 |
| 页面显示可识别的授权或接管提示 | 等你操作时显示困惑，恢复生成后显示思考 |
| 回复说「请先登录 GitHub」或「等待你的下一步指令」 | 困惑 |
| 讨论登录原理、普通问答 | 不会仅因为出现「登录」或问号就进入等待状态 |

明确指令依赖本地消息钩子。等待提示依赖 Windows 辅助功能暴露的控件名称，客户端版本或语言差异可能导致漏判。切到浏览器登录时浮窗仍会隐藏。

## 安装

面向 Windows 10/11 x64，需要 .NET Framework 4.8 和支持本地插件的 Codex CLI。请先审查源码、未签名的可执行文件和钩子。仅支持本地桌面会话。

~~~powershell
git clone https://github.com/LuneSponight/ChatGPTdragongirl.git
cd ChatGPTdragongirl
codex plugin marketplace add .
codex plugin add dragon-avatar@dragon-local
~~~

也可下载仓库 ZIP 并解压，在包含 `.agents` 和 `plugins` 的目录运行最后两条命令。保留本地市场目录。在插件页启用白龙，在设置中审查 SessionStart、UserPromptSubmit、PreToolUse、PostToolUse、Stop 和 Interrupt，确认可信后允许，再新开本地会话。Codex 初始化插件的 MCP 服务或触发会话、消息和工具钩子时会尝试唤醒头像。插件不会添加 Windows 启动项。

已有同名市场时，先检查其来源。若指向这个 Git 仓库，在该目录执行 `git pull --ff-only` 后运行 `codex plugin add dragon-avatar@dragon-local`。切勿将其他来源的同名市场误当作本仓库。若提示缓存占用，退出白龙和客户端再尝试。

## 使用与隐私

- 单击眨眼，拖动头像或标签移动，悬停后拖动两侧手柄缩放。省略号菜单支持预览五秒、重置布局和暂时隐藏。单击托盘图标恢复。
- 右键托盘可分别关闭前台识别和实验性的模型选择。前台识别通过 Windows UI Automation 检查前台目标应用的可见状态控件和最新回复，不截图、不读取登录输入框的值。
- 本地钩子按关键词分析本轮消息和回答。实验模式会给当前会话添加一条简短提示，模型可以通过本地 MCP 工具 `set_dragon_emotion` 提交表情和临时轮次编号，可能增加宿主用量。工具不可用时回退到本地规则。模型不会保证每轮调用。
- 指定表情与模型选择在回复后优先保留约 20 秒。多会话共享一个头像，可能受到其他会话影响。插件自身不联网，不保存聊天正文。位置、设置和临时状态位于 `%LOCALAPPDATA%\DragonCodexAvatar`。停用插件可收起头像，托盘菜单可退出。

## 从源码构建

在仓库副本中使用 Windows PowerShell，先退出正在运行的同路径程序。导入工具会从系统 UI Automation 类型库生成编译所需的互操作程序集。

~~~powershell
cd plugins/dragon-avatar
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /out:Import.exe Import.cs
.\Import.exe
& $compiler /nologo /target:winexe /codepage:65001 /link:UIAutomationClientInterop.dll /r:System.Web.Extensions.dll /out:Dragon.exe Dragon.cs
~~~
