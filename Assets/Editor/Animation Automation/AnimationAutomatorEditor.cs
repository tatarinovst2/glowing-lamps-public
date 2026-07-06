using System;
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Object = UnityEngine.Object;

internal class NaturalSortComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        // Use a regular expression to split the strings into numeric and non-numeric parts.
        var regex = new Regex(@"(\d+)|(\D+)");
        var xParts = regex.Matches(x);
        var yParts = regex.Matches(y);
        int maxParts = Math.Min(xParts.Count, yParts.Count);

        for (int i = 0; i < maxParts; i++)
        {
            string xPart = xParts[i].Value;
            string yPart = yParts[i].Value;

            // If both parts can be parsed as numbers, then compare them numerically.
            if (int.TryParse(xPart, out int xNum) && int.TryParse(yPart, out int yNum))
            {
                int numCompare = xNum.CompareTo(yNum);
                if (numCompare != 0)
                    return numCompare;
            }
            else
            {
                // Otherwise, compare them lexicographically.
                int strCompare = string.Compare(xPart, yPart, StringComparison.Ordinal);
                if (strCompare != 0)
                    return strCompare;
            }
        }
        // If all parts compared equal, the one with more parts is greater.
        return xParts.Count.CompareTo(yParts.Count);
    }
}

public class AnimationAutomatorEditor : EditorWindow
{
    [SerializeField]
    private string _animationsFolderPath = "Assets/CharacterAnimations";
    [SerializeField]
    private string _customAnimationsFolderPath = "Assets/CustomAnimations";
    [SerializeField]
    private AnimationAutomatorConfig _config;
    [SerializeField]
    private string _characterName;
    [SerializeField]
    private AnimatorOverrideController _animatorOverrideController;

    private Object _animationsFolderObject;
    private Object _customAnimationsFolderObject;

    [MenuItem("Tools/Animation Automator")]
    public static void ShowWindow()
    {
        GetWindow<AnimationAutomatorEditor>("Animation Clip Creator");
    }

    private void OnGUI()
    {
        GUILayout.Label("Animation Clip Creator", EditorStyles.boldLabel);
        _animationsFolderObject = GetPathPropertyFromAssetObject(_animationsFolderObject, ref _animationsFolderPath);
        _customAnimationsFolderObject = GetPathPropertyFromAssetObject(_customAnimationsFolderObject, ref _customAnimationsFolderPath, "Custom Animations Folder Path");
        _config = (AnimationAutomatorConfig)EditorGUILayout.ObjectField("Config", _config, typeof(AnimationAutomatorConfig), false);
        _characterName = EditorGUILayout.TextField("Character Name", _characterName);

        if (GUILayout.Button("Create Animation Clips"))
        {
            CreateAnimationClips();
        }

        _animatorOverrideController = (AnimatorOverrideController)EditorGUILayout.ObjectField(
            "Animator Override Controller", _animatorOverrideController, typeof(AnimatorOverrideController), false);

        if (GUILayout.Button("Fill Animator Override Controller"))
        {
            FillAnimatorOverrideController();
        }
    }

    private static Object GetPathPropertyFromAssetObject(Object obj, ref string property, string label = "Animations Folder Path")
    {
        Object folderAssetObj = null;
        string existingFolderPath = property;
        if (!string.IsNullOrEmpty(existingFolderPath))
        {
            folderAssetObj = AssetDatabase.LoadAssetAtPath<Object>(existingFolderPath);
        }
        Object newFolderAssetObj = EditorGUILayout.ObjectField(label, folderAssetObj, typeof(Object), false);
        if (newFolderAssetObj == folderAssetObj)
        {
            return folderAssetObj;
        }
        if (newFolderAssetObj != null)
        {
            string newPath = AssetDatabase.GetAssetPath(newFolderAssetObj);
            if (!string.IsNullOrEmpty(newPath) && Directory.Exists(newPath))
            {
                property = newPath;
                return newFolderAssetObj;
            }
        }
        return null;
    }

