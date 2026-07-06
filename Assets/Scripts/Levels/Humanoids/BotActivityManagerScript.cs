using System;
using System.Collections.Generic;
using Kit.Camera;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Kit.Utility;

[DefaultExecutionOrder(-150)]
public class BotActivityManagerScript : MonoBehaviour
{
    private static BotActivityManagerScript _instance;
    public static BotActivityManagerScript Instance => _instance;
    [SerializeField]
    private float _activityXZone = 30f;

    private int _updatesSinceStart = 0;
    public int UpdatesSinceStart => _updatesSinceStart;

    private int _fixedUpdatesSinceStart = 0;
    public int FixedUpdatesSinceStart => _fixedUpdatesSinceStart;

    // Initialize the circular buffers with a capacity of 100
    private CircularBuffer<float> _deltaTimes = new(100);
    private CircularBuffer<float> _fixedDeltaTimes = new(100);

    private void Awake()
    {
        if (_instance is null)
        {
            _instance = this;
        }
        else
        {
            Debug.LogWarning("BotActivityManagerScript: Multiple instances detected!");
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public float GetUnbiasedDeltaTimeFor(int framesSinceLastUpdate)
    {
        if (framesSinceLastUpdate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(framesSinceLastUpdate), "Frame count cannot be negative.");
        }

        float deltaTime = 0f;
        int count = Math.Min(framesSinceLastUpdate, _deltaTimes.Count);

        if (count == 0)
        {
            return deltaTime;
        }

        // Retrieve a contiguous span of the latest delta times
        _deltaTimes.SampleFront(count, out Span<float> first, out Span<float> second);

        // Sum the delta times efficiently using a for loop
        for (int i = 0; i < first.Length; i++)
        {
            deltaTime += first[i];
        }

        for (int i = 0; i < second.Length; i++)
        {
            deltaTime += second[i];
        }

        return deltaTime;
    }

    public float GetUnbiasedFixedDeltaTimeFor(int framesSinceLastUpdate)
    {
        if (framesSinceLastUpdate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(framesSinceLastUpdate), "Frame count cannot be negative.");
        }

        float fixedDeltaTime = 0f;
        int count = Math.Min(framesSinceLastUpdate, _fixedDeltaTimes.Count);

        if (count == 0)
        {
            return fixedDeltaTime;
        }

        // Retrieve a contiguous span of the latest fixed delta times
        _fixedDeltaTimes.SampleFront(count, out Span<float> first, out Span<float> second);

        // Sum the fixed delta times efficiently using a for loop
        for (int i = 0; i < first.Length; i++)
        {
            fixedDeltaTime += first[i];
        }

        for (int i = 0; i < second.Length; i++)
        {
            fixedDeltaTime += second[i];
        }

        return fixedDeltaTime;
    }

    private void Update()
    {
        Vector2 cameraPosition = CameraScript.Main.transform.position;
        _updatesSinceStart += 1;

        // Push the latest deltaTime to the front of the buffer
        _deltaTimes.PushFront(Time.deltaTime);

        // Iterate through all bot scripts and adjust their activity based on distance
        foreach (BotScript botScript in MainScript.Instance.BotScripts)
        {
            Vector2 botPosition = botScript.transform.position;

            // Calculate distances between the bot and the player
            float yDistance = Mathf.Abs(botPosition.y - cameraPosition.y);
            float xDistance = Mathf.Abs(botPosition.x - cameraPosition.x);

            // If the bot is visible in some window connection, adjust the distances
            foreach (var windowConnectionScript in botScript.WindowConnectionScripts)
            {
                if (windowConnectionScript == null)
                {
                    Debug.LogError("WindowConnectionScript is null.");
                    continue;
                }

                Vector2 windowPosition = windowConnectionScript.transform.position;

                // Calculate distances between the bot and the window connection, and replace if closer
                yDistance = Mathf.Min(yDistance, Mathf.Abs(botPosition.y - windowPosition.y));
                xDistance = Mathf.Min(xDistance, Mathf.Abs(botPosition.x - windowPosition.x));
            }

            // Default update rates and states
            int updateRate1 = 16;
            int updateRate2 = 4;
            bool isSoundDisabled = true;
            bool isFrozen = true;

            // Adjust update rates and states based on proximity to the player
            if (yDistance < 6f && xDistance < 15f)
            {
                updateRate1 = 1;
                updateRate2 = 1;
                isSoundDisabled = false;
                isFrozen = false;
            }
            else if (xDistance < 20f)
            {
                updateRate1 = 4;
                updateRate2 = 2;
            }
            else if (xDistance < 30f)
            {
                updateRate1 = 8;
                updateRate2 = 2;
            }

            // Apply the calculated update rates and states to the bot
            botScript.SetUpdateRate(updateRate1, updateRate2);
            botScript.SetActivityFrozen(isFrozen);
            botScript.SetSoundDisabled(isSoundDisabled);
        }
    }

    private void FixedUpdate()
    {
        _fixedUpdatesSinceStart += 1;

        // Push the latest fixedDeltaTime to the front of the buffer
        _fixedDeltaTimes.PushFront(Time.fixedDeltaTime);
    }
}
