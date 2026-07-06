namespace Kit.Configuration
{
    public interface IConfigurable
    {
        public void Configure(); // Always called, even if object is inactive, unlike Awake
    }
}