    private void CreateAnimationClips()
    {
        if (_config == null)
        {
            Debug.LogError("No config provided.");
            return;
        }

        if (_animationsFolderPath == null)
        {
            Debug.LogError("No Animations Folder Path provided.");
            return;
        }

        foreach (var animation in _config.Animations)
        {
            string defaultFolderPath = System.IO.Path.Combine(_animationsFolderPath, animation.AnimationFolderName);
            string animationFolderPath = "";

            if (_customAnimationsFolderPath != null &&
                Directory.Exists(System.IO.Path.Combine(_customAnimationsFolderPath, animation.AnimationFolderName)))
            {
                animationFolderPath = System.IO.Path.Combine(_customAnimationsFolderPath, animation.AnimationFolderName);
            }
            else if (Directory.Exists(defaultFolderPath))
            {
                animationFolderPath = defaultFolderPath;
            }
            else
            {
                if (_customAnimationsFolderPath == null)
                {
                    Debug.LogError($"Folder not found: {defaultFolderPath}");
                }
                else
                {
                    Debug.LogError($"Folder not found: {System.IO.Path.Combine(_customAnimationsFolderPath, animation.AnimationFolderName)} or {defaultFolderPath}");
                }

                continue;
            }

            List<string> allFilePaths = Directory.GetFiles(animationFolderPath, "*.png").ToList();
            allFilePaths.Sort(new NaturalSortComparer());
            allFilePaths.RemoveAll(fp => System.IO.Path.GetFileName(fp).StartsWith("._"));

            // --- Separate Main Animation PNGs ---
            // Main PNGs are considered those that do not have an extra identifier.
            // We exclude any file that contains "_" + any extra child name.
            List<string> mainFilePaths = allFilePaths.Where(fp =>
            {
                string fileName = System.IO.Path.GetFileName(fp);
                foreach (var extra in animation.ExtraAnimations)
                {
                    if (fileName.Contains("_" + extra.ChildName))
                        return false;
                }
                return true;
            }).ToList();
            mainFilePaths.Sort(new NaturalSortComparer());

            if (mainFilePaths.Count == 0)
            {
                Debug.LogError($"No main PNG files found in folder: {animationFolderPath}");
                continue;
            }

            // If no frame indexes are provided, automatically use the full range of available images.
            List<int> frameIndexes = (animation.FrameIndexes == null || animation.FrameIndexes.Count == 0)
                ? Enumerable.Range(1, mainFilePaths.Count).ToList()
                : animation.FrameIndexes;

            List<Sprite> mainSprites = new List<Sprite>();
            foreach (var frameIndex in frameIndexes)
            {
                int spriteIndex = frameIndex - 1; // Image numbers start at 1, so subtract 1 for 0-based indexing.
                if (spriteIndex < 0 || spriteIndex >= mainFilePaths.Count)
                {
                    Debug.LogError($"Frame index {frameIndex} is out of bounds for main animation in folder: {animationFolderPath}");
                    continue;
                }
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(mainFilePaths[spriteIndex]);
                if (sprite == null)
                {
                    Debug.LogError($"Could not load main sprite at path {mainFilePaths[spriteIndex]}");
                    continue;
                }
                mainSprites.Add(sprite);
            }

            AnimationClip animationClip = new AnimationClip
            {
                frameRate = animation.FrameRate,
            };

            AnimationClipSettings clipSettings = new AnimationClipSettings
            {
                loopTime = animation.Looped
            };

            AnimationUtility.SetAnimationClipSettings(animationClip, clipSettings);

            EditorCurveBinding mainBinding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] mainKeyFrames = new ObjectReferenceKeyframe[mainSprites.Count];
            for (int i = 0; i < mainSprites.Count; i++)
            {
                mainKeyFrames[i] = new ObjectReferenceKeyframe
                {
                    time = i / animation.FrameRate,
                    value = mainSprites[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(animationClip, mainBinding, mainKeyFrames);

            foreach (var extra in animation.ExtraAnimations)
            {
                List<string> extraFilePaths = Directory.GetFiles(animationFolderPath, "*.png")
                    .Where(fp => System.IO.Path.GetFileName(fp).Contains("_" + extra.ChildName))
                    .ToList();
                extraFilePaths.Sort(new NaturalSortComparer());

                if (extraFilePaths.Count != frameIndexes.Count)
                {
                    Debug.LogError($"Extra animation for child '{extra.ChildName}' in folder '{animationFolderPath}' " +
                        $"has a mismatched frame count. Expected {frameIndexes.Count} frames. Skipping extra animation.");
                    continue;
                }

                List<Sprite> extraSprites = new List<Sprite>();
                foreach (var frameIndex in frameIndexes)
                {
                    int extraIndex = frameIndex - 1;
                    if (extraIndex < 0 || extraIndex >= extraFilePaths.Count)
                    {
                        Debug.LogError($"Extra frame index {frameIndex} for child '{extra.ChildName}' is out of bounds in folder: {animationFolderPath}");
                        continue;
                    }
                    Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(extraFilePaths[extraIndex]);
                    if (sprite == null)
                    {
                        Debug.LogError($"Could not load extra sprite at path {extraFilePaths[extraIndex]} for child '{extra.ChildName}'");
                        continue;
                    }
                    extraSprites.Add(sprite);
                }

                if (extraSprites.Count != mainSprites.Count)
                {
                    Debug.LogError($"Mismatch in sprite count for extra animation on child '{extra.ChildName}'. Expected {mainSprites.Count} frames, got {extraSprites.Count}. Skipping this extra animation.");
                    continue;
                }

                EditorCurveBinding extraBinding = new EditorCurveBinding
                {
                    type = typeof(SpriteRenderer),
                    path = extra.ChildName,
                    propertyName = "m_Sprite"
                };

                ObjectReferenceKeyframe[] extraKeyFrames = new ObjectReferenceKeyframe[extraSprites.Count];
                for (int i = 0; i < extraSprites.Count; i++)
                {
                    extraKeyFrames[i] = new ObjectReferenceKeyframe
                    {
                        time = i / animation.FrameRate,
                        value = extraSprites[i]
                    };
                }

                AnimationUtility.SetObjectReferenceCurve(animationClip, extraBinding, extraKeyFrames);
            }

            string animationClipPath = System.IO.Path.Combine(animationFolderPath, $"{_characterName}_{animation.AnimationName}.anim");
            if (File.Exists(animationClipPath))
            {
                File.Delete(animationClipPath);
            }
            AssetDatabase.CreateAsset(animationClip, animationClipPath);
            AssetDatabase.SaveAssets();
        }
    }

    private void FillAnimatorOverrideController()
    {
        if (_animatorOverrideController == null)
        {
            Debug.LogError("No Animator Override Controller provided.");
            return;
        }

        if (_config == null)
        {
            Debug.LogError("No config provided.");
            return;
        }

        foreach (var animation in _config.Animations)
        {
            AnimationClip animationClip = null;

            if (!string.IsNullOrEmpty(_customAnimationsFolderPath))
            {
                string customAnimationFolderPath = System.IO.Path.Combine(_customAnimationsFolderPath, animation.AnimationFolderName);
                string customAnimationClipPath = System.IO.Path.Combine(customAnimationFolderPath, $"{_characterName}_{animation.AnimationName}.anim");
                animationClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(customAnimationClipPath);
            }

            if (animationClip == null)
            {
                string animationFolderPath = System.IO.Path.Combine(_animationsFolderPath, animation.AnimationFolderName);
                string animationClipPath = System.IO.Path.Combine(animationFolderPath, $"{_characterName}_{animation.AnimationName}.anim");
                animationClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(animationClipPath);
            }

            if (animationClip == null)
            {
                Debug.LogError($"Animation Clip not found for animation '{animation.AnimationName}'.");
                continue;
            }

            AnimationClip[] allClips = _animatorOverrideController.animationClips;
            AnimationClip overrideClip = null;

            foreach (var clip in allClips)
            {
                if (clip.name.EndsWith("_" + animation.AnimationName))
                {
                    overrideClip = clip;
                    break;
                }
            }

            if (overrideClip == null)
            {
                Debug.LogError($"No animation found in the Animator Override Controller that ends with: {animation.AnimationName}");
                continue;
            }

            _animatorOverrideController[overrideClip.name] = animationClip;
        }

        EditorUtility.SetDirty(_animatorOverrideController);
        AssetDatabase.SaveAssets();
    }
}
