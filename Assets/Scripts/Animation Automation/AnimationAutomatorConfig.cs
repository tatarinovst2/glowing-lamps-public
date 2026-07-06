using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimationAutomatorConfig", menuName = "Animation/Animation Automator Config")]
public class AnimationAutomatorConfig : ScriptableObject
{
    [SerializeField]
    private List<AutomatedAnimation> _animations = new();
    public List<AutomatedAnimation> Animations => _animations;
}

[Serializable]
public class AutomatedAnimation
{
    [SerializeField]
    private string _animationName;
    public string AnimationName => _animationName;
    [SerializeField]
    private string _animationFolderName;
    public string AnimationFolderName => _animationFolderName;
    [SerializeField]
    private List<int> _frameIndexes;
    public List<int> FrameIndexes => _frameIndexes;
    [SerializeField]
    private float _frameRate;
    public float FrameRate => _frameRate;
    [SerializeField]
    private bool _looped;
    public bool Looped => _looped;

    [SerializeField]
    private List<AutomatedAnimationExtra> _extraAnimations = new();
    public List<AutomatedAnimationExtra> ExtraAnimations => _extraAnimations;
}

[Serializable]
public class AutomatedAnimationExtra
{
    [SerializeField]
    private string _childName;
    public string ChildName => _childName;
}
