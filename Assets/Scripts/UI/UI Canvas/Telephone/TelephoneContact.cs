using Kit.Dialogue;
using UnityEngine;

[System.Serializable]
public class TelephoneContact
{
    [SerializeField]
    private string _number;
    public string Number => _number;

    [SerializeField]
    private DialogueStarter _dialogueStarter;
    public DialogueStarter DialogueStarter => _dialogueStarter;

    [SerializeField]
    private BotScript _botScript; // Optional
    public BotScript BotScript => _botScript;

    [SerializeField]
    private TelephoneScript _telephoneScript; // Optional
    public TelephoneScript TelephoneScript => _telephoneScript;
}
