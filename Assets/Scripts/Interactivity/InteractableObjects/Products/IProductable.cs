public interface IProductable
{
    public int Price { get; }
    public void Configure(StoreScript storeScript);
    public void TryTake();
    public bool TryReturn();
    public bool IsLegal { get; }
}
