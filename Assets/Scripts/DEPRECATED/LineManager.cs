using System;
using System.Collections.Generic;
using UnityEngine;
using Kit.Localization;
using Random = UnityEngine.Random;
using Kit.Lines;
using Kit.Dialogue;
using Kit.UI;

public enum LinesMode
{
    NoAudio,
    WithAudio
}

// DEPRICATED
public class LineManager : MonoBehaviour
{
    public static LineManager _instance;
    public static LineManager Instance => _instance;

    [Header("Links")]
    [SerializeField]
    private LinesMode _linesMode = LinesMode.NoAudio;
    public GameObject soundPrefab;

    [Header("Debug")]
    private float _timeSinceLastEnemyLineExecution;

    //WITH AUDIO
    [System.NonSerialized]
    public List<Line> allLines = new List<Line>();
    [System.NonSerialized]
    public List<GameObject> soundObjects = new List<GameObject>();

    private void Awake()
    {
        _instance = this;
    }
    
    private void OnDestroy()
    {
        _instance = null;
    }

    private void Update()
    {
        _timeSinceLastEnemyLineExecution += Time.deltaTime;

        if (_linesMode == LinesMode.WithAudio)
        {
            //UpdateAllLinesDuration();
            //UpdateSubtitles();
            //UpdateSoundObjects();
        }
    }

    private float _randomLineTimeExecutionMultiplier = 0.8f;

    private void GenerateRandomLineTimeExecutionMultiplier()
    {
        _randomLineTimeExecutionMultiplier = Random.Range(0.5f, 1f);
    }

    private void TryActivateLine(List<Line> lines, Colors colors, BotScript botScript)
    {
        if (lines.Count == 0)
        {
            Debug.LogError("Lines count is 0");
            return;
        }

        if (UsefulFunctions.IsInCameraRange(botScript.gameObject, 6f, 4f))
        {
            int n = Random.Range(0, lines.Count);
            ReceiveLine(lines[n], botScript.DialogueableNpcScript, colors);
            GenerateRandomLineTimeExecutionMultiplier();
        }
    }

    public void ReceiveLine(Line line, TalkingScript talkingScript, Colors colors = Colors.Gray)
    {
        line.TalkingScript = talkingScript;

        if (talkingScript is PlayerDialogueableScript)
        {
            colors = Colors.Blue;
        }

        ReceiveLine(line, colors);
    }

    public void ReceiveLine(Line line, Colors colors)
    {
        MainScript.Instance.LineHasBeenReceived(line, line.TalkingScript);

        // if (_linesMode == LinesMode.WithAudio) // DEPRIACATED
        // {
        //     if (line.TalkingNpcScript.TalkableType == TalkableType.Player)
        //     {
        //         //ReceivePlayerLine(line);
        //     }
        //     else
        //     {
        //         //ReceiveEnemyLine(line);
        //     }
        //
        //     return;
        // }

        if (IsLineWithThisNameActive(line.LineName))
        {
            Debug.Log("small error - ReceiveLine() - trying to set a new line but this line is already active - can ignore");
            return;
        }

        _timeSinceLastEnemyLineExecution = 0f;

        // if (line.TalkingNpcScript.TalkableType == TalkableType.Bot)
        // {
        //     ((BotScript)line.TalkingNpcScript).timeSinceLastSpokeLine = 0f;
        // }

        PresentLine(line, line.TalkingScript, colors);
    }

    private void PresentLine(Line line, TalkingScript talkingScript, Colors colors)
    {
        GameObject linePresenter = UICanvasScript.CreateElement("UI/Presenters/Line Presenter");

        LinePresenterScript linePresenterScript = linePresenter.GetComponent<LinePresenterScript>();

        linePresenterScript.Configure(line, colors);
    }

    public bool IsLineWithThisNameActive(string lineName)
    {
        if (lineName == "")
        {
            return false;
        }

        for (int i = 0; i < LinePresenterScript.CurrentLinePresenterScripts.Count; i++)
        {
            LinePresenterScript linePresenterScript = LinePresenterScript.CurrentLinePresenterScripts[i];

            if (linePresenterScript.LineToShow.LineName == lineName)
            {
                return true;
            }
        }

        return false;
    }

