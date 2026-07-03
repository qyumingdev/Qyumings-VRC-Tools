# Qyuming's VRC Tools

[English](README.md) | [한국어](README.ko.md) | [日本語](README.ja.md)

A collection of Qyuming's tools for Unity and VRChat avatar workflows.

Open the listing page here: [Qyuming's VRC Tools](https://qyumingdev.github.io/Qyumings-VRC-Tools/).

## VCC Installation

Open the listing page and press **Add to VCC**:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/
```

Or add this listing URL in **VRChat Creator Companion > Settings > Packages > Add Repository**:

```text
https://qyumingdev.github.io/Qyumings-VRC-Tools/index.json
```

Then open your project in VCC, select **Manage Project**, and add **Apply BlendShape Mix as Basis** from the package list.

## Packages

### Apply BlendShape Mix as Basis

Unity editor tool that bakes the current BlendShape mix of a `SkinnedMeshRenderer` into a new mesh basis.

## Usage

1. Open **Tools > Apply BlendShape Mix as Basis**.
2. Assign a target GameObject with a `SkinnedMeshRenderer`.
3. Set the target BlendShape weights to the expression or state you want to bake.
4. Click **Apply**.

The tool creates a new mesh asset next to the original mesh and resets the target renderer's BlendShape weights to `0`.

Advanced settings are available in the foldout if you need to tune the delta threshold or denoise threshold.

## License

MIT License. See [LICENSE](LICENSE).
