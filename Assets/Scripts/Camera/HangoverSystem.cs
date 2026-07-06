using Kit.Items;
using Kit.Messages;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class HangoverSystem : MonoBehaviour
{
    [SerializeField]
    private PostProcessProfile _postProcessProfile;
    private ColorGrading _colorGrading;
    
    [SerializeField]
    private float _hueChangeInterval = 1f;
    private float _hueChangeTimer;

    [SerializeField]
    private float _transitionDuration = 1f;
    private float _transitionTimer;

    private Color _currentColor;
    private Color _targetColor;
    private bool _isTransitioning = false;

    private ItemCell _gooCell;

    private void Start()
    {
        if (PlayerScript.Instance == null)
        {
            Debug.LogError("PlayerScript.Instance is null");
            return;
        }

        PlayerScript.Instance.OnPlayerDidRespawnEvent += OnPlayerDidRespawn;
        _gooCell = ItemSystem.Instance.ReturnItemCellWithName(ItemType.Goo);
        _gooCell.OnItemAddedEvent += OnGooAdded;

        _colorGrading = _postProcessProfile.GetSetting<ColorGrading>();

        if (_colorGrading != null)
        {
            _currentColor = _colorGrading.colorFilter.value;
            _targetColor = _currentColor;
        }
    }

    private void OnDestroy()
    {
        if (PlayerScript.Instance != null)
        {
            PlayerScript.Instance.OnPlayerDidRespawnEvent -= OnPlayerDidRespawn;
        }

        if (_gooCell != null)
        {
            _gooCell.OnItemAddedEvent -= OnGooAdded;
        }
    }

    private void OnGooAdded(ItemCell itemCell, int amount)
    {
        if (_gooCell.CurrentAmount > 0 && PostProcessingScript.Instance.TemporaryPostProcessProfile == _postProcessProfile)
        {
            PostProcessingScript.Instance.RemoveTemporaryPostProcessProfile(_postProcessProfile);
        }
    }

    private void OnPlayerDidRespawn()
    {
        if (ItemSystem.Instance.ReturnItemCellWithName(ItemType.Goo) is { } gooItemCell)
        {
            if (gooItemCell.CurrentAmount == 0)
            {
                PostProcessingScript.Instance.ApplyTemporaryPostProcessProfile(_postProcessProfile, 300f);
                Message ranOutOfGooMessage = MessageSystem.Instance.GetMessage("ran_out_of_goo");
                MessageSystem.Instance.ShowMessage(ranOutOfGooMessage, duration: 5f);
            }
        }
    }

    private void OnGooAdded(ItemCell itemCell)
    {
        if (itemCell.CurrentAmount > 0)
        {
            PostProcessingScript.Instance.RemoveTemporaryPostProcessProfile(_postProcessProfile);
        }
    }

    private void Update()
    {
        if (PostProcessingScript.Instance.TemporaryPostProcessProfile != _postProcessProfile)
        {
            return;
        }

        if (_colorGrading != null)
        {
            _hueChangeTimer -= Time.deltaTime;

            if (_hueChangeTimer <= 0f)
            {
                float hue = Random.Range(0f, 1f);
                _targetColor = Color.HSVToRGB(hue, 0.2f, 1f);

                _isTransitioning = true;
                _transitionTimer = 0f;

                _hueChangeTimer = _hueChangeInterval;
            }

            if (_isTransitioning)
            {
                _transitionTimer += Time.deltaTime;
                float t = Mathf.Clamp01(_transitionTimer / _transitionDuration);

                _currentColor = Color.Lerp(_currentColor, _targetColor, t);
                _colorGrading.colorFilter.value = _currentColor;

                if (t >= 1f)
                {
                    _isTransitioning = false;
                }
            }
        }
    }
}
