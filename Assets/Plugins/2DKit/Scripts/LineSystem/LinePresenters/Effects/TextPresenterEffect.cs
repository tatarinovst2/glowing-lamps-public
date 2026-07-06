using TMPro;
using UnityEngine;

namespace Kit.Lines
{
    public enum ValueType
    {
        None,
        String,
        Integer,
        Float
    }

    [CreateAssetMenu(menuName = "Kit/Lines/TextPresenterEffect")]
    public class TextPresenterEffect : ScriptableObject
    {
        [SerializeField]
        private string _name;
        public string Name => _name;
        [SerializeField]
        private bool _mustBeClosed;
        public bool MustBeClosed => _mustBeClosed;
        [SerializeField]
        private bool _requireValue;
        public bool RequireValue => _requireValue;
        [SerializeField]
        private bool _hasDefaultValue;
        public bool HasDefaultValue => _hasDefaultValue;
        [SerializeField]
        private string _defaultValue;
        public string DefaultValue => _defaultValue;
        [SerializeField]
        private ValueType _valueType = ValueType.None;

        public object GetValue(string valueAsString)
        {
            if (!_requireValue)
            {
                return null;
            }

            if (string.IsNullOrEmpty(valueAsString))
            {
                if (_hasDefaultValue)
                {
                    return ParseValue(_defaultValue);
                }

                Debug.LogError($"Value for effect '{Name}' is empty.");
                return null;
            }

            return ParseValue(valueAsString);
        }

        private object ParseValue(string valueAsString)
        {
            try
            {
                switch (_valueType)
                {
                    case ValueType.String:
                        return valueAsString;
                    case ValueType.Integer:
                        return int.Parse(valueAsString);
                    case ValueType.Float:
                        return float.Parse(valueAsString);
                    case ValueType.None:
                    default:
                        return null;
                }
            }
            catch (System.FormatException)
            {
                Debug.LogError($"Value '{valueAsString}' is not of type {_valueType}.");
                return null;
            }
        }

        public virtual void ApplyEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {

        }

        public virtual void UpdateEffect(TextPresenterEffectSpan textPresenterEffectSpan, TMP_Text textComponent, Vector3[] originalVertices)
        {

        }

        public virtual void RemoveEffect(TextPresenterEffectSpan textPresenterEffectSpan, AppearingTextScript appearingTextScript)
        {

        }

        public override string ToString()
        {
            return $"LinePresenterEffect: {Name}, MustBeClosed: {MustBeClosed}, " +
                   $"RequireValue: {RequireValue}, ValueType: {_valueType}, DefaultValue: {_defaultValue}";
        }
    }
}
