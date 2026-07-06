public interface IDamageable
{
    public float Health { get; }
    public void GetHit(float damage, HumanoidScript attackerScript, bool lethal = false);
}
