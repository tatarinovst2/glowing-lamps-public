using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Controls;

namespace Kit.UI
{
    public class UICircularChooserScript : MonoBehaviour
    {
        private List<UICircularChoiceScript> _choices = new();
        protected List<UICircularChoiceScript> Choices => _choices;

        private UICircularChoiceScript _temporaryChoice;
        protected UICircularChoiceScript TemporaryChoice => _temporaryChoice;

        private UICircularChoiceScript _choice;
        protected UICircularChoiceScript Choice => _choice;

        [SerializeField]
        private GameObject _choicePrefab;
        protected GameObject ChoicePrefab => _choicePrefab;

        [SerializeField]
        private float _maxGapAngle = 180f;
        [SerializeField]
        private float _minIncrementBetweenChoices = 30f;
        [SerializeField]
        private float _centerOffset;
        [SerializeField]
        private float _radius = 235f;

        protected virtual void OnDisable()
        {
            FinalizeChoice();
        }

        protected virtual void FinalizeChoice()
        {
            _choice = _temporaryChoice;
        }

        protected virtual void SetTemporaryChoice(UICircularChoiceScript choice)
        {
            _temporaryChoice = choice;

            foreach (UICircularChoiceScript choiceScript in _choices)
            {
                choiceScript.OnSetTemporaryChoice(choice);
            }
        }

        protected virtual void Update()
        {
            UpdateChoicesPositions();
            UpdateTemporaryChoice();
        }

        private void UpdateChoicesPositions()
        {
            if (_choices.Count == 0)
            {
                return;
            }

            // Either half circle or enough space between choices
            float totalArc = MathF.Max(Mathf.Deg2Rad * _maxGapAngle,
                _minIncrementBetweenChoices * Mathf.Deg2Rad * (_choices.Count - 1));
            float angleIncrement = totalArc / _choices.Count;

            float startAngle = Mathf.PI / 2f - totalArc / 2f + angleIncrement / 2f;

            for (int i = 0; i < _choices.Count; i++)
            {
                float angle = startAngle + i * angleIncrement;
                _choices[i].transform.localPosition = VectorForAngleAndRadius(angle, _radius);
            }
        }

        private void UpdateTemporaryChoice()
        {
            if (_choices.Count == 0)
            {
                return;
            }

            Vector2 mousePosition;

            if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
            {
                mousePosition = ControlsScript.MousePosition();
            }
            else
            {
                // Vector2 inputCircle = new Vector2(ControlsScript.UIControls.StickWithName("Camera").Vector2.x * Mathf.Sqrt(1 - ControlsScript.UIControls.StickWithName("Camera").Vector2.y * ControlsScript.UIControls.StickWithName("Camera").Vector2.y * 0.5f),
                //     ControlsScript.UIControls.StickWithName("Camera").Vector2.y * Mathf.Sqrt(1 - ControlsScript.UIControls.StickWithName("Camera").Vector2.x * ControlsScript.UIControls.StickWithName("Camera").Vector2.x * 0.5f));
                // mousePosition = (Vector2)transform.position + VectorForAngleAndRadius(Mathf.Atan2(inputCircle.y, inputCircle.x), _radius);
                mousePosition = (Vector2)transform.position + ControlsScript.RightStick().normalized * _radius;
            }

            if (ControlsScript.MouseMovement() == new Vector2() &&
                ControlsScript.RightStick().magnitude <= 0.1f)
            {
                return;
            }

            UICircularChoiceScript closestWeaponToMouse = _choices[0];
            float minDistance = 100000f;

            foreach (UICircularChoiceScript choice in _choices)
            {
                float distance = Vector2.Distance(choice.gameObject.transform.position, mousePosition);

                if (distance < minDistance)
                {
                    closestWeaponToMouse = choice;
                    minDistance = distance;
                }
            }

            SetTemporaryChoice(closestWeaponToMouse);
        }

        private static Vector2 VectorForAngleAndRadius(float angle, float radius)
        {
            return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }
    }
}
