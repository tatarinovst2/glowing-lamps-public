using System.Collections.Generic;
using Kit.Lines;
using UnityEngine;

[CreateAssetMenu(fileName = "CommonLinesConfiguration", menuName = "GL/CommonLinesConfiguration")]
public class CommonLinesConfiguration : ScriptableObject
{
    [SerializeField]
    private List<Line> _generalLines;
    public IReadOnlyList<Line> GeneralLines => _generalLines;

    [SerializeField]
    private List<Line> _highAwarenessLines;
    public IReadOnlyList<Line> HighAwarenessLines => _highAwarenessLines;

    [SerializeField]
    private List<Line> _goingToCheckLines;
    public IReadOnlyList<Line> GoingToCheckLines => _goingToCheckLines;

    [SerializeField]
    private List<Line> _sawPlayerLines;
    public IReadOnlyList<Line> SawPlayerLines => _sawPlayerLines;

    [SerializeField]
    private List<Line> _actionLines;
    public IReadOnlyList<Line> ActionLines => _actionLines;

    [SerializeField]
    private List<Line> _postLines;
    public IReadOnlyList<Line> PostLines => _postLines;

    [SerializeField]
    private List<Line> _leftPostLines;
    public IReadOnlyList<Line> LeftPostLines => _leftPostLines;

    [SerializeField]
    private List<Line> _heardShatteredObjectLines;
    public IReadOnlyList<Line> HeardShatteredObjectLines => _heardShatteredObjectLines;

    [SerializeField]
    private List<Line> _foundNothingSuspicious;
    public IReadOnlyList<Line> FoundNothingSuspicious => _foundNothingSuspicious;

    [SerializeField]
    private List<Line> _sawTeammateBodyLines;
    public IReadOnlyList<Line> SawTeammateBodyLines => _sawTeammateBodyLines;

    [SerializeField]
    private List<Line> _objectBlockingTeleporterFoundLines;
    public IReadOnlyList<Line> ObjectBlockingTeleporterFoundLines => _objectBlockingTeleporterFoundLines;

    [SerializeField]
    private List<Line> _alarmSuccessLines;
    public IReadOnlyList<Line> AlarmSuccessLines => _alarmSuccessLines;

    [SerializeField]
    private List<Line> _noAlarmManageOnOnesOwnLines;
    public IReadOnlyList<Line> NoAlarmManageOnOnesOwnLines => _noAlarmManageOnOnesOwnLines;

    [SerializeField]
    private List<Line> _noOfficerAnswerForAlarmLines;
    public IReadOnlyList<Line> NoOfficerAnswerForAlarmLines => _noOfficerAnswerForAlarmLines;

    [SerializeField]
    private List<Line> _runmanIgnoreLines;
    public IReadOnlyList<Line> RunmanIgnoreLines => _runmanIgnoreLines;

    [SerializeField]
    private List<Line> _sawPlayerRespawnLines;
    public IReadOnlyList<Line> SawPlayerRespawnLines => _sawPlayerRespawnLines;

    [SerializeField]
    private Line _distractionCallingLine;
    public Line DistractionCallingLine => _distractionCallingLine;

    [SerializeField]
    private List<Line> _followingDistractionCallingLines;
    public IReadOnlyList<Line> FollowingDistractionCallingLines => _followingDistractionCallingLines;

    [SerializeField]
    private List<Line> _accusingPlayerLines;
    public IReadOnlyList<Line> AccusingPlayerLines => _accusingPlayerLines;

    [SerializeField]
    private List<Line> _fleeingLines;
    public IReadOnlyList<Line> FleeingLines => _fleeingLines;

    [SerializeField]
    private List<Line> _missingKeyLines;
    public IReadOnlyList<Line> MissingKeyLines => _missingKeyLines;

    [SerializeField]
    private List<Line> _lockedDoorLines;
    public IReadOnlyList<Line> LockedDoorLines => _lockedDoorLines;
}
