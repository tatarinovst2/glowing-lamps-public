using System;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Kit.IO;
using UnityEditor;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using Object = UnityEngine.Object;
using Kit.Lines;

namespace Kit.Dialogue
{
    public class ConversationGenerator : BaseGenerator
    {
        [MenuItem("Window/ConversationGenerator")]
        private static void ShowWindow()
        {
            var window = GetWindow<ConversationGenerator>();
            window.minSize = new Vector2(200, 150);
        }

        private string _rawLinesLocalizationPath;

        [SerializeField] private ConversationYamlData _conversationYamlData;

        [SerializeField] private ConversationStarter _generatedConversationStarter;
        [SerializeField] private List<NpcResponse> _generatedNpcResponses;
        [SerializeField] private List<Line> _generatedLines;

        private NpcResponse GetNpcResponseWithName(string npcResponseName)
        {
            return _generatedNpcResponses.Find(npcResponse => npcResponse.NpcResponseName == npcResponseName);
        }

        private Line GetLineWithName(string lineName)
        {
            return _generatedLines.Find(line => line.LineName == lineName);
        }

        private ScriptableObject GetAssetWithName(string assetName)
        {
            string assetStarterPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath),
                Pathk.AddExtension(assetName, ".asset"));

            if (assetName == _conversationYamlData.ConversationStarter.ConversationStarterName)
            {
                return AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetStarterPath);
            }

            string assetObjectsPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath), "Objects",
                Pathk.AddExtension(assetName, ".asset"));

            if (!File.Exists(Pathk.CreatePath(RawFolderPath,
                    "Objects", Pathk.AddExtension(assetName, ".asset"))))
            {
                Debug.LogError($"File {assetName} does not exist at " +
                               $"{assetObjectsPath}");
                return null;
            }

            ScriptableObject scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetObjectsPath);

            if (scriptableObject is null)
            {
                Debug.LogError($"Could not load asset {assetName} at " +
                               $"{assetObjectsPath}");
            }

            return scriptableObject;
        }

        private List<Line> GetLinesWithNames(List<string> lineNames)
        {
            List<Line> lines = new List<Line>();

            foreach (string lineName in lineNames)
            {
                lines.Add(GetLineWithName(lineName));
            }

            return lines;
        }

        // Creation of assets

        protected override void CreateAssets()
        {
            LoadConversationYamlData();

            ValidateNames(throwException: true);

            ValidateDirectoryPath();
            CreateConversationStarter();
            CreateObjects();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Assets created!");
        }

        protected override void InitializeAssets()
        {
            LoadConversationYamlData();

            ValidateNames(throwException: true);

            InitializeBase();
            LoadGeneratedAssets();
            InitializeConnections();

            Debug.Log("Assets initialized!");
        }

        private void LoadConversationYamlData()
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();

            _conversationYamlData = deserializer.Deserialize<ConversationYamlData>(YamlFile.ToString());

            LoadPaths();

            if (DoFormatNames)
            {
                FormatNames();
            }
        }

        private void LoadPaths()
        {
            RawFolderPath = System.IO.Path.Combine(Application.dataPath, _conversationYamlData.Path);

            _rawLinesLocalizationPath =
                System.IO.Path.Combine(Application.dataPath, _conversationYamlData.LinesLocalizationPath);
        }

        private void FormatNames()
        {
            // NpcResponses
            foreach (var npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                // NpcResponseName
                npcResponseYamlData.NpcResponseName = FormatName(npcResponseYamlData.NpcResponseName, "response");

                // LineNames
                List<string> formattedLineNames = new List<string>();

                for (int i = 0; i < npcResponseYamlData.LineNames.Count; i++)
                {
                    string lineName = npcResponseYamlData.LineNames[i];

                    if (Regex.IsMatch(lineName, @"_[0-9]+$"))
                    {
                        formattedLineNames.Add(lineName);
                        continue;
                    }

                    formattedLineNames.Add(FormatName(lineName, i.ToString()));
                }

                npcResponseYamlData.LineNames = formattedLineNames;

                // Nexts
                if (npcResponseYamlData.NextPlayerResponseName != "")
                {
                    npcResponseYamlData.NextPlayerResponseName = FormatName(
                        npcResponseYamlData.NextPlayerResponseName, "response");
                }

                if (npcResponseYamlData.NextChooserName != "")
                {
                    npcResponseYamlData.NextChooserName = FormatName(
                        npcResponseYamlData.NextChooserName, "chooser");
                }

                if (npcResponseYamlData.NextNpcResponseName != "")
                {
                    npcResponseYamlData.NextNpcResponseName = FormatName(
                        npcResponseYamlData.NextNpcResponseName, "response");
                }
            }

            // ConversationStarter
            _conversationYamlData.ConversationStarter.ConversationStarterName = FormatName(
                _conversationYamlData.ConversationStarter.ConversationStarterName, "starter");

            if (_conversationYamlData.ConversationStarter.NpcResponseName != "")
            {
                _conversationYamlData.ConversationStarter.NpcResponseName = FormatName(
                    _conversationYamlData.ConversationStarter.NpcResponseName, "response");
            }
        }

        private void CreateConversationStarter()
        {
            ConversationStarterYamlData conversationStarterYamlData = _conversationYamlData.ConversationStarter;

            string conversationStarterPath = Pathk.CreatePath(RawFolderPath,
                Pathk.AddExtension(conversationStarterYamlData.ConversationStarterName, ".asset"));

            ConversationStarter conversationStarter = ScriptableObject.CreateInstance<ConversationStarter>();
            AssetDatabase.CreateAsset(conversationStarter, Pathk.ConvertPathToAssetPath(conversationStarterPath));
        }

        private void CreateObjects()
        {
            CreateObjectsDirectory();
            CreateNpcResponses();
            CreateLines();
        }

        private void LoadGeneratedAssets()
        {
            _generatedLines = new List<Line>();
            _generatedNpcResponses = new List<NpcResponse>();
            _generatedConversationStarter = null;

            string dialogueStarterAssetPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath),
                Pathk.AddExtension(_conversationYamlData.ConversationStarter.ConversationStarterName, ".asset"));

            _generatedConversationStarter =
                AssetDatabase.LoadAssetAtPath<ConversationStarter>(dialogueStarterAssetPath);

            string objectsDirectoryPath = Pathk.CreatePath(RawFolderPath, "Objects");

            foreach (string filePath in Directory.GetFiles(objectsDirectoryPath))
            {
                if (filePath.EndsWith(".asset") == false)
                {
                    continue;
                }

                string assetPath = Pathk.ConvertPathToAssetPath(filePath);

                Object asset = AssetDatabase.LoadAssetAtPath(assetPath, typeof(Object));

                switch (asset)
                {
                    case Line line:
                        _generatedLines.Add(line);
                        break;
                    case NpcResponse npcResponse:
                        _generatedNpcResponses.Add(npcResponse);
                        break;
                }
            }
        }

        private void CreateNpcResponses()
        {
            foreach (NpcResponseYamlData npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                string npcResponsePath = Pathk.CreatePath(RawFolderPath, "Objects",
                    Pathk.AddExtension(npcResponseYamlData.NpcResponseName, ".asset"));

                NpcResponse npcResponse = ScriptableObject.CreateInstance<NpcResponse>();
                AssetDatabase.CreateAsset(npcResponse, Pathk.ConvertPathToAssetPath(npcResponsePath));
            }
        }

        private void CreateLines()
        {
            foreach (string lineName in _conversationYamlData.GetLineNames())
            {
                string linePath = Pathk.CreatePath(RawFolderPath, "Objects", Pathk.AddExtension(lineName, ".asset"));

                Line line = ScriptableObject.CreateInstance<Line>();
                AssetDatabase.CreateAsset(line, Pathk.ConvertPathToAssetPath(linePath));
            }
        }

        private void InitializeBase()
        {
            // ConversationStarter conversationStarter = (ConversationStarter)GetAssetWithName(_conversationYamlData.ConversationStarter.ConversationStarterName);
            //
            // conversationStarter.InitializeBase(_conversationYamlData.ConversationStarter);
            // EditorUtility.SetDirty(conversationStarter);

            foreach (var npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                NpcResponse npcResponse = (NpcResponse)GetAssetWithName(npcResponseYamlData.NpcResponseName);

                npcResponse.InitializeBase(npcResponseYamlData);
                EditorUtility.SetDirty(npcResponse);
            }

            foreach (var lineYamlData in _conversationYamlData.GetLineNames())
            {
                Line line = (Line)GetAssetWithName(lineYamlData);

                line.InitializeBase(lineYamlData);
                EditorUtility.SetDirty(line);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private void InitializeConnections()
        {
            ConnectConversationStarter();
            ConnectNpcResponses();
            Flush();
        }

        private void ConnectConversationStarter()
        {
            NpcResponse npcResponse = GetNpcResponseWithName(_conversationYamlData.ConversationStarter.NpcResponseName);

            _generatedConversationStarter.InitializeMain(npcResponse);
        }

        private void ConnectNpcResponses()
        {
            foreach (NpcResponse npcResponse in _generatedNpcResponses)
            {
                NpcResponseYamlData npcResponseYamlData = _conversationYamlData.NpcResponses.Find(
                    x => x.NpcResponseName == npcResponse.NpcResponseName);

                NpcResponse nextNpcResponse = GetNpcResponseWithName(npcResponseYamlData.NextNpcResponseName);

                List<Line> lines = GetLinesWithNames(npcResponseYamlData.LineNames);

                npcResponse.InitializeMain(lines.ToArray(), nextNpcResponse, null, null);
            }
        }

        private void Flush()
        {
            foreach (var line in _generatedLines)
            {
                EditorUtility.SetDirty(line);
            }

            foreach (var npcResponse in _generatedNpcResponses)
            {
                EditorUtility.SetDirty(npcResponse);
            }

            EditorUtility.SetDirty(_generatedConversationStarter);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // Localization

        private readonly char _separator = ';';
        private readonly char _lineSeparator = '\n';

        private TextAsset _chooserResponsesLocalization;
        private TextAsset _linesLocalization;

        protected override void Localize()
        {
            LoadConversationYamlData();
            LoadGeneratedAssets();

            _linesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                Pathk.ConvertPathToAssetPath(_rawLinesLocalizationPath));

            Localize(DialogueLocalizationMode.Lines);

            Flush();

            Debug.Log("Localization done!");
        }

        private void MatchToLine(Localize localizedLine)
        {
            foreach (var line in _generatedLines)
            {
                if (line.LineName != localizedLine.LineName)
                {
                    continue;
                }

                line.Localize(localizedLine.TextData);
                return;
            }
        }

        private void Localize(DialogueLocalizationMode dialogueLocalizationMode)
        {
            List<List<string>> fileData = CsvReader.Read(
                dialogueLocalizationMode == DialogueLocalizationMode.Lines
                    ? _linesLocalization.text
                    : _chooserResponsesLocalization.text, columnSeparator: ';');

            List<string> headers = fileData[0];
            fileData.RemoveAt(0);

            foreach (List<string> lineData in fileData)
            {
                if (lineData[0] == "end")
                {
                    break;
                }

                for (int i = 0; i < lineData.Count; i++)
                {
                    lineData[i] = lineData[i].Replace("\r", "");
                    lineData[i] = lineData[i].Replace("\"\"", "\"");

                    lineData[i] = lineData[i].Replace("…", "...");

                    lineData[i] = lineData[i].Replace('“', '"');
                    lineData[i] = lineData[i].Replace('”', '"');
                    lineData[i] = lineData[i].Replace('«', '"');
                    lineData[i] = lineData[i].Replace('»', '"');
                }

                Localize localize = new Localize(lineData, headers, LanguagesConfig);

                MatchToLine(localize);
            }
        }

        protected override void ValidateLocalization(bool throwException = false)
        {
            bool errorsFound = false;

            LoadConversationYamlData();
            LoadGeneratedAssets();

            if (!File.Exists(Pathk.AddExtension(_rawLinesLocalizationPath, ".csv")))
            {
                Debug.LogError("Lines localization file not found: " + _rawLinesLocalizationPath);
                errorsFound = true;
            }

            _linesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                Pathk.ConvertPathToAssetPath(_rawLinesLocalizationPath));

            // Parse lines localization file

            List<string> lineNames = new List<string>();

            List<List<string>> fileData = CsvReader.Read(_linesLocalization.text, columnSeparator: ';');

            foreach (List<string> lineData in fileData)
            {
                if (lineData[0] == "end")
                {
                    break;
                }

                lineNames.Add(lineData[0]);
            }

            // Check if all lines are in the localization file

            foreach (var line in _generatedLines)
            {
                if (lineNames.Contains(line.LineName) == false)
                {
                    if (throwException)
                    {
                        throw new Exception($"Line {line.LineName} is not in the localization file.");
                    }

                    errorsFound = true;
                    Debug.LogError($"Line {line.LineName} is not in the localization file.");
                }
            }

            if (errorsFound == false)
            {
                Debug.Log("Congratulations! No errors were detected in the localization file!");
            }
        }

        // Validation

        private bool _detectedErrors;

        protected override void ValidateYaml()
        {
            LoadConversationYamlData();

            _detectedErrors = false;

            ValidateNames(throwException: false);
            ValidateConnections(throwException: false);

            if (_detectedErrors == false)
            {
                Debug.Log("Congratulations! No errors were detected in the dialogue file!");
            }
        }

        private void ValidateNames(bool throwException = false)
        {
            List<string> names = new List<string>();

            foreach (var npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                if (names.Contains(npcResponseYamlData.NpcResponseName))
                {
                    Debug.LogError($"Duplicate name {npcResponseYamlData.NpcResponseName} found in npcResponses.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                names.Add(npcResponseYamlData.NpcResponseName);
            }

            foreach (var lineName in _conversationYamlData.GetLineNames())
            {
                if (names.Contains(lineName))
                {
                    Debug.LogError($"Duplicate name {lineName} found in lines.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                names.Add(lineName);
            }
        }

        private void ValidateConnections(bool throwException = false)
        {
            // Create lists of names

            List<string> npcResponseNames = new List<string>();
            List<string> playerResponseNames = new List<string>();
            List<string> chooserNames = new List<string>();

            foreach (var npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                npcResponseNames.Add(npcResponseYamlData.NpcResponseName);
            }

            // Check connections

            // NpcResponses

            foreach (var npcResponseYamlData in _conversationYamlData.NpcResponses)
            {
                if (npcResponseYamlData.NextPlayerResponseName != "" &&
                    playerResponseNames.Contains(npcResponseYamlData.NextPlayerResponseName) == false)
                {
                    Debug.LogError($"Connection from npcResponse {npcResponseYamlData.NpcResponseName} to " +
                                   $"playerResponse {npcResponseYamlData.NextPlayerResponseName} is invalid." +
                                   " Check the playerResponse's and the link's name.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                if (npcResponseYamlData.NextChooserName != "" &&
                    chooserNames.Contains(npcResponseYamlData.NextChooserName) == false)
                {
                    Debug.LogError($"Connection from npcResponse {npcResponseYamlData.NpcResponseName} to " +
                                   $"chooser {npcResponseYamlData.NextChooserName} is invalid." +
                                   " Check the chooser's and the link's name.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                if (npcResponseYamlData.NextNpcResponseName != "" &&
                    npcResponseNames.Contains(npcResponseYamlData.NextNpcResponseName) == false)
                {
                    Debug.LogError($"Connection from npcResponse {npcResponseYamlData.NpcResponseName} to " +
                                   $"npcResponse {npcResponseYamlData.NextNpcResponseName} is invalid." +
                                   " Check the npcResponse's and the link's name.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }
            }

            // ConversationStarter

            // Check connections

            if (_conversationYamlData.ConversationStarter.NpcResponseName != "" &&
                npcResponseNames.Contains(_conversationYamlData.ConversationStarter.NpcResponseName) == false)
            {
                Debug.LogError($"Connection from dialogueStarter to " +
                               $"npcResponse {_conversationYamlData.ConversationStarter.NpcResponseName} is invalid." +
                               " Check the npcResponse's and the link's name.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }

            // Check if empty

            if (_conversationYamlData.ConversationStarter.NpcResponseName == "")
            {
                Debug.LogError(
                    "ConversationStarter is empty. Please connect it to a npcResponse, a chooser or a playerResponse.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }
        }
    }
}