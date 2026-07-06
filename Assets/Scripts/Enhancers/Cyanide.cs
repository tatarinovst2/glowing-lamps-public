using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "GL/Enhancers/Cyanide")]
public class Cyanide : Enhancer
{
    public override void OnActivate()
    {
        PlayerScript.Instance.Die();
    }
}
