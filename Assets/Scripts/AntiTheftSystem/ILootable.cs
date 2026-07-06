public interface ILootable
{
    public delegate void OnLootableTaken(ILootable lootable);

    public BotScript OwnerBotScript { get; }
    public void ReverseBeingTaken();
}
