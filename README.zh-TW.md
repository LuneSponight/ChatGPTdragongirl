# ChatGPTdragongirl · 龍娘桌寵

[简体中文](README.md) · **繁體中文** · [English](README.en.md) · [日本語](README.ja.md)

白龍是 ChatGPT 和 Codex 的免費浮動頭像。她會眨眼，並隨對話和工具使用狀態變換表情。

**v1.13.0** · Windows 10/11 x64 · .NET Framework 4.8

![白龍的十種表情，圖中文字為簡體中文](DragonFaces.png)

在 Windows 系統匣的白龍圖示上按右鍵，選擇 **Language / 语言 / 言語**。介面預設跟隨系統，若不支援該語言則顯示英文。設定會儲存在本機，不影響 ChatGPT 的回覆語言。

![繁體中文表情選單](docs/images/menu-zh-TW.png)

## 功能

| 情境 | 表情 |
| --- | --- |
| 準備回覆 | 思考 |
| 搜尋網頁、產生圖片或執行命令 | 工作，工具結束後回到思考 |
| 等待你登入或核准操作 | 困惑 |
| 傳送「請顯示關懷」 | 回覆完成後顯示關懷 |

白龍會跟隨主視窗，與檔案對話方塊重疊時會暫時隱藏。切換至其他應用程式時也會隱藏。點一下頭像就會眨眼，拖曳可移動，將滑鼠移到頭像上再拖曳下方的控制點即可縮放。按 **…** 可預覽表情五秒、重設版面或暫時隱藏。按一下系統匣圖示即可還原。

## 安裝與更新

請使用本機 Windows 桌面環境，準備 Git 和支援本機外掛程式的 Codex CLI。安裝前請檢視原始碼、未簽署的執行檔及掛鉤。

~~~powershell
git clone https://github.com/LuneSponight/ChatGPTdragongirl.git
cd ChatGPTdragongirl
codex plugin marketplace add .
codex plugin add dragon-avatar@dragon-local
~~~

也可下載 ZIP 並解壓縮，在包含 `.agents` 和 `plugins` 的資料夾中執行最後兩行命令。請保留本機市集資料夾。

在 Codex 啟用 **White Dragon**，到設定中檢視 SessionStart、UserPromptSubmit、PreToolUse、PostToolUse、Stop 和 Interrupt，僅允許信任的掛鉤，再開啟本機工作階段。初始化 MCP 或觸發掛鉤時會嘗試啟動白龍，不會新增 Windows 開機啟動項目。

更新前請確認市集指向這份 Git 存放庫。在該目錄執行 `git pull --ff-only`，再執行 `codex plugin add dragon-avatar@dragon-local`。若快取遭占用，請先關閉白龍和用戶端再試。

## 辨識與隱私

- 本機掛鉤會分析本輪訊息與回覆的關鍵字。指定表情需要訊息掛鉤。若缺少工具事件或介面文字無法辨識，可能延遲或誤判。按 **…** 可查看狀態來源。
- 前景辨識透過 Windows UI Automation 讀取可見的狀態和最新回覆，不擷取螢幕畫面，也不讀取登入欄位的值。
- 實驗性模型選擇會加入簡短提示。模型可透過 `set_dragon_emotion` 傳送表情和暫時的回合編號，可能增加用量。沒有模型結果時使用本機規則。兩項功能可在系統匣分別關閉。
- 指定或模型選擇的表情在回覆後優先顯示約 20 秒。多個工作階段共用一個頭像。外掛程式本身不連網、不儲存對話內容。設定與暫時狀態位於 `%LOCALAPPDATA%\DragonCodexAvatar`。

## 從原始碼建置

先關閉同一路徑下執行中的白龍，再從存放庫根目錄使用 Windows PowerShell 執行。Import.exe 會產生 UI Automation 所需的互通組件。

~~~powershell
cd plugins/dragon-avatar
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /out:Import.exe Import.cs
.\Import.exe
& $compiler /nologo /target:winexe /codepage:65001 /link:UIAutomationClientInterop.dll /r:System.Web.Extensions.dll /out:Dragon.exe Dragon.cs
~~~
