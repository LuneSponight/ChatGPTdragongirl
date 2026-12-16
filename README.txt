白龙 · 对话头像 | Windows 本地 Codex 插件

1. 将整个压缩包解压到固定目录，保留 .agents 和 plugins 两个文件夹。
2. 在该目录打开 PowerShell。如已安装 Codex CLI，运行
   codex plugin marketplace add .
   如果没有 CLI，可在解压目录执行 git init，然后在 ChatGPT 桌面端将该目录作为本地 Codex 项目打开，让客户端发现仓库内的 .agents/plugins/marketplace.json。需要支持本地市场的客户端版本。
3. 打开插件页，找到 Dragon Local 下的白龙 · 对话头像（dragon-avatar），点击安装并启用。在设置的 Hooks / 钩子中审查 UserPromptSubmit 和 Stop 两个命令，确认可信后才会运行。无需双击 Dragon.exe。
4. 在 Windows 本地 Codex 会话中发消息。首次触发会启动透明头像窗口。点击头像隐藏，单击系统托盘的信息图标恢复。右键可选表情、自动识别或退出。永久停用时先在插件页禁用插件，再从托盘退出。

仅支持可运行 Windows PowerShell 和 .NET Framework 的本地 Windows 宿主。远程、WSL 和云端执行环境不支持。此包不在公开插件商店中。源码 Dragon.cs 和未签名的编译文件一并提供。可在插件目录自行编译：
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /codepage:65001 /target:winexe /r:System.Web.Extensions.dll Dragon.cs

插件读取钩子传入的本次提问或最终回复，用中文关键词判断表情。只写入情绪编号，不联网，不保存聊天文字，不读取屏幕。多个会话共用最新事件。隐藏后仍更新编号。普通聊天如果不触发钩子，就不会刷新。按进程名识别 ChatGPT 和 Codex，客户端进程名变化可能导致无法显示。眨眼采用手绘眼睑覆盖，闭眼表情保持原样。
