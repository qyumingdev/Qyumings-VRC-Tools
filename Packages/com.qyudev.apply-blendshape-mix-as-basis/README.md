# Apply BlendShape Mix as Basis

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
