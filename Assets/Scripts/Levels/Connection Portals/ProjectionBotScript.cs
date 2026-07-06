using UnityEngine;

public class ProjectionBotScript : MonoBehaviour
{
    private ProjectionTalkKeyInteractableScript _projectionTalkKeyInteractableScript;

    public void Configure(BotScript botScript)
    {
        _projectionTalkKeyInteractableScript = GetComponent<ProjectionTalkKeyInteractableScript>();

        if (_projectionTalkKeyInteractableScript != null)
        {
            _projectionTalkKeyInteractableScript.Configure(botScript);
        }
        else
        {
            Debug.LogError("ProjectionTalkKeyInteractableScript not found on " + gameObject.name);
        }

        GLDialogueableNpcScript glDialogueableNpcScript = botScript.GetComponent<GLDialogueableNpcScript>();

        if (glDialogueableNpcScript != null)
        {
            glDialogueableNpcScript.SetProjectionTalkKeyInteractableScript(_projectionTalkKeyInteractableScript);
        }
        else
        {
            Debug.LogError("GLDialogueableNpcScript not found on botScript for " + gameObject.name);
        }
    }
}
