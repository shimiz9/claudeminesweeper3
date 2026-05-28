# MineSweeper（マインスイーパー）

C# WinForms + .NET Framework 4.8 で作られたマインスイーパーです。

## ゲームルール

- 9×9 マス、地雷 10 個
- **左クリック** でマスを開く
- **右クリック** で旗を立てる／外す
- 地雷を開いたら **Game Over**
- 地雷以外のマスをすべて開いたら **CLEAR!**

## exe のダウンロードと実行方法

> 追加ランタイムのインストールは不要です。  
> .NET Framework 4.8 は Windows 11 に標準搭載されています。

### 手順

1. このリポジトリの **Actions** タブを開く  
   （`https://github.com/<owner>/<repo>/actions`）

2. 左側のワークフロー一覧から **「Build MineSweeper」** を選ぶ

3. 最新の成功したビルド（緑のチェックマーク）をクリック

4. ページ下部の **Artifacts** セクションに  
   `MineSweeper-winforms-build` があるのでクリックしてダウンロード

5. ダウンロードした ZIP を展開し、`MineSweeper.exe` をダブルクリックして起動

> **注意**: ダウンロードした exe は「インターネットからダウンロードしたファイル」として  
> Windows のセキュリティ機能 (SmartScreen) に弾かれることがあります。  
> その場合は exe を右クリック → **プロパティ** → **「ブロックの解除」** にチェックを入れて OK してください。

## 画面の見かた

| 表示 | 意味 |
|------|------|
| 灰色の立体マス | 未開封 |
| 白っぽいマス（数字付き） | 開封済み（数字は周囲8マスの地雷数） |
| 🚩 | 旗を立てたマス |
| 💣 | 地雷（ゲームオーバー時に表示） |

- 左上の **A1・B3** などはマスの座標（列 A〜I、行 1〜9）
- ヘッダーにはゲーム状態・残り地雷数・経過時間を表示
- **Reset** ボタンでいつでも再スタートできます

## ビルド方法（開発者向け）

```
# .NET Framework 4.8 SDK / MSBuild が必要
msbuild MineSweeper.sln /p:Configuration=Release
```

出力: `MineSweeper/bin/Release/MineSweeper.exe`
