using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Kit.Settings;

namespace Kit.Localization
{
    [Serializable]
    public class TextData
    {
        [SerializeField]
        private LocalizedText[] _localizedTexts = Array.Empty<LocalizedText>();
        public LocalizedText[] LocalizedTexts => _localizedTexts;

        [SerializeField]
        private string _alternativeText;

        public LocalizedText DefaultLocalizedText => Array.Find(_localizedTexts, x => x.Language.LanguageCode == "ENG");

        public string StringForCurrentLanguage()
        {
            ChoosableSetting languageChoosableSetting = SettingsScript.Instance.ChoosableSettingWithName("Language");

            if (languageChoosableSetting == null)
            {
                Debug.LogError("Language setting is not found");
                return "";
            }

            return StringFor(languageChoosableSetting.CurrentValue);
        }

        public string StringFor(string languageCode)
        {
            if (_localizedTexts is null || _localizedTexts.Length == 0)
            {
                return _alternativeText;
            }
            
            foreach (LocalizedText localizedText in _localizedTexts)
            {
                if (localizedText.Language.LanguageCode == languageCode)
                {
                    return localizedText.Text;
                }
            }
            
            if (DefaultLocalizedText != null)
            {
                Debug.LogWarning($"Language with code {languageCode} is not found. Default language will be used.");
                return DefaultLocalizedText.Text;
            }
            
            Debug.LogError($"Language with code {languageCode} is not found! And default language is not set!");
            return "";
        }

        public TextData()
        {

        }

        public TextData(string alternativeText)
        {
            _alternativeText = alternativeText;
        }

        public TextData(LocalizedText[] localizedTexts, string alternativeText="")
        {
            _localizedTexts = localizedTexts;
            _alternativeText = alternativeText;
        }

        public TextData(TextData[] textDatas, string separator = " ")
        {
            if (textDatas.Length == 0)
            {
                return;
            }

            int length = textDatas[0].LocalizedTexts.Length;

            foreach (TextData textData in textDatas)
            {
                if (textData.LocalizedTexts.Length != length)
                {
                    StringBuilder stringBuilder = new StringBuilder();

                    stringBuilder.Append("TextDatas have different length of localized texts! Can't merge them. ");
                    stringBuilder.Append("Lengths: ");

                    foreach (TextData data in textDatas)
                    {
                        stringBuilder.Append(data.LocalizedTexts.Length);
                        stringBuilder.Append(" ");
                    }

                    stringBuilder.Append("TextDatas: ");
                    foreach (TextData data in textDatas)
                    {
                        stringBuilder.Append(data);
                        stringBuilder.Append(" ");
                    }

                    Debug.LogError(stringBuilder.ToString());
                    return;
                }
            }

            List<LocalizedText> localizedTexts = new List<LocalizedText>();
            List<Kit.Localization.Language> languageCodes = new List<Language>();

            // Determine the language codes

            foreach (TextData textData in textDatas)
            {
                foreach (LocalizedText localizedText in textData.LocalizedTexts)
                {
                    if (!languageCodes.Contains(localizedText.Language))
                    {
                        languageCodes.Add(localizedText.Language);
                    }
                }
            }

            // Merge the localized texts

            foreach (Kit.Localization.Language languageCode in languageCodes)
            {
                string mergedText = "";

                foreach (TextData textData in textDatas)
                {
                    LocalizedText localizedText = Array.Find(textData.LocalizedTexts, x => x.Language.LanguageCode == languageCode.LanguageCode);

                    if (localizedText != null)
                    {
                        mergedText += localizedText.Text + separator;
                    }
                }

                localizedTexts.Add(new LocalizedText(languageCode, mergedText));
            }

            _localizedTexts = localizedTexts.ToArray();
        }

        public List<string> ReturnLanguageCodes()
        {
            List<string> languageCodes = new();

            foreach (LocalizedText localizedText in _localizedTexts)
            {
                languageCodes.Add(localizedText.Language.LanguageCode);
            }

            return languageCodes;
        }

        public bool IsTheSame(TextData textData)
        {
            if (textData.LocalizedTexts.Length != _localizedTexts.Length)
            {
                return false;
            }
            
            for (int i = 0; i < _localizedTexts.Length; i++)
            {
                if (textData.LocalizedTexts[i].Language is null != _localizedTexts[i].Language is null)
                {
                    return false;
                }
                
                if (textData.LocalizedTexts[i].Language != null && _localizedTexts[i].Language != null)
                {
                    if (textData.LocalizedTexts[i].Language.LanguageCode != _localizedTexts[i].Language.LanguageCode)
                    {
                        return false;
                    }
                }
                
                if (textData.LocalizedTexts[i].Text != _localizedTexts[i].Text)
                {
                    return false;
                }
            }
            
            if (textData._alternativeText != _alternativeText)
            {
                return false;
            }

            return true;
        }

        public int PagesCountFor()
        {
            ChoosableSetting languageChoosableSetting = SettingsScript.Instance.ChoosableSettingWithName("Language");

            if (languageChoosableSetting == null)
            {
                Debug.LogError("Language setting is not found");
                return 1;
            }

            return PagesCountFor(languageChoosableSetting.CurrentValue);
        }

        public int PagesCountFor(string languageCode)
        {
            string languageString = StringFor(languageCode);

            string[] stringSeparators = new string[] { "<page>" };

            string[] pages = languageString.Split(stringSeparators, System.StringSplitOptions.None);

            return pages.Length;
        }

        public TextData ExtractPageForCurrentLanguage(int pageNumber)
        {
            string languageString = StringForCurrentLanguage();

            string[] stringSeparators = new string[] { "<page>" };

            string[] pages = languageString.Split(stringSeparators, System.StringSplitOptions.None);

            if (pageNumber < pages.Length)
            {
                return new TextData(pages[pageNumber]);
            }
                
            return new TextData("");
        }

        public TextData FormatEnd(TextData textData, string delimiter = " ")
        {
            List<LocalizedText> formattedTexts = new List<LocalizedText>();
            
            foreach (LocalizedText localizedText in _localizedTexts)
            {
                LocalizedText localizedTextToAdd = Array.Find(textData.LocalizedTexts, x => x.Language.LanguageCode == localizedText.Language.LanguageCode);

                if (localizedTextToAdd != null)
                {
                    formattedTexts.Add(new LocalizedText(localizedText.Language, localizedText.Text.Trim() + delimiter + localizedTextToAdd.Text.Trim()));
                }
                else
                {
                    formattedTexts.Add(localizedText);
                }
            }

            return new TextData(formattedTexts.ToArray(), _alternativeText);
        }

        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("TextData: ");

            foreach (LocalizedText localizedText in _localizedTexts)
            {
                stringBuilder.Append(localizedText);
                stringBuilder.Append(" ");
            }

            stringBuilder.Append("Alternative text: ");
            stringBuilder.Append(_alternativeText);

            return stringBuilder.ToString();
        }

        // public TextData ExtractPage(int pageNumber) // TODO: Do I need this?
        // {
        //     List<string> languageCodes = new List<string>();
        //     List<string> stringPages = new List<string>();
        //
        //     foreach (string languageCode in ReturnLanguageCodes())
        //     {
        //         string languageString = StringFor(languageCode);
        //
        //         string[] stringSeparators = new string[] { "<page>" };
        //
        //         string[] pages = languageString.Split(stringSeparators, System.StringSplitOptions.None);
        //
        //         if (pageNumber < pages.Length)
        //         {
        //             return new TextData(pages[pageNumber]);
        //         }
        //         else
        //         {
        //             stringPages.Add("");
        //         }
        //     }
        // }
    }
}