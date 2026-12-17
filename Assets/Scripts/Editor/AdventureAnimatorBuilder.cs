#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class AdventureAnimatorBuilder
{
    private const string AnimFolder = "Assets/Animations";
    private const string SpriteFolder = "Assets/Sprites/Character";
    private const string ControllerPath = AnimFolder + "/player.controller";

    [MenuItem("2D Adventure/Build Animator & Clips")]
    public static void Build()
    {
        EnsureFolder("Assets", "Animations");

        AnimationClip idle = BuildSpriteClip("idle", "Idle");
        AnimationClip run = BuildSpriteClip("run", "Run");
        AnimationClip jump = BuildSpriteClip("jump", "Jump");
        BuildPopupClip();

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        }
        else
        {
            for (int i = controller.parameters.Length - 1; i >= 0; i--)
                controller.RemoveParameter(controller.parameters[i]);
            AnimatorStateMachine oldMachine = controller.layers[0].stateMachine;
            for (int i = oldMachine.states.Length - 1; i >= 0; i--)
                oldMachine.RemoveState(oldMachine.states[i].state);
        }

        controller.AddParameter("state", AnimatorControllerParameterType.Int);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;

        AnimatorState idleState = AddState(machine, "Idle", idle, new Vector3(260f, 140f, 0f));
        AnimatorState runState = AddState(machine, "Run", run, new Vector3(260f, 40f, 0f));
        AnimatorState jumpState = AddState(machine, "Jump", jump, new Vector3(260f, -60f, 0f));

        AddTransition(machine, idleState, 0);
        AddTransition(machine, runState, 1);
        AddTransition(machine, jumpState, 2);

        player p = UnityEngine.Object.FindObjectOfType<player>();
        if (p != null)
        {
            Animator animator = p.GetComponent<Animator>();
            if (animator != null) animator.runtimeAnimatorController = controller;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[2D Adventure] Animator dan animation clip siap digunakan.");
    }

    private static AnimatorState AddState(AnimatorStateMachine machine, string name, AnimationClip clip, Vector3 position)
    {
        AnimatorState state = machine.AddState(name, position);
        if (clip != null) state.motion = clip;
        return state;
    }

    private static void AddTransition(AnimatorStateMachine machine, AnimatorState target, int value)
    {
        AnimatorStateTransition transition = machine.AddAnyStateTransition(target);
        transition.AddCondition(AnimatorConditionMode.Equals, value, "state");
        transition.hasExitTime = false;
        transition.duration = 0.05f;
        transition.canTransitionToSelf = false;
    }

    private static AnimationClip BuildSpriteClip(string clipName, string prefix)
    {
        string path = AnimFolder + "/" + clipName + ".anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.frameRate = 12f;
        clip.wrapMode = WrapMode.Loop;

        string[] files = Directory.GetFiles(Path.Combine(Application.dataPath, "Sprites/Character"), prefix + " (*).png");
        System.Array.Sort(files, (a, b) => ExtractNumber(a).CompareTo(ExtractNumber(b)));

        List<ObjectReferenceKeyframe> keys = new List<ObjectReferenceKeyframe>();
        for (int i = 0; i < files.Length; i++)
        {
            string assetPath = "Assets" + files[i].Substring(Application.dataPath.Length).Replace("\\", "/");
            PrepareSprite(assetPath);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null) continue;

            ObjectReferenceKeyframe key = new ObjectReferenceKeyframe();
            key.time = i / clip.frameRate;
            key.value = sprite;
            keys.Add(key);
        }

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        if (keys.Count > 0) AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static void BuildPopupClip()
    {
        string path = AnimFolder + "/popup.anim";
        AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null) AssetDatabase.DeleteAsset(path);

        AnimationClip clip = new AnimationClip();
        AssetDatabase.CreateAsset(clip, path);
        clip.frameRate = 60f;
        clip.wrapMode = WrapMode.Once;

        AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.2f, 1f));
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.x"), curve);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalScale.y"), curve);
        EditorUtility.SetDirty(clip);
    }

    private static void PrepareSprite(string assetPath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        if (importer.textureType == TextureImporterType.Sprite && importer.spritePixelsPerUnit == 32f) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 32f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
    }

    private static int ExtractNumber(string path)
    {
        Match match = Regex.Match(Path.GetFileNameWithoutExtension(path), @"\d+");
        int number;
        return match.Success && int.TryParse(match.Value, out number) ? number : 0;
    }
}
#endif
