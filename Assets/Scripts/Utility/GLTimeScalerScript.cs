using Kit.Utility;

public class GLTimeScalerScript : TimeScalerScript
{
    public override float GetGameTimeScale()
    {
        if (EnhancerSystem.Instance != null)
        {
            if (EnhancerSystem.Instance.ActiveEnhancer != null && EnhancerSystem.Instance.ActiveEnhancer is Krickers)
            {
                return ((Krickers)EnhancerSystem.Instance.ActiveEnhancer).GameTimeScale;
            }
        }

        return base.GetGameTimeScale();
    }
}