    public bool IsLineWithThisHumanoidActive(TalkingScript talkingScript)
    {
        for (int i = 0; i < LinePresenterScript.CurrentLinePresenterScripts.Count; i++)
        {
            LinePresenterScript linePresenterScript = LinePresenterScript.CurrentLinePresenterScripts[i];

            if (linePresenterScript.TalkingScript == talkingScript)
            {
                return true;
            }
        }

        return false;
    }














    // ONLY WITHAUDIO
    /*
    Language CurrentAudioLanguage()
    {
        return Settings.Language.value;
    }

    AudioClip ErrorClip()
    {
        return Resources.Load<AudioClip>("ErrorAudio/ErrorClip");
    }

    void ReceiveEnemyLine(Line line)
    {
        if (!(CurrentLine() is null))
        {
            if ((line.lineName == CurrentLine().lineName) && (line.lineName != ""))
            {
                Debug.Log("small error - ReceiveEnemyLine() - trying to set a new line but this line is already active - can ignore");
                return;
            }
        }

        if (line.duration == 0f)
        {
            line.WithAudioAutoSetDurationForLanguage(CurrentAudioLanguage());
        }

        BreakLinePresenter(line.humanoidScript);

        Line actionLine = line;

        string resultString = actionLine.textData.StringForCurrentLanguage();
        subtitlesText.text = resultString;
        shouldClearSubtitles = false;
        allLines.Add(actionLine);
        timeSinceLastEnemyLineExecution = 0f;

        if (line.humanoidScript.humanoidType == TalkableType.Bot)
        {
            ((BotScript)line.humanoidScript).timeSinceLastSpokeLine = 0f;
        }

        CreateSoundObject(line.AudioClipForLanguage(CurrentAudioLanguage()), line.humanoidScript);
    }

    void ReceivePlayerLine(Line line)
    {
        if (line.duration == 0f)
        {
            line.WithAudioAutoSetDurationForLanguage(CurrentAudioLanguage());
        }

        string resultString = line.textData.StringForCurrentLanguage();

        Line actionLine = line;
        actionLine.humanoidScript = PlayerScript.Instance;
        allLines.Add(actionLine);

        subtitlesText.text = resultString;
        shouldClearSubtitles = false;
        CreateSoundObject(line.AudioClipForLanguage(CurrentAudioLanguage()), PlayerScript.Instance);
    }

    void CreateSoundObject(AudioClip audioClip, HumanoidScript humanoidScript)
    {
        AudioClip resultClip = audioClip;

        if (audioClip == null)
        {
            resultClip = ErrorClip();
        }

        GameObject soundObject = Instantiate(soundPrefab) as GameObject;
        soundObject.transform.position = humanoidScript.Position();
        soundObject.GetComponent<SoundScript>().soundType = SoundType.Line;
        soundObject.GetComponent<SoundScript>().audioClip = resultClip;
        soundObject.GetComponent<SoundScript>().humanoidScript = humanoidScript;
        soundObject.GetComponent<SoundScript>().timeLeftToPlay = resultClip.length;
        soundObject.transform.parent = humanoidScript.gameObject.transform;

        soundObjects.Add(soundObject);
    }

    void CreateSoundObject(AudioClip audioClip, Vector2 position)
    {
        AudioClip resultClip = audioClip;

        if (audioClip == null)
        {
            resultClip = ErrorClip();
        }

        GameObject soundObject = Instantiate(soundPrefab) as GameObject;
        soundObject.transform.position = position;
        soundObject.GetComponent<SoundScript>().soundType = SoundType.Sound;
        soundObject.GetComponent<SoundScript>().audioClip = resultClip;
        soundObject.GetComponent<SoundScript>().timeLeftToPlay = resultClip.length;

        soundObjects.Add(soundObject);
    }

    void UpdateAllLinesDuration()
    {
        bool shouldUpdateAllLinesList = false;

        for (int i = 0; i < allLines.Count; i++)
        {
            Line actionLine = allLines[i];

            actionLine.duration -= Time.deltaTime;

            if (actionLine.duration <= 0f)
            {
                shouldUpdateAllLinesList = true;
            }
        }

        if (shouldUpdateAllLinesList == true)
        {
            UpdateAllLinesList();
        }
    }

    void UpdateAllLinesList()
    {
        List<Line> newList = new List<Line>();

        for (int i = 0; i < allLines.Count; i++)
        {
            if (allLines[i].duration > 0f)
            {
                newList.Add(allLines[i]);
            }
            else
            {
                timeSinceLastEnemyLineExecution = 0f;
            }
        }

        allLines = newList;
    }

    bool shouldClearSubtitles = true;

    void UpdateSubtitles()
    {
        if (shouldClearSubtitles == true)
        {
            ClearSubtitle();
            shouldClearSubtitles = false; Debug.Log("CLEAR - A");
        }
        else if (CurrentLine() is null)
        {
            shouldClearSubtitles = true; Debug.Log("CLEAR - B");
        }
        else
        {
            string resultString = CurrentLine().textData.StringForCurrentLanguage();
            subtitlesText.text = resultString; Debug.Log("SHOW");
        }

        if (subtitlesText.text == "")
        {
            subtitlesBackground.enabled = false;
            subtitlesBackground.gameObject.SetActive(false);
        }
        else
        {
            subtitlesBackground.enabled = true;
            subtitlesBackground.gameObject.SetActive(true);
        }
    }

    public Line CurrentLine()
    {
        if (allLines.Count == 0)
        {
            return null;
        }

        float minDistance = 1000f;
        Line nearestActionLine = null;

        for (int i = 0; i < allLines.Count; i++)
        {
            Line actionLine = allLines[i];

            float distance = Vector2.Distance(actionLine.humanoidScript.Position(), PlayerScript.Instance.Position());

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestActionLine = actionLine;
            }
        }

        return nearestActionLine;
    }

    public void ClearSubtitle()
    {
        subtitlesText.text = "";
    }

    public void BreakLinePresenter(HumanoidScript humanoidScript)
    {
        List<GameObject> newSoundObjects = new List<GameObject>();

        for (int i = 0; i < soundObjects.Count; i++)
        {
            if (soundObjects[i].GetComponent<SoundScript>().humanoidScript.generatedHumanoidTag == humanoidScript.generatedHumanoidTag)
            {
                soundObjects[i].GetComponent<SoundScript>().audioSource.Stop();
                Destroy(soundObjects[i]);
            }
            else
            {
                newSoundObjects.Add(soundObjects[i]);
            }
        }

        soundObjects = newSoundObjects;

        List<Line> newActionLines = new List<Line>();

        for (int i = 0; i < allLines.Count; i++)
        {
            if (allLines[i].humanoidScript.generatedHumanoidTag != humanoidScript.generatedHumanoidTag)
            {
                newActionLines.Add(allLines[i]);
            }
        }

        allLines = newActionLines;
    }

    //SoundIcons

    void UpdateSoundObjects()
    {
        List<GameObject> newSoundObjects = new List<GameObject>();

        for (int i = 0; i < soundObjects.Count; i++)
        {
            //Duration

            SoundScript soundScript = soundObjects[i].GetComponent<SoundScript>();

            if (soundScript.isDestroyed == true)
            {
                soundScript.audioSource.Stop();
                soundScript.SelfDestroy();
            }
            else
            {
                newSoundObjects.Add(soundObjects[i]);
            }

            //SoundIcon

            if (soundScript.humanoidScript)
            {
                if ((soundScript.soundType == SoundType.Line) && (soundScript.humanoidScript.humanoidType == TalkableType.Bot))
                {
                    soundScript.UpdateSoundIcon(soundScript.humanoidScript.Position(), CameraScript.Main.camera.transform.position, CameraScript.Main.camera);
                }
            }

            //Volume

            soundScript.audioSource.volume = 1f;

            //Pause if game is paused

            if (Time.timeScale == 0f)
            {
                soundScript.Pause();
            }
            else
            {
                soundScript.UnPause();
            }
        }

        soundObjects = newSoundObjects;
    }
    */
}
