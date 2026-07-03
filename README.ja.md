# Qyuming's VRC Tools

[English](README.md) | [한국어](README.ko.md) | [日本語](README.ja.md)

Unity と VRChat アバター制作ワークフロー向けの Qyuming 製ツール集です。

リスティングページはこちらです: [Qyuming's VRC Tools](https://qyumingdev.github.io/Qyumings-VRC-Tools/)。

## VCC インストール

リスティングページを開き、**Add to VCC** を押してください:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/
```

または **VRChat Creator Companion > Settings > Packages > Add Repository** に次のリスティング URL を追加してください:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/index.json
```

その後、VCC でプロジェクトを開き、**Manage Project** を選択して、パッケージ一覧から **Apply BlendShape Mix as Basis** を追加してください。

## パッケージ

### Apply BlendShape Mix as Basis

現在の `SkinnedMeshRenderer` の BlendShape の組み合わせを、新しいメッシュの基準形状としてベイクする Unity エディターツールです。

## 使い方

1. **Tools > Apply BlendShape Mix as Basis** を開きます。
2. `SkinnedMeshRenderer` を持つ対象 GameObject を指定します。
3. 基準形状としてベイクしたい表情または状態になるように、対象の BlendShape weight を設定します。
4. **Apply** を押します。

このツールは元のメッシュの隣に新しいメッシュアセットを作成し、対象 renderer の BlendShape weight を `0` にリセットします。

デルタしきい値やノイズ除去しきい値を調整したい場合は、折りたたみセクション内の詳細設定を使用できます。

## ライセンス

MIT License です。[LICENSE](LICENSE) を確認してください。
