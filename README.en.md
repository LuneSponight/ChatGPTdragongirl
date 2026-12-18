# ChatGPTdragongirl · White Dragon

[简体中文](README.md) · [繁體中文](README.zh-TW.md) · **English** · [日本語](README.ja.md)

A free, multilingual dragon girl avatar for ChatGPT and Codex on Windows. She blinks and changes expressions as you chat or run tools.

**v1.13.0** · Windows 10/11 x64 · .NET Framework 4.8

![Ten expressions, labeled in Simplified Chinese](DragonFaces.png)

Right-click the Windows tray icon and choose **Language / 语言 / 言語**. The avatar follows your system language by default and falls back to English. Your choice is saved locally and only changes the avatar interface.

![Expression menu in English](docs/images/menu-en.png)

## How it works

| When | Expression |
| --- | --- |
| Codex is preparing a reply | Thinking |
| A search, image generation or command is running | Working, then Thinking when the tool finishes |
| A prompt asks you to sign in or approve an action | Confused |
| You send “Look happy” | Happy after the reply |

The avatar follows the main window, hides behind overlapping file dialogs and disappears when you switch apps. Click to blink, drag to move, or hover and drag a corner handle to resize. The **…** menu offers five-second previews, layout reset and temporary hiding. Click the tray icon to bring the avatar back.

## Install and update

Use a local Windows desktop session with Git and a Codex CLI that supports local plugins. Review the source, unsigned executable and hooks before installing.

~~~powershell
git clone https://github.com/LuneSponight/ChatGPTdragongirl.git
cd ChatGPTdragongirl
codex plugin marketplace add .
codex plugin add dragon-avatar@dragon-local
~~~

Alternatively, extract the repository ZIP and run the last two commands from the folder containing `.agents` and `plugins`. Keep the marketplace folder in place.

Enable **White Dragon** in Codex. Review SessionStart, UserPromptSubmit, PreToolUse, PostToolUse, Stop and Interrupt in Settings and allow only hooks you trust. Start a local session. MCP initialization or a hook can launch the avatar. No Windows startup entry is added.

To update, verify that the marketplace points to this clone. Run `git pull --ff-only`, then `codex plugin add dragon-avatar@dragon-local`. If the cache is locked, close the avatar and client before retrying.

## Detection and privacy

- Local hooks match keywords in the current prompt and reply. Direct expression requests require the prompt hook. Missing events or localized controls can cause delays or misclassification. Open **…** to see the source of the current state.
- Foreground detection uses Windows UI Automation to read visible status controls and the latest reply. It does not take screenshots or read login field values.
- Experimental model selection adds a short instruction. The model may send an expression and a temporary turn ID via `set_dragon_emotion`, which can increase host usage. Local rules provide a fallback. Both features can be disabled separately in the tray menu.
- Requested and model-selected expressions have priority for about 20 seconds after a reply. Sessions share one avatar. The plugin makes no network requests of its own and does not store chat text. Settings and temporary state live in `%LOCALAPPDATA%\DragonCodexAvatar`.

## Build from source

Close any running copy from this folder. Run these commands in Windows PowerShell from the repository root. Import.exe generates the UI Automation interop assembly.

~~~powershell
cd plugins/dragon-avatar
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /out:Import.exe Import.cs
.\Import.exe
& $compiler /nologo /target:winexe /codepage:65001 /link:UIAutomationClientInterop.dll /r:System.Web.Extensions.dll /out:Dragon.exe Dragon.cs
~~~
