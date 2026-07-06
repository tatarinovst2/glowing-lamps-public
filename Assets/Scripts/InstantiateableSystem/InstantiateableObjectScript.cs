using System;
using Kit.Saving;
using UnityEngine;

public class InstantiateableObjectScript : MonoBehaviour
{
    private int _instantiateableTag;
    public int InstantiateableTag => _instantiateableTag;

    [SerializeField]
    private string _instantiateableName;
    public string InstantiateableName => _instantiateableName;
    [SerializeField]
    private GameObject[] _tagConfigureableObjects;

    private bool _isConfigured;

    public void Configure(int instantiateableTag)
    {
        _instantiateableTag = instantiateableTag;

        InstantiateableSystem.Instance.InstantiateableObjectScripts.Add(this);
        _isConfigured = true;

        foreach (var tagConfigureableObject in _tagConfigureableObjects)
        {
            if (tagConfigureableObject.TryGetComponent(out ITagConfigureable tagConfigureable))
            {
                tagConfigureable.Configure(_instantiateableTag);
            }
        }
    }

    private void OnDestroy()
    {
        if (_isConfigured && InstantiateableSystem.Instance != null)
        {
            InstantiateableSystem.Instance.InstantiateableObjectScripts.Remove(this);
        }
    }
}
