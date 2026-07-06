namespace Kit.Saving
{
    public interface IPreSaveable
    {
        public void Save();

        public void Load();

        public void NoLoad()
        {
            
        }
    }
}
