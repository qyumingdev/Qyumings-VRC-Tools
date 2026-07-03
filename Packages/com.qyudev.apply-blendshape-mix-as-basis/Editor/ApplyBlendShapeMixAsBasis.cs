/*
 * Tools > Apply BlendShape Mix as Basis
 */

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace QyuDev
{
    public class ApplyBlendShapeMixAsBasis : EditorWindow
    {
        private const string MenuPath = "Tools/Apply BlendShape Mix as Basis";
        private const string LanguagePrefsKey = "QyuDev.ApplyBlendShapeMixAsBasis.Language";
        private const float ActiveWeightEpsilon = 1e-6f;

        // Keep this order aligned with the Language enum.
        private static readonly string[] LanguageOptionLabels =
        {
            "Auto (System)",
            "한국어",
            "English",
            "日本語"
        };

        private static readonly Dictionary<TextKey, LocalizedText> Texts =
            new Dictionary<TextKey, LocalizedText>
            {
                {
                    TextKey.WindowTitle,
                    new LocalizedText(
                        "Apply BlendShape Mix as Basis",
                        "Apply BlendShape Mix as Basis",
                        "Apply BlendShape Mix as Basis")
                },
                {
                    TextKey.Language,
                    new LocalizedText("언어", "Language", "言語")
                },
                {
                    TextKey.LanguageTooltip,
                    new LocalizedText(
                        "이 창에서 사용할 언어를 선택합니다. Auto는 Unity 에디터의 시스템 언어를 따릅니다.",
                        "Choose the language used in this window. Auto follows the Unity Editor system language.",
                        "このウィンドウで使う言語を選択します。Auto は Unity Editor のシステム言語を使用します。")
                },
                {
                    TextKey.TargetObjectLabel,
                    new LocalizedText("대상 오브젝트", "Target Object", "対象オブジェクト")
                },
                {
                    TextKey.TargetObjectTooltip,
                    new LocalizedText(
                        "BlendShape Mix를 새 Basis로 적용할 GameObject를 지정합니다.",
                        "Assign the GameObject whose BlendShape Mix will be applied as the new Basis.",
                        "BlendShape Mix を新しい Basis に適用する GameObject を指定します。")
                },
                {
                    TextKey.BlendShapeCountFormat,
                    new LocalizedText(
                        "BlendShape 개수: {0}",
                        "BlendShape Count: {0}",
                        "BlendShape 数: {0}")
                },
                {
                    TextKey.BlendShapeCountNoMesh,
                    new LocalizedText(
                        "BlendShape 개수: Mesh 없음",
                        "BlendShape Count: Mesh missing",
                        "BlendShape 数: Mesh なし")
                },
                {
                    TextKey.Intro,
                    new LocalizedText(
                        "대상 오브젝트의 현재 BlendShape 상태를 새 Basis로 적용합니다.\n새 Mesh 에셋이 생성됩니다.",
                        "Applies the target object's current BlendShape state as a new Basis.\nA new Mesh asset will be created.",
                        "対象オブジェクトの現在の BlendShape 状態を新しい Basis に適用します。\n新しい Mesh アセットを作成します。")
                },
                {
                    TextKey.ThresholdLabel,
                    new LocalizedText("임계값 (m)", "Threshold (m)", "しきい値 (m)")
                },
                {
                    TextKey.ThresholdTooltip,
                    new LocalizedText(
                        "이 값 이하의 delta는 '영향 없음'으로 판정합니다.",
                        "Deltas at or below this value are treated as unaffected.",
                        "この値以下の delta は影響なしとして扱います。")
                },
                {
                    TextKey.DenoiseLabel,
                    new LocalizedText(
                        "노이즈 제거 임계값 (m)",
                        "Denoise Threshold (m)",
                        "ノイズ除去しきい値 (m)")
                },
                {
                    TextKey.DenoiseTooltip,
                    new LocalizedText(
                        "이 값 이하의 미세한 delta는 적용 전에 0으로 정리합니다.",
                        "Tiny deltas at or below this value are snapped to zero before baking.",
                        "この値以下の小さな delta を適用前に 0 に整理します。")
                },
                {
                    TextKey.ApplyButton,
                    new LocalizedText("적용", "Apply", "適用")
                },
                {
                    TextKey.AdvancedSettingsFoldout,
                    new LocalizedText("고급 설정", "Advanced Settings", "詳細設定")
                },
                {
                    TextKey.NoObjectWarning,
                    new LocalizedText(
                        "대상 오브젝트를 지정해주세요.",
                        "Please assign a target object.",
                        "対象オブジェクトを指定してください。")
                },
                {
                    TextKey.NoSkinnedMeshRendererWarning,
                    new LocalizedText(
                        "대상 오브젝트에 SkinnedMeshRenderer가 없습니다.",
                        "The target object does not have a SkinnedMeshRenderer.",
                        "対象オブジェクトに SkinnedMeshRenderer がありません。")
                },
                {
                    TextKey.NoMeshError,
                    new LocalizedText("Mesh가 없습니다.", "Mesh is missing.", "Mesh がありません。")
                },
                {
                    TextKey.NoBlendShapeError,
                    new LocalizedText(
                        "BlendShape가 없습니다.",
                        "No BlendShapes found.",
                        "BlendShape がありません。")
                },
                {
                    TextKey.UndoName,
                    new LocalizedText(
                        "BlendShape Mix를 Basis로 적용",
                        "Apply BlendShape Mix as Basis",
                        "BlendShape Mix を Basis に適用")
                },
                {
                    TextKey.DoneLog,
                    new LocalizedText(
                        "완료: BlendShape Mix가 새 Basis로 적용되었습니다.\n  노이즈 정리: 버텍스 {0}개\n  저장: {1}",
                        "Done: Applied the BlendShape Mix as the new Basis.\n  Denoised vertices: {0}\n  Saved: {1}",
                        "完了: BlendShape Mix を新しい Basis に適用しました。\n  ノイズ除去: {0} 頂点\n  保存先: {1}")
                }
            };

        [SerializeField] private GameObject targetObject;
        [SerializeField] private float threshold = 0.0001f;
        [SerializeField] private float denoiseThreshold = 0.0005f;
        [SerializeField] private bool showAdvancedSettings;
        [SerializeField] private Language language = Language.Auto;

        private enum Language
        {
            Auto = 0,
            Korean = 1,
            English = 2,
            Japanese = 3
        }

        private enum TextKey
        {
            WindowTitle,
            Language,
            LanguageTooltip,
            TargetObjectLabel,
            TargetObjectTooltip,
            BlendShapeCountFormat,
            BlendShapeCountNoMesh,
            Intro,
            ThresholdLabel,
            ThresholdTooltip,
            DenoiseLabel,
            DenoiseTooltip,
            ApplyButton,
            AdvancedSettingsFoldout,
            NoObjectWarning,
            NoSkinnedMeshRendererWarning,
            NoMeshError,
            NoBlendShapeError,
            UndoName,
            DoneLog
        }

        [MenuItem(MenuPath)]
        private static void ShowWindow()
        {
            var window = GetWindow<ApplyBlendShapeMixAsBasis>();
            window.UpdateTitle();
            window.Show();
        }

        private void OnEnable()
        {
            int storedLanguage = EditorPrefs.GetInt(LanguagePrefsKey, (int)Language.Auto);
            language = Enum.IsDefined(typeof(Language), storedLanguage)
                ? (Language)storedLanguage
                : Language.Auto;
            UpdateTitle();
        }

        private void OnGUI()
        {
            DrawLanguageSelector();
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(T(TextKey.Intro), MessageType.Info);
            DrawTargetObjectField();
            var targetRenderer = GetTargetRenderer();
            DrawBlendShapeCount(targetRenderer);
            DrawAdvancedSettings();

            EditorGUILayout.Space();

            DrawApplyButton(targetRenderer);
            DrawTargetWarning(targetRenderer);
        }

        private void DrawLanguageSelector()
        {
            EditorGUI.BeginChangeCheck();
            var selectedLanguage = (Language)EditorGUILayout.Popup(
                new GUIContent(T(TextKey.Language), T(TextKey.LanguageTooltip)),
                (int)language,
                LanguageOptionLabels);

            if (!EditorGUI.EndChangeCheck())
            {
                return;
            }

            language = selectedLanguage;
            EditorPrefs.SetInt(LanguagePrefsKey, (int)language);
            UpdateTitle();
            Repaint();
        }

        private void DrawTargetObjectField()
        {
            targetObject = (GameObject)EditorGUILayout.ObjectField(
                new GUIContent(T(TextKey.TargetObjectLabel), T(TextKey.TargetObjectTooltip)),
                targetObject,
                typeof(GameObject),
                true);
        }

        private void DrawAdvancedSettings()
        {
            showAdvancedSettings = EditorGUILayout.Foldout(
                showAdvancedSettings,
                T(TextKey.AdvancedSettingsFoldout),
                true);

            if (!showAdvancedSettings)
            {
                return;
            }

            EditorGUI.indentLevel++;
            threshold = EditorGUILayout.FloatField(
                new GUIContent(T(TextKey.ThresholdLabel), T(TextKey.ThresholdTooltip)),
                threshold);

            denoiseThreshold = EditorGUILayout.FloatField(
                new GUIContent(T(TextKey.DenoiseLabel), T(TextKey.DenoiseTooltip)),
                denoiseThreshold);
            EditorGUI.indentLevel--;
        }

        private void DrawBlendShapeCount(SkinnedMeshRenderer targetRenderer)
        {
            if (targetRenderer == null)
            {
                return;
            }

            Mesh mesh = targetRenderer.sharedMesh;
            string countText = mesh != null
                ? string.Format(T(TextKey.BlendShapeCountFormat), mesh.blendShapeCount)
                : T(TextKey.BlendShapeCountNoMesh);

            EditorGUILayout.LabelField(countText, EditorStyles.boldLabel);
        }

        private void DrawApplyButton(SkinnedMeshRenderer targetRenderer)
        {
            using (new EditorGUI.DisabledScope(targetRenderer == null))
            {
                if (GUILayout.Button(T(TextKey.ApplyButton), GUILayout.Height(30)))
                {
                    Apply(targetRenderer);
                }
            }
        }

        private void DrawTargetWarning(SkinnedMeshRenderer targetRenderer)
        {
            if (targetObject == null)
            {
                EditorGUILayout.HelpBox(T(TextKey.NoObjectWarning), MessageType.Warning);
            }
            else if (targetRenderer == null)
            {
                EditorGUILayout.HelpBox(
                    T(TextKey.NoSkinnedMeshRendererWarning),
                    MessageType.Warning);
            }
        }

        private SkinnedMeshRenderer GetTargetRenderer()
        {
            return targetObject != null
                ? targetObject.GetComponent<SkinnedMeshRenderer>()
                : null;
        }

        private void Apply(SkinnedMeshRenderer renderer)
        {
            if (renderer == null)
            {
                Debug.LogError(T(TextKey.NoSkinnedMeshRendererWarning));
                return;
            }

            Mesh originalMesh = renderer.sharedMesh;
            if (originalMesh == null)
            {
                Debug.LogError(T(TextKey.NoMeshError));
                return;
            }

            int vertexCount = originalMesh.vertexCount;
            int shapeCount = originalMesh.blendShapeCount;
            if (shapeCount == 0)
            {
                Debug.LogError(T(TextKey.NoBlendShapeError));
                return;
            }

            Undo.RecordObject(renderer, T(TextKey.UndoName));

            Mesh mesh = Instantiate(originalMesh);
            mesh.name = originalMesh.name + "_baked";

            var shapes = ReadBlendShapeData(mesh, renderer, vertexCount, shapeCount);
            int denoiseCount = DenoiseShapeFrames(
                shapes,
                vertexCount,
                denoiseThreshold);
            var mixDeltas = CalculateMixDeltas(shapes, vertexCount);

            ApplyMixToBasis(mesh, mixDeltas, vertexCount);
            RecalculateShapeDeltas(shapes, mixDeltas, vertexCount, threshold);
            RebuildBlendShapes(mesh, shapes);

            renderer.sharedMesh = mesh;
            ResetBlendShapeWeights(renderer, shapeCount);

            string newPath = SaveMeshAsset(mesh, originalMesh);
            Debug.Log(string.Format(T(TextKey.DoneLog), denoiseCount, newPath));
        }

        private static List<ShapeInfo> ReadBlendShapeData(
            Mesh mesh,
            SkinnedMeshRenderer renderer,
            int vertexCount,
            int shapeCount)
        {
            var shapes = new List<ShapeInfo>();
            for (int shapeIndex = 0; shapeIndex < shapeCount; shapeIndex++)
            {
                var frames = ReadShapeFrames(mesh, shapeIndex, vertexCount);
                shapes.Add(new ShapeInfo
                {
                    Name = mesh.GetBlendShapeName(shapeIndex),
                    CurrentWeight = renderer.GetBlendShapeWeight(shapeIndex),
                    Frames = frames
                });
            }

            return shapes;
        }

        private static List<FrameInfo> ReadShapeFrames(
            Mesh mesh,
            int shapeIndex,
            int vertexCount)
        {
            int frameCount = mesh.GetBlendShapeFrameCount(shapeIndex);
            var frames = new List<FrameInfo>(frameCount);

            for (int frameIndex = 0; frameIndex < frameCount; frameIndex++)
            {
                var deltaVerts = new Vector3[vertexCount];
                var deltaNormals = new Vector3[vertexCount];
                var deltaTangents = new Vector3[vertexCount];

                mesh.GetBlendShapeFrameVertices(
                    shapeIndex,
                    frameIndex,
                    deltaVerts,
                    deltaNormals,
                    deltaTangents);

                frames.Add(new FrameInfo
                {
                    Weight = mesh.GetBlendShapeFrameWeight(shapeIndex, frameIndex),
                    DeltaVerts = deltaVerts,
                    DeltaNormals = deltaNormals,
                    DeltaTangents = deltaTangents
                });
            }

            return frames;
        }

        private static int DenoiseShapeFrames(
            List<ShapeInfo> shapes,
            int vertexCount,
            float denoiseThreshold)
        {
            int denoiseCount = 0;

            foreach (var shape in shapes)
            {
                foreach (var frame in shape.Frames)
                {
                    for (int vertexIndex = 0; vertexIndex < vertexCount; vertexIndex++)
                    {
                        float magnitude = frame.DeltaVerts[vertexIndex].magnitude;
                        if (magnitude <= 0f || magnitude > denoiseThreshold)
                        {
                            continue;
                        }

                        ClearFrameDelta(frame, vertexIndex);
                        denoiseCount++;
                    }
                }
            }

            return denoiseCount;
        }

        private static BlendShapeDeltas CalculateMixDeltas(
            List<ShapeInfo> shapes,
            int vertexCount)
        {
            var mixDeltas = new BlendShapeDeltas(vertexCount);

            foreach (var shape in shapes)
            {
                float weight = shape.CurrentWeight / 100f;
                if (Mathf.Abs(weight) < ActiveWeightEpsilon)
                {
                    continue;
                }

                var fullActivationFrame = shape.Frames[shape.Frames.Count - 1];
                for (int vertexIndex = 0; vertexIndex < vertexCount; vertexIndex++)
                {
                    mixDeltas.Vertices[vertexIndex] +=
                        weight * fullActivationFrame.DeltaVerts[vertexIndex];
                    mixDeltas.Normals[vertexIndex] +=
                        weight * fullActivationFrame.DeltaNormals[vertexIndex];
                    mixDeltas.Tangents[vertexIndex] +=
                        weight * fullActivationFrame.DeltaTangents[vertexIndex];
                }
            }

            return mixDeltas;
        }

        private static void ApplyMixToBasis(
            Mesh mesh,
            BlendShapeDeltas mixDeltas,
            int vertexCount)
        {
            Vector3[] vertices = mesh.vertices;
            for (int vertexIndex = 0; vertexIndex < vertexCount; vertexIndex++)
            {
                vertices[vertexIndex] += mixDeltas.Vertices[vertexIndex];
            }

            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        private static void RecalculateShapeDeltas(
            List<ShapeInfo> shapes,
            BlendShapeDeltas mixDeltas,
            int vertexCount,
            float threshold)
        {
            // Unity stores blend shapes as deltas, so affected vertices keep
            // their final local-space result after the basis moves.
            foreach (var shape in shapes)
            {
                foreach (var frame in shape.Frames)
                {
                    for (int vertexIndex = 0; vertexIndex < vertexCount; vertexIndex++)
                    {
                        float magnitude = frame.DeltaVerts[vertexIndex].magnitude;
                        if (magnitude <= threshold)
                        {
                            ClearFrameDelta(frame, vertexIndex);
                            continue;
                        }

                        frame.DeltaVerts[vertexIndex] -= mixDeltas.Vertices[vertexIndex];
                        frame.DeltaNormals[vertexIndex] -= mixDeltas.Normals[vertexIndex];
                        frame.DeltaTangents[vertexIndex] -= mixDeltas.Tangents[vertexIndex];
                    }
                }
            }
        }

        private static void RebuildBlendShapes(Mesh mesh, List<ShapeInfo> shapes)
        {
            mesh.ClearBlendShapes();

            foreach (var shape in shapes)
            {
                foreach (var frame in shape.Frames)
                {
                    mesh.AddBlendShapeFrame(
                        shape.Name,
                        frame.Weight,
                        frame.DeltaVerts,
                        frame.DeltaNormals,
                        frame.DeltaTangents);
                }
            }
        }

        private static void ClearFrameDelta(FrameInfo frame, int vertexIndex)
        {
            frame.DeltaVerts[vertexIndex] = Vector3.zero;
            frame.DeltaNormals[vertexIndex] = Vector3.zero;
            frame.DeltaTangents[vertexIndex] = Vector3.zero;
        }

        private static void ResetBlendShapeWeights(
            SkinnedMeshRenderer renderer,
            int shapeCount)
        {
            for (int shapeIndex = 0; shapeIndex < shapeCount; shapeIndex++)
            {
                renderer.SetBlendShapeWeight(shapeIndex, 0f);
            }
        }

        private static string SaveMeshAsset(Mesh mesh, Mesh originalMesh)
        {
            string originalPath = AssetDatabase.GetAssetPath(originalMesh);
            string directory = string.IsNullOrEmpty(originalPath)
                ? "Assets"
                : Path.GetDirectoryName(originalPath);
            string newPath = AssetDatabase.GenerateUniqueAssetPath(
                directory + "/" + mesh.name + ".asset");

            AssetDatabase.CreateAsset(mesh, newPath);
            AssetDatabase.SaveAssets();

            return newPath;
        }

        private void UpdateTitle()
        {
            titleContent = new GUIContent(T(TextKey.WindowTitle));
        }

        private string T(TextKey key)
        {
            LocalizedText text;
            return Texts.TryGetValue(key, out text)
                ? text.Get(CurrentLanguage)
                : key.ToString();
        }

        private Language CurrentLanguage
        {
            get
            {
                return language == Language.Auto
                    ? ResolveSystemLanguage()
                    : language;
            }
        }

        private static Language ResolveSystemLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Korean:
                    return Language.Korean;
                case SystemLanguage.Japanese:
                    return Language.Japanese;
                default:
                    return Language.English;
            }
        }

        private struct LocalizedText
        {
            private readonly string korean;
            private readonly string english;
            private readonly string japanese;

            public LocalizedText(string korean, string english, string japanese)
            {
                this.korean = korean;
                this.english = english;
                this.japanese = japanese;
            }

            public string Get(Language targetLanguage)
            {
                switch (targetLanguage)
                {
                    case Language.Korean:
                        return korean;
                    case Language.Japanese:
                        return japanese;
                    default:
                        return english;
                }
            }
        }

        private struct BlendShapeDeltas
        {
            public readonly Vector3[] Vertices;
            public readonly Vector3[] Normals;
            public readonly Vector3[] Tangents;

            public BlendShapeDeltas(int vertexCount)
            {
                Vertices = new Vector3[vertexCount];
                Normals = new Vector3[vertexCount];
                Tangents = new Vector3[vertexCount];
            }
        }

        private class ShapeInfo
        {
            public string Name;
            public float CurrentWeight;
            public List<FrameInfo> Frames;
        }

        private class FrameInfo
        {
            public float Weight;
            public Vector3[] DeltaVerts;
            public Vector3[] DeltaNormals;
            public Vector3[] DeltaTangents;
        }
    }
}
