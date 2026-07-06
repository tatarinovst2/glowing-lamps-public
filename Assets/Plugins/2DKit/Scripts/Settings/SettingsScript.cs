using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Kit.Saving;
using UnityEngine.Events;

namespace Kit.Settings
{
	[DefaultExecutionOrder(-100)]
	public class SettingsScript : MonoBehaviour
	{
		private static SettingsScript _instance;
		public static SettingsScript Instance => _instance;

		[SerializeField]
		private List<ScriptableObject> _settingObjects;

		private readonly List<ISetting> _settings = new();
		public List<ISetting> Settings => _settings;

		private CustomPrefs _settingsCustomPrefs;
		public CustomPrefs SettingsCustomPrefs => _settingsCustomPrefs;

		public delegate void OnSettingsApplied();
		public static event OnSettingsApplied OnSettingsAppliedEvent;

        private void Awake()
        {
			_instance = this;
			_settingsCustomPrefs = new CustomPrefs("/Kit/Settings.txt");

			foreach (ScriptableObject settingObject in _settingObjects)
			{
				if (settingObject == null)
				{
					Debug.LogError("One of the setting objects is null");
					continue;
				}

				if (settingObject is not ISetting)
				{
					Debug.LogError("Setting " + settingObject.name + " does not implement ISetting");
					continue;
				}

				_settings.Add((ISetting)settingObject);
			}
		}

        private void Start()
        {
	        foreach (ISetting setting in _settings)
	        {
		        setting.LoadValue();
	        }
	        
	        ApplySettings();
        }

        public ISetting SettingWithName(string settingName)
        {
			foreach (ISetting setting in _settings)
			{
				if (settingName == setting.Name)
				{
					return setting;
				}
			}

			Debug.LogError("No setting with name: " + settingName);
			return null;
        }

        public ChoosableSetting ChoosableSettingWithName(string settingName)
        {
	        ISetting setting = SettingWithName(settingName);
	        
	        if (setting is not ChoosableSetting choosableSetting)
	        {
		        Debug.LogError("Setting " + settingName + " is not ChoosableSetting");
		        return null;
	        }
	        
	        return choosableSetting;
        }
        
        public BindSetting BindSettingWithName(string settingName)
		{
	        ISetting setting = SettingWithName(settingName);
	        
	        if (setting is not BindSetting bindSetting)
	        {
		        Debug.LogError("Setting " + settingName + " is not BindSetting");
		        return null;
	        }
	        
	        return bindSetting;
		}

        public SlidableSetting SlidableSettingWithName(string settingName)
        {
	        ISetting setting = SettingWithName(settingName);
	        
	        if (setting is not SlidableSetting slidableSetting)
	        {
		        Debug.LogError("Setting " + settingName + " is not SlidableSetting");
		        return null;
	        }
	        
	        return slidableSetting;
        }

        public void ApplySettings()
        {
	        foreach (ISetting setting in _settings)
	        {
		        setting.Apply();
	        }

	        OnSettingsAppliedEvent?.Invoke();
        }

		public void FlushSettings()
        {
			_settingsCustomPrefs.Flush();
        }

		public void ResetAndFlush()
		{
			foreach (ISetting setting in _settings)
			{
				setting.ResetValue();
				FlushSettings();
			}
		}
	}
}

