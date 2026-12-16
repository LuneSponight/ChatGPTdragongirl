# ChatGPTdragongirl · 白龙对话头像

Windows 桌面上的 Codex 插件 · v1.11.0 · 免费

<p>
<img src="plugins/dragon-avatar/face0.png" alt="倾听" width="88">
<img src="plugins/dragon-avatar/face4.png" alt="思考" width="88">
<img src="plugins/dragon-avatar/face3.png" alt="急切" width="88">
<img src="plugins/dragon-avatar/face6.png" alt="困惑" width="88">
<img src="plugins/dragon-avatar/face5.png" alt="开心" width="88">
</p>

白龙会眨眼，默认悬浮在 ChatGPT 或 Codex 桌面窗口右上角。切到其他应用或最小化时隐藏。支持倾听、愧疚、关怀、急切、思考、开心、困惑、坚定和害羞。

## 这一版的变化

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

也可下载仓库 ZIP 并解压，在包含 `.agents` 和 `plugins` 的目录运行最后两条命令。保留本地市场目录。在插件页启用白龙，在设置中审查 SessionStart、UserPromptSubmit、Stop 和 Interrupt，确认可信后允许，再新开本地会话。首次显示需要本地会话事件。没有 Windows 启动项。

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
