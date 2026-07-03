# Qyuming's VRC Tools

[English](README.md) | [한국어](README.ko.md) | [日本語](README.ja.md)

Unity と VRChat アバター制作ワークフロー向けの Qyuming 製ツール集です。

リスティングページはこちらです: [Qyuming's VRC Tools](https://qyumingdev.github.io/Qyumings-VRC-Tools/)。

## パッケージ

### Apply BlendShape Mix as Basis

現在の `SkinnedMeshRenderer` のブレンドシェイプの組み合わせを、新しいメッシュの基準形状としてベイクする Unity エディターツールです。

## 使い方

1. **Tools > Apply BlendShape Mix as Basis** を開きます。
2. `SkinnedMeshRenderer` を持つ対象ゲームオブジェクトを指定します。
3. 新しい基準形状にしたい表情または状態になるように、対象のブレンドウェイトを設定します。
4. **Apply** を押します。

このツールは元のメッシュの隣に新しいメッシュアセットを作成し、対象レンダラーのブレンドウェイトを `0` にリセットします。

デルタしきい値やノイズ除去しきい値を調整したい場合は、詳細設定セクションを使用できます。

## ライセンス

MIT License です。[LICENSE](LICENSE) を確認してください。
