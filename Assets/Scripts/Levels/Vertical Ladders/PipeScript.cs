using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeScript : VerticalLadderScript
{
    [SerializeField]
    private bool _shouldHumanoidBeFlipped = false;
    public bool ShouldHumanoidBeFlipped => _shouldHumanoidBeFlipped;

    [SerializeField]
    private AudioClip[] _randomClimbingAudioClips;
    public AudioClip[] RandomClimbingAudioClips => _randomClimbingAudioClips;

    [SerializeField]
    private PipeUpperHookScript _pipeUpperHookScript;
    public PipeUpperHookScript PipeUpperHookScript => _pipeUpperHookScript;
}
