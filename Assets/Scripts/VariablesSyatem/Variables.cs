using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Kit.Settings;

[System.Serializable]
public class UniversalVariable
{
    [UnityEngine.Serialization.FormerlySerializedAs("valueOnEasy")]
    public float valueOnStoryMode;
    [UnityEngine.Serialization.FormerlySerializedAs("valueOnMedium")]
    public float valueOnStandard;

    public float ReturnValue(Difficulty difficulty)
    {
        switch (difficulty)
        {
            case Difficulty.StoryMode:
                return valueOnStoryMode;
            case Difficulty.Standard:
                return valueOnStandard;
            default:
                return valueOnStandard;
        }
    }

    public float ReturnValue()
    {
        return ReturnValue(VariablesSystem.Instance.CurrentDifficulty);
    }
}

[System.Serializable]
[CreateAssetMenu()]
public class Variables : ScriptableObject
{
    // Input

    public float maxKeyDownTimeForClickPC = 0.15f;
    public float maxKeyDownTimeForClickConsole = 0.3f;

    [Header("UI")]
    public float extraMaxYShiftForInGameUI;

    // Enemy vision

    [Header("BotVision")]
    [Space(10f)]
    public UniversalVariable visionAwarenessGrowth;
    public UniversalVariable visionAwarenessGrowthIfCrouching;

    public UniversalVariable backwardsVisionDistanceX;
    public UniversalVariable visionDistanceX;
    public UniversalVariable visionDistanceY;

    public float visionForOtherBotsDistanceX;
    public float visionForOtherBotsDistanceY;

    [Header("BotHearing")]
    [Space(10f)]
    public float maxSoundDistanceNormal;
    public UniversalVariable playerRunningSoundPerUnit;
    public UniversalVariable playerMediumSoundPerUnit;
    public UniversalVariable playerCrouchingAndSlowlyWalkingSoundPerUnit;

    public UniversalVariable doorSoundIntensityCrouchingOrWalkingSlowly;
    public UniversalVariable doorSoundIntensityMedium;
    public UniversalVariable doorBlowIntensity;

    public UniversalVariable stealthAttackSoundIntensity;
    public UniversalVariable droppingBodySoundIntensity;

    [Header("CloseCombat")]
    [Space(10f)]
    public UniversalVariable timeForBlockToWeaken;
    public UniversalVariable timeForAbsoluteBlock;
    public UniversalVariable attackBanTimeAfterAttack;

    public UniversalVariable timeWhenHealthRegenerationStarts;

    public float VisionDistanceXFor(BotScript botScript, Difficulty difficulty)
    {
        if (botScript.IsHostileTargetNull() == false)
        {
            if (botScript.HostileTarget.ReturnHumanoidType() == HumanoidType.Player)
            {
                return visionDistanceX.ReturnValue(difficulty);
            }
        }

        return visionForOtherBotsDistanceX;
    }

    public float VisionDistanceYFor(BotScript botScript, Difficulty difficulty)
    {
        if (botScript.IsHostileTargetNull() == false)
        {
            if (botScript.HostileTarget.ReturnHumanoidType() == HumanoidType.Player)
            {
                return visionDistanceY.ReturnValue(difficulty);
            }
        }

        return visionForOtherBotsDistanceY;
    }
}
