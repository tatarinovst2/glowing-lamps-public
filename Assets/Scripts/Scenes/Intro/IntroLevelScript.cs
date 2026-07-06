using System.Collections;
using System.Collections.Generic;
using Kit.Camera;
using Kit.Effects;
using Kit.Lines;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroLevelScript : LevelAreaScript
{
    [SerializeField]
    private TVScript _tvScript;
    [SerializeField]
    private ChatterboxScript _extraChatterboxScript;

    private List<LineSet> _tvLineSets;

    protected override void Start()
    {
        base.Start();

        StartCoroutine(LevelStartCoroutine());

        PlayerScript.Instance.SetFrozenState(FrozenState.Cutscene);
        PlayerScript.Instance.gameObject.SetActive(false);
    }

    private IEnumerator LevelStartCoroutine()
    {
        _tvLineSets = _tvScript.LineSets;
        _tvScript.SetLineSets(new());

        yield return new WaitForSeconds(5f);

        _tvScript.SetLineSets(_tvLineSets);
    }

    private IEnumerator MoveToExtraChatterboxCoroutine()
    {
        yield return new WaitForSeconds(1f);

        _extraChatterboxScript.gameObject.SetActive(true);
    }

    private IEnumerator LevelEndCoroutine()
    {
        yield return new WaitForSeconds(2f);

        EffectsScript.Instance.BlackScreenTransition.Play();

        SceneManager.LoadScene("Scenes/Demo/Apartment/Demo Apartment");
    }

    public override void LinesWrapperHasEnded(LinesWrapper linesWrapper, TalkingScript talkingScript)
    {
        if (linesWrapper.LastLineName() == "intro_jj_1")
        {
            _tvScript.gameObject.SetActive(false);
            StartCoroutine(MoveToExtraChatterboxCoroutine());
        }
        else if (linesWrapper.LastLineName() == "intro_extra_2")
        {
            StartCoroutine(LevelEndCoroutine());
        }
    }

    private void Update()
    {
        CameraScript.Main.Camera.orthographicSize *= 1 - (Time.deltaTime * 0.01f);
    }
}
