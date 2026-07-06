using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalLadderScript : MonoBehaviour
{
    [Header("Main variables")]
    [SerializeField]
    private Transform _upperTransform;
    public Transform UpperTransform => _upperTransform;

    [SerializeField]
    private Transform _lowerTransform;
    public Transform LowerTransform => _lowerTransform;

    [SerializeField]
    private float _maxLowerJump = 0.1f;
    public float MaxLowerJump => _maxLowerJump;

    [SerializeField]
    private float _maxUpperJump;
    public float MaxUpperJump => _maxUpperJump;

    [SerializeField]
    private float _lowerLeaveMargin = 0.1f;
    public float LowerLeaveMargin => _lowerLeaveMargin;

    [SerializeField]
    private float _upperLeaveMargin = 0.2f;
    public float UpperLeaveMargin => _upperLeaveMargin;

    [SerializeField]
    private float _upperStayMargin = 0.1f;
    public float UpperStayMargin => _upperStayMargin;

    [SerializeField]
    private float _extraBlockUpperPositionUpMovementBy = 0.1f;
    public float ExtraBlockUpperPositionUpMovementBy => _extraBlockUpperPositionUpMovementBy;

    [SerializeField]
    private AudioClip _climbingAudioClip;
    public AudioClip ClimbingAudioClip => _climbingAudioClip;

    [SerializeField]
    private AudioClip _descendingAudioClip;
    public AudioClip DescendingAudioClip => _descendingAudioClip;

    [SerializeField]
    private bool _adjustZPosition;
    public bool AdjustZPosition => _adjustZPosition;

    [SerializeField]
    private float _extraDepth;
    public float ExtraDepth => _extraDepth;
}
