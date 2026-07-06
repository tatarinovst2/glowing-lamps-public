using System;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Serialization;

public class BotDebugScript : MonoBehaviour
{
    [SerializeField]
    private bool _doNotRepeatInfo;
    [SerializeField]
    private bool _debugState;
    [SerializeField]
    private bool _debugOnSetState;
    [SerializeField]
    private bool _debugMovement;
    [FormerlySerializedAs("_debugLadderMovement")]
    [SerializeField] 
    private bool _debugStairsMovement;
    [SerializeField] 
    private bool _debugVerticalLadderMovement;
    [SerializeField]
    private bool _debugPosition;
    [SerializeField]
    private bool _debugActions;
    [SerializeField]
    private bool _debugOnAddTemporaryAction;
    [SerializeField]
    private bool _debugHealth;
    [SerializeField]
    private bool _debugCombat;

    private BotScript _botScript;
    private CombatBotScript _combatBotScript;

    private string _previousDebug = "";

    private void Awake()
    {
        _botScript = GetComponent<BotScript>();

        if (_botScript is null)
        {
            Debug.LogError("BotDebugScript: BotScript not found!");
            enabled = false;
        }

        _combatBotScript = GetComponent<CombatBotScript>();
    }

    private void OnEnable()
    {
        if (_debugOnSetState)
        {
            _botScript.OnStateSetEvent += OnOnSetState;
        }

        if (_debugOnAddTemporaryAction)
        {
            _botScript.OnTemporaryActionAddedEvent += OnTemporaryActionAdded;
        }
    }

    private void OnDisable()
    {
        if (_debugOnSetState)
        {
            _botScript.OnStateSetEvent -= OnOnSetState;
        }

        if (_debugOnAddTemporaryAction)
        {
            _botScript.OnTemporaryActionAddedEvent -= OnTemporaryActionAdded;
        }
    }

    private void OnOnSetState(State state, State oldState)
    {
        if (_debugOnSetState)
        {
            Debug.Log($"Bot: {_botScript.BotTag} State: {state} OldState: {oldState}");
        }
    }

    private void OnTemporaryActionAdded(Action action, bool first)
    {
        if (_debugOnAddTemporaryAction)
        {
            Debug.Log($"Bot: {_botScript.BotTag} TemporaryActionAdded: {action} First: {first}");
        }
    }

    private string DebugPosition()
    {
        StringBuilder sb = new StringBuilder();
        
        sb.Append($"Position: {_botScript.transform.position}\n");
        
        return sb.ToString();
    }

    private string DebugMovement()
    {
        StringBuilder sb = new StringBuilder();
        
        sb.Append($"Movement: {_botScript.Movement}\n");
        sb.Append($"Movement Speed: {_botScript.Speed}\n");
        sb.Append($"IsFlipped: {_botScript.IsFlipped}\n");
        
        return sb.ToString();
    }

    private string DebugStairsMovement()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($"Already On Stairs: {_botScript.AlreadyToStairs}\n");
        sb.Append($"Ready To Stairs: {_botScript.ReadyToStairs}\n");
        sb.Append($"Current ladder: {_botScript.CurrentLadderScript}\n");

        return sb.ToString();
    }

    private string DebugVerticalLadderMovement()
    {
        StringBuilder sb = new StringBuilder();
        
        sb.Append($"Already To Vertical Ladder: {_botScript.AlreadyToVerticalLadder}\n");
        sb.Append($"Possible Vertical Ladder: {_botScript.PossibleVerticalLadderScript}\n");

        return sb.ToString();
    }
    
    private string DebugActions()
    {
        StringBuilder sb = new StringBuilder();

        Action action = _botScript.GetCurrentAction();
        
        if (action is null)
        {
            sb.Append("Action: None\n");
            return sb.ToString();
        }
        
        sb.Append(action.ToString());
        
        return sb.ToString();
    }

    private string DebugHealth()
    {
        StringBuilder sb = new StringBuilder();
        
        sb.Append($"Health: {_botScript.Health}\n");
        
        return sb.ToString();
    }

    private string DebugCombat()
    {
        if (_combatBotScript is null)
        {
            return $"CombatBotScript not found! Can't debug combat: {_botScript.BotTag}";
        }
        
        StringBuilder sb = new StringBuilder();

        sb.Append($"CombatMode: {_combatBotScript.CombatMode}\n");
        
        if (_combatBotScript.HostileTarget is not null)
        {
            sb.Append($"Hostile visibility: {_combatBotScript.HostileTarget.Visibility}\n");
        }

        if (_combatBotScript.CombatMode == CombatMode.CloseCombat)
        {
            sb.Append($"CloseCombatMode: {_combatBotScript.CloseCombatState}\n");
        }

        return sb.ToString();
    }

    private static string DetectStringDifferences(string oldString, string newString)
    {
        string[] oldLines = oldString.Split('\n');
        string[] newLines = newString.Split('\n');
        
        StringBuilder sb = new StringBuilder();
        
        foreach (string newLine in newLines)
        {
            bool isDifferent = true;
            
            foreach (string oldLine in oldLines)
            {
                if (newLine == oldLine)
                {
                    isDifferent = false;
                    break;
                }
            }
            
            if (isDifferent)
            {
                sb.Append($"{newLine} +++++++\n");
            }
            else
            {
                sb.Append($"{newLine}\n");
            }
        }
        
        return sb.ToString();
    }

    private void LateUpdate()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append($"Debugging bot: {_botScript.BotTag}\n");

        if (_debugState)
        {
            sb.Append($"State: {_botScript.State}\n");
        }

        if (_debugPosition)
        {
            sb.Append(DebugPosition());
        }

        if (_debugMovement)
        {
            sb.Append(DebugMovement());
        }

        if (_debugStairsMovement)
        {
            sb.Append(DebugStairsMovement());
        }

        if (_debugVerticalLadderMovement)
        {
            sb.Append(DebugVerticalLadderMovement());
        }

        if (_debugActions)
        {
            sb.Append(DebugActions());
        }

        if (_debugHealth)
        {
            sb.Append(DebugHealth());
        }

        if (_debugCombat)
        {
            sb.Append(DebugCombat());
        }

        if (sb.ToString().Count(c => c == '\n') == 1)
        {
            return;
        }

        if (_doNotRepeatInfo && _previousDebug == sb.ToString())
        {
            return;
        }

        if (_previousDebug != "")
        {
            Debug.Log(DetectStringDifferences(_previousDebug, sb.ToString()));
        }
        else
        {
            Debug.Log(sb.ToString());
        }

        _previousDebug = sb.ToString();
    }
}
