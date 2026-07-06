namespace Kit.Controls
{
    public enum BindInputType
    {
        Down,
        Up
    }

    [System.Serializable]
    public class BindInput
    {
        private BindInputType _bindInputType;
        public BindInputType BindInputType => _bindInputType;

        private float _timeSince;
        public float TimeSince => _timeSince;

        public void AddDeltaTime(float deltaTime)
        {
            _timeSince += deltaTime;
        }

        public BindInput(BindInputType bindInputType)
        {
            _bindInputType = bindInputType;
        }
    }
}