using UnityEngine;

public class CompassArrowParentScript : MonoBehaviour
{
    private static CompassArrowParentScript _instance;
    public static CompassArrowParentScript Instance => _instance;

    private void Awake()
    {
        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
