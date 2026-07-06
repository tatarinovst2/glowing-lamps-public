public interface IBlockableBySafe
{
    public bool IsBlockedBySafe { get; }
    public void SetBlockedBySafe(bool isBlockedBySafe);
}
