# ChatGPTdragongirl · 白竜

[简体中文](README.md) · [繁體中文](README.zh-TW.md) · [English](README.en.md) · **日本語**

白竜は ChatGPT と Codex で使える無料のデスクトップアバターです。まばたきをしたり、会話やツールの実行状況に合わせて表情を変えたりします。

**v1.13.0** · Windows 10/11 x64 · .NET Framework 4.8

![白竜の10種類の表情（画像内の表記は簡体字中国語）](DragonFaces.png)

Windows の通知領域にある白竜のアイコンを右クリックし、**Language / 语言 / 言語** を選びます。初期設定ではシステムの表示言語に従い、未対応の場合は英語になります。選択内容はこの PC に保存され、ChatGPT の返信言語には影響しません。

![日本語の表情メニュー](docs/images/menu-ja.png)

## 使い方

| 状況 | 表情 |
| --- | --- |
| 返信を準備している | 思考中 |
| 検索、画像生成、コマンドの実行中 | 作業中。終了すると「思考中」に戻ります |
| ログインや承認を待っている | 困惑 |
| 「笑って」と送信した | 返信後に「喜び」を表示 |

白竜はメインウィンドウに追従します。ファイル選択画面と重なる場合や、別のアプリに切り替えた場合は一時的に隠れます。クリックするとまばたきし、ドラッグすると移動します。カーソルを合わせて下端のハンドルをドラッグするとサイズを変更できます。**…** から表情のプレビュー（5 秒間）、配置のリセット、一時非表示ができます。再表示するには通知領域のアイコンをクリックします。

## インストールと更新

ローカルの Windows デスクトップ環境で Git とローカルプラグイン対応の Codex CLI を用意します。事前にソースコード、未署名の実行ファイル、フックを確認してください。

~~~powershell
git clone https://github.com/LuneSponight/ChatGPTdragongirl.git
cd ChatGPTdragongirl
codex plugin marketplace add .
codex plugin add dragon-avatar@dragon-local
~~~

ZIP を展開し、`.agents` と `plugins` があるフォルダーで最後の 2 行だけを実行する方法もあります。登録したフォルダーは削除しないでください。

Codex で **White Dragon** を有効にします。設定で SessionStart、UserPromptSubmit、PreToolUse、PostToolUse、Stop、Interrupt を確認し、信頼できるフックだけを許可してからローカルセッションを開きます。MCP の初期化時やフックの実行時に起動を試みます。Windows のスタートアップには登録しません。

更新時はマーケットプレイスの参照先がこのクローンであることを確認し、`git pull --ff-only`、`codex plugin add dragon-avatar@dragon-local` の順に実行します。キャッシュが使用中の場合は白竜とクライアントを終了してから再試行してください。

## 状態の判定とプライバシー

- ローカルフックが今回の入力と返信のキーワードを調べます。表情の指定には入力フックが必要です。イベントの欠落や表示言語によって遅延や誤判定が起こる場合があります。**…** から判定元を確認できます。
- 前面ウィンドウの検出には Windows UI Automation を使い、表示中の状態と最新の返信を読み取ります。画面の撮影やログイン欄の値の取得は行いません。
- モデルによる表情選択（試験機能）は短い指示を追加します。モデルが `set_dragon_emotion` で表情と一時的なターン ID を送信すると、利用量が増える場合があります。結果がない場合はローカルのルールを使います。両機能は通知領域から個別に無効化できます。
- 指定した表情やモデルが選んだ表情は返信後約 20 秒間優先されます。複数のセッションで同じアバターを共有します。プラグイン自体は外部通信を行わず、会話本文も保存しません。設定と一時的な状態は `%LOCALAPPDATA%\DragonCodexAvatar` に保存されます。

## ソースからビルド

同じフォルダーで実行中の白竜を終了し、リポジトリのルートから Windows PowerShell で実行します。Import.exe が UI Automation の相互運用アセンブリを生成します。

~~~powershell
cd plugins/dragon-avatar
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $compiler /nologo /out:Import.exe Import.cs
.\Import.exe
& $compiler /nologo /target:winexe /codepage:65001 /link:UIAutomationClientInterop.dll /r:System.Web.Extensions.dll /out:Dragon.exe Dragon.cs
~~~
