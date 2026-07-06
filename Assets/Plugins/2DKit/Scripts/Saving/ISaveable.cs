namespace Kit.Saving
{
    public interface ISaveable
    {
        public void Save();

        public void Load();

        public void NoLoad()
        {
            
        }
    }
}
