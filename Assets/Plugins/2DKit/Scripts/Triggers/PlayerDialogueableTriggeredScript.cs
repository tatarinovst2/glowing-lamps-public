using System.Collections.Generic;
using Kit.Dialogue;
using Kit.Lines;
using Kit.RNG;
using UnityEngine;

namespace Kit.Interaction
{
    public class PlayerDialogueableTriggeredScript : MonoBehaviour
    {
        [SerializeField]
        private Line _line;
        [SerializeField]
        private LineSet _lineSet;

        [Header("For multiple lines:")]
        [SerializeField]
        private List<Line> _lines = new();
        private Generator<Line> _linesGenerator;

        private ITriggering _triggering;
        private void Start()
        {
            _triggering = GetComponent<ITriggering>();

            if (_triggering == null)
            {
                Debug.LogError("PlayerDialogueableTriggeredScript: No ITriggering found on GameObject.");
                return;
            }

            _triggering.OnTriggerFireEvent += OnTriggerFired;

            if (_lines.Count > 0)
            {
                _linesGenerator = new Generator<Line>(_lines);
            }
        }

        private void OnDestroy()
        {
            if (_triggering == null)
            {
                return;
            }

            _triggering.OnTriggerFireEvent -= OnTriggerFired;
        }

        private void OnTriggerFired(ITriggering triggering, GameObject initiatorObject)
        {
            if (_line != null)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_line);
            }
            else if (_lineSet != null)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_lineSet);
            }
            else if (_lines.Count > 0)
            {
                PlayerDialogueableScript.Instance.SayLinesWrapper(_linesGenerator.Next());
            }
        }
    }
}
