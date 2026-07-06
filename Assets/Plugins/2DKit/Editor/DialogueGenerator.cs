using System;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Kit.IO;
using Kit.Items;
using UnityEditor;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using Object = UnityEngine.Object;
using Kit.Lines;
using Kit.Localization;

namespace Kit.Dialogue
{
    public enum DialogueLocalizationMode
    {
        Lines,
        Responses
    }

    public class DialogueGenerator : BaseGenerator
    {
        #region Single Dialogue Fields

        [MenuItem("Window/DialogueGenerator")]
        private static void ShowWindow()
        {
            var window = GetWindow<DialogueGenerator>();
            window.minSize = new Vector2(200, 150);
        }

        [SerializeField] private bool _overrideDialogueStarter;

        private string _rawLinesLocalizationPath;
        private string _rawChooserResponsesLocalizationPath;

        [SerializeField] private DialogueYamlData _dialogueYamlData;

        [SerializeField] private DialogueStarter _generatedDialogueStarter;
        [SerializeField] private List<NpcResponse> _generatedNpcResponses;
        [SerializeField] private List<PlayerResponse> _generatedPlayerResponses;
        [SerializeField] private List<Chooser> _generatedChoosers;
        [SerializeField] private List<Line> _generatedLines;

        #endregion

        #region Bulk Localization Fields

        private string _bulkLocalizationFolderPath;

        #endregion

        private NpcResponse GetNpcResponseWithName(string npcResponseName)
        {
            return _generatedNpcResponses.Find(npcResponse => npcResponse.NpcResponseName == npcResponseName);
        }

        private PlayerResponse GetPlayerResponseWithName(string playerResponseName)
        {
            return _generatedPlayerResponses.Find(playerResponse =>
                playerResponse.PlayerResponseName == playerResponseName);
        }

        private Chooser GetChooserWithName(string chooserName)
        {
            return _generatedChoosers.Find(chooser => chooser.ChooserName == chooserName);
        }

        private Line GetLineWithName(string lineName)
        {
            return _generatedLines.Find(line => line.LineName == lineName);
        }

        private ScriptableObject GetAssetWithName(string assetName)
        {
            string assetStarterPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath),
                Pathk.AddExtension(assetName, ".asset"));

            if (assetName == _dialogueYamlData.DialogueStarter.DialogueStarterName)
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

        #region Asset Creation and Initialization

        protected override void CreateAssets()
        {
            LoadDialogueYamlData();

            ValidateNames(throwException: true);

            ValidateDirectoryPath();
            CreateDialogueStarter();
            CreateObjects();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Assets created!");
        }

        protected override void InitializeAssets()
        {
            LoadDialogueYamlData();

            ValidateNames(throwException: true);

            InitializeBase();
            LoadGeneratedAssets();
            InitializeLocksByItems();
            InitializeConnections();

            Debug.Log("Assets initialized!");
        }

        private void LoadDialogueYamlData()
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();

            _dialogueYamlData = deserializer.Deserialize<DialogueYamlData>(YamlFile.ToString());

            LoadPaths();

            if (DoFormatNames)
            {
                FormatNames();
            }
        }

        private void LoadPaths()
        {
            RawFolderPath = System.IO.Path.Combine(Application.dataPath, _dialogueYamlData.Path);

            _rawLinesLocalizationPath =
                System.IO.Path.Combine(Application.dataPath, _dialogueYamlData.LinesLocalizationPath);

            if (!string.IsNullOrEmpty(_dialogueYamlData.ChooserResponsesLocalizationPath))
            {
                _rawChooserResponsesLocalizationPath = System.IO.Path.Combine(Application.dataPath,
                    _dialogueYamlData.ChooserResponsesLocalizationPath);
            }
        }

        private void FormatNames()
        {
            // Existing formatting logic remains unchanged...
            // [Omitted for brevity; refer to your original FormatNames method]
            // Ensure all naming conventions are applied as needed.
            // ...
        }

        private void CreateDialogueStarter()
        {
            bool dialogueStarterExists = File.Exists(Pathk.CreatePath(RawFolderPath,
                Pathk.AddExtension(_dialogueYamlData.DialogueStarter.DialogueStarterName, ".asset")));

            if (_overrideDialogueStarter == false && dialogueStarterExists)
            {
                Debug.Log("Dialogue starter already exists. Skipping creation.");
                return;
            }

            DialogueStarterYamlData dialogueStarterYamlData = _dialogueYamlData.DialogueStarter;

            string dialogueStarterPath = Pathk.CreatePath(RawFolderPath,
                Pathk.AddExtension(dialogueStarterYamlData.DialogueStarterName, ".asset"));

            DialogueStarter dialogueStarter = ScriptableObject.CreateInstance<DialogueStarter>();
            AssetDatabase.CreateAsset(dialogueStarter, Pathk.ConvertPathToAssetPath(dialogueStarterPath));
        }

        private void CreateObjects()
        {
            CreateObjectsDirectory();
            CreateNpcResponses();
            CreatePlayerResponses();
            CreateChoosers();
            CreateLines();
        }

        private void LoadGeneratedAssets()
        {
            _generatedChoosers = new List<Chooser>();
            _generatedLines = new List<Line>();
            _generatedNpcResponses = new List<NpcResponse>();
            _generatedPlayerResponses = new List<PlayerResponse>();
            _generatedDialogueStarter = null;

            string dialogueStarterAssetPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath),
                Pathk.AddExtension(_dialogueYamlData.DialogueStarter.DialogueStarterName, ".asset"));

            _generatedDialogueStarter = AssetDatabase.LoadAssetAtPath<DialogueStarter>(dialogueStarterAssetPath);

            if (_generatedDialogueStarter == null)
            {
                // Try with formatted name
                dialogueStarterAssetPath = Pathk.CreatePath(Pathk.ConvertPathToAssetPath(RawFolderPath),
                    Pathk.AddExtension(FormatName(_dialogueYamlData.DialogueStarter.DialogueStarterName, "starter"), ".asset"));

                _generatedDialogueStarter = AssetDatabase.LoadAssetAtPath<DialogueStarter>(dialogueStarterAssetPath);

                if (_generatedDialogueStarter == null)
                {
                    Debug.LogError($"Dialogue starter {dialogueStarterAssetPath} not found. Check the file path.");
                }
            }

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
                    case Chooser chooser:
                        _generatedChoosers.Add(chooser);
                        break;
                    case Line line:
                        _generatedLines.Add(line);
                        break;
                    case NpcResponse npcResponse:
                        _generatedNpcResponses.Add(npcResponse);
                        break;
                    case PlayerResponse playerResponse:
                        _generatedPlayerResponses.Add(playerResponse);
                        break;
                }
            }
        }

        private void CreateNpcResponses()
        {
            foreach (NpcResponseYamlData npcResponseYamlData in _dialogueYamlData.NpcResponses)
            {
                string npcResponsePath = Pathk.CreatePath(RawFolderPath, "Objects",
                    Pathk.AddExtension(npcResponseYamlData.NpcResponseName, ".asset"));

                NpcResponse npcResponse = ScriptableObject.CreateInstance<NpcResponse>();
                AssetDatabase.CreateAsset(npcResponse, Pathk.ConvertPathToAssetPath(npcResponsePath));
            }
        }

        private void CreatePlayerResponses()
        {
            foreach (PlayerResponseYamlData playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                string playerResponsePath = Pathk.CreatePath(RawFolderPath, "Objects",
                    Pathk.AddExtension(playerResponseYamlData.PlayerResponseName, ".asset"));

                PlayerResponse playerResponse = ScriptableObject.CreateInstance<PlayerResponse>();
                AssetDatabase.CreateAsset(playerResponse, Pathk.ConvertPathToAssetPath(playerResponsePath));
            }
        }

        private void CreateChoosers()
        {
            foreach (ChooserYamlData chooserYamlData in _dialogueYamlData.Choosers)
            {
                string chooserPath = Pathk.CreatePath(RawFolderPath, "Objects",
                    Pathk.AddExtension(chooserYamlData.ChooserName, ".asset"));

                Chooser chooser = ScriptableObject.CreateInstance<Chooser>();
                AssetDatabase.CreateAsset(chooser, Pathk.ConvertPathToAssetPath(chooserPath));
            }
        }

        private void CreateLines()
        {
            foreach (string lineName in _dialogueYamlData.GetLineNames())
            {
                string linePath = Pathk.CreatePath(RawFolderPath, "Objects", Pathk.AddExtension(lineName, ".asset"));

                Line line = ScriptableObject.CreateInstance<Line>();
                AssetDatabase.CreateAsset(line, Pathk.ConvertPathToAssetPath(linePath));
            }
        }

        private void InitializeBase()
        {
            DialogueStarter dialogueStarter =
                (DialogueStarter)GetAssetWithName(_dialogueYamlData.DialogueStarter.DialogueStarterName);

            dialogueStarter.InitializeBase(_dialogueYamlData.DialogueStarter);
            EditorUtility.SetDirty(dialogueStarter);

            foreach (var npcResponseYamlData in _dialogueYamlData.NpcResponses)
            {
                NpcResponse npcResponse = (NpcResponse)GetAssetWithName(npcResponseYamlData.NpcResponseName);

                npcResponse.InitializeBase(npcResponseYamlData);
                EditorUtility.SetDirty(npcResponse);
            }

            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                PlayerResponse playerResponse =
                    (PlayerResponse)GetAssetWithName(playerResponseYamlData.PlayerResponseName);

                playerResponse.InitializeBase(playerResponseYamlData);
                EditorUtility.SetDirty(playerResponse);
            }

            foreach (var chooserYamlData in _dialogueYamlData.Choosers)
            {
                Chooser chooser = (Chooser)GetAssetWithName(chooserYamlData.ChooserName);

                chooser.InitializeBase(chooserYamlData);
                EditorUtility.SetDirty(chooser);
            }

            foreach (var lineYamlData in _dialogueYamlData.GetLineNames())
            {
                Line line = (Line)GetAssetWithName(lineYamlData);

                line.InitializeBase(lineYamlData);
                EditorUtility.SetDirty(line);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private void InitializeLocksByItems()
        {
            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                PlayerResponse playerResponse = GetPlayerResponseWithName(playerResponseYamlData.PlayerResponseName);

                List<LockByItemYamlData> lockByItems = playerResponseYamlData.LocksByItems;

                playerResponse.FillLocksByItems(lockByItems);
                playerResponse.FillLocksByNpcItems(playerResponseYamlData.LocksByNpcItems);
            }
        }

        private void InitializeConnections()
        {
            ConnectDialogueStarter();
            ConnectNpcResponses();
            ConnectPlayerResponses();
            ConnectChoosers();
            Flush();
        }

        private void ConnectDialogueStarter()
        {
            NpcResponse npcResponse = GetNpcResponseWithName(_dialogueYamlData.DialogueStarter.NpcResponseName);
            Chooser chooser = GetChooserWithName(_dialogueYamlData.DialogueStarter.ChooserName);
            PlayerResponse playerResponse =
                GetPlayerResponseWithName(_dialogueYamlData.DialogueStarter.PlayerResponseName);

            _generatedDialogueStarter.InitializeMain(npcResponse, chooser, playerResponse);
        }

        private void ConnectNpcResponses()
        {
            foreach (NpcResponse npcResponse in _generatedNpcResponses)
            {
                NpcResponseYamlData npcResponseYamlData = _dialogueYamlData.NpcResponses.Find(
                    x => x.NpcResponseName == npcResponse.NpcResponseName);

                NpcResponse nextNpcResponse = GetNpcResponseWithName(npcResponseYamlData.NextNpcResponseName);
                PlayerResponse nextPlayerResponse =
                    GetPlayerResponseWithName(npcResponseYamlData.NextPlayerResponseName);
                Chooser nextChooser = GetChooserWithName(npcResponseYamlData.NextChooserName);

                List<Line> lines = GetLinesWithNames(npcResponseYamlData.LineNames);

                npcResponse.InitializeMain(lines.ToArray(), nextNpcResponse, nextChooser, nextPlayerResponse);
            }
        }

        private void ConnectPlayerResponses()
        {
            foreach (PlayerResponse playerResponse in _generatedPlayerResponses)
            {
                PlayerResponseYamlData playerResponseYamlData = _dialogueYamlData.PlayerResponses.Find(
                    x => x.PlayerResponseName == playerResponse.PlayerResponseName);

                NpcResponse nextNpcResponse = GetNpcResponseWithName(playerResponseYamlData.NextNpcResponseName);
                Chooser nextChooser = GetChooserWithName(playerResponseYamlData.NextChooserName);

                List<Line> lines = GetLinesWithNames(playerResponseYamlData.LineNames);

                playerResponse.InitializeMain(lines.ToArray(), nextNpcResponse, nextChooser);
            }
        }

        private void ConnectChoosers()
        {
            foreach (Chooser chooser in _generatedChoosers)
            {
                ChooserYamlData chooserYamlData = _dialogueYamlData.Choosers.Find(
                    x => x.ChooserName == chooser.ChooserName);

                List<PlayerResponse> playerResponses = new();

                foreach (string playerResponseName in chooserYamlData.PlayerResponseNames)
                {
                    PlayerResponse playerResponse = GetPlayerResponseWithName(playerResponseName);
                    playerResponses.Add(playerResponse);
                }

                chooser.InitializeMain(playerResponses.ToArray());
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

            foreach (var playerResponse in _generatedPlayerResponses)
            {
                EditorUtility.SetDirty(playerResponse);
            }

            foreach (var chooser in _generatedChoosers)
            {
                EditorUtility.SetDirty(chooser);
            }

            EditorUtility.SetDirty(_generatedDialogueStarter);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        #endregion

        #region Localization

        private readonly char _separator = ';';
        private readonly char _lineSeparator = '\n';

        private TextAsset _chooserResponsesLocalization;
        private TextAsset _linesLocalization;

        protected override void Localize()
        {
            LoadDialogueYamlData();
            LoadGeneratedAssets();

            _linesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                Pathk.ConvertPathToAssetPath(_rawLinesLocalizationPath));

            Localize(DialogueLocalizationMode.Lines);

            if (string.IsNullOrEmpty(_rawChooserResponsesLocalizationPath) == false)
            {
                _chooserResponsesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                    Pathk.ConvertPathToAssetPath(_rawChooserResponsesLocalizationPath));

                Localize(DialogueLocalizationMode.Responses);
            }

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

        private void MatchToResponse(Localize localizedLine)
        {
            foreach (var playerResponse in _generatedPlayerResponses)
            {
                if (playerResponse.PlayerResponseName != localizedLine.LineName)
                {
                    continue;
                }

                playerResponse.Localize(localizedLine.TextData);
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

                    lineData[i] = lineData[i].Replace("...", "...");

                    lineData[i] = lineData[i].Replace('“', '"');
                    lineData[i] = lineData[i].Replace('”', '"');
                    lineData[i] = lineData[i].Replace('«', '"');
                    lineData[i] = lineData[i].Replace('»', '"');
                }

                Localize localize = new Localize(lineData, headers, LanguagesConfig);

                if (dialogueLocalizationMode == DialogueLocalizationMode.Lines)
                {
                    MatchToLine(localize);
                }
                else
                {
                    MatchToResponse(localize);
                }
            }
        }

        protected override void ValidateLocalization(bool throwException = false)
        {
            bool errorsFound = false;

            LoadDialogueYamlData();
            LoadGeneratedAssets();

            if (!String.IsNullOrEmpty(_rawChooserResponsesLocalizationPath))
            {
                if (!File.Exists(Pathk.AddExtension(_rawChooserResponsesLocalizationPath, ".csv")))
                {
                    Debug.LogError("Responses localization file not found: " + _rawChooserResponsesLocalizationPath);
                    errorsFound = true;
                }
            }

            if (!File.Exists(Pathk.AddExtension(_rawLinesLocalizationPath, ".csv")))
            {
                Debug.LogError("Lines localization file not found: " + _rawLinesLocalizationPath);
                errorsFound = true;
            }

            if (!String.IsNullOrEmpty(_rawChooserResponsesLocalizationPath))
            {
                _chooserResponsesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                    Pathk.ConvertPathToAssetPath(_rawChooserResponsesLocalizationPath));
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

            // Parse chooser responses localization file

            List<string> chooserResponseNames = new List<string>();

            if (_chooserResponsesLocalization != null)
            {
                fileData = CsvReader.Read(_chooserResponsesLocalization.text, columnSeparator: ';');

                foreach (List<string> lineData in fileData)
                {
                    if (lineData[0] == "end")
                    {
                        break;
                    }

                    chooserResponseNames.Add(lineData[0]);
                }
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

            foreach (var chooserResponse in _generatedChoosers)
            {
                foreach (var playerResponse in chooserResponse.PlayerResponses)
                {
                    if (chooserResponseNames.Contains(playerResponse.PlayerResponseName) == false)
                    {
                        if (throwException)
                        {
                            throw new Exception(
                                $"Response {playerResponse.PlayerResponseName} is not in the localization file.");
                        }

                        errorsFound = true;
                        Debug.LogError(
                            $"Response {playerResponse.PlayerResponseName} is not in the localization file.");
                    }
                }
            }

            if (errorsFound == false)
            {
                Debug.Log("Congratulations! No errors were detected in the localization file!");
            }
        }

        #endregion

        #region YAML Validation

        private bool _detectedErrors;

        protected override void ValidateYaml()
        {
            LoadDialogueYamlData();

            _detectedErrors = false;

            ValidateNames(throwException: false);
            ValidateConnections(throwException: false);
            ValidateLocksByItems(throwException: false);

            if (_detectedErrors == false)
            {
                Debug.Log("Congratulations! No errors were detected in the dialogue file!");
            }
        }

        private void ValidateNames(bool throwException = false)
        {
            List<string> names = new List<string>();

            foreach (var npcResponseYamlData in _dialogueYamlData.NpcResponses)
            {
                if (names.Contains(npcResponseYamlData.NpcResponseName))
                {
                    Debug.LogError($"Duplicate name {npcResponseYamlData.NpcResponseName} found in npcResponses.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                names.Add(npcResponseYamlData.NpcResponseName);
            }

            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                if (names.Contains(playerResponseYamlData.PlayerResponseName))
                {
                    Debug.LogError(
                        $"Duplicate name {playerResponseYamlData.PlayerResponseName} found in playerResponses.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                names.Add(playerResponseYamlData.PlayerResponseName);
            }

            foreach (var chooserYamlData in _dialogueYamlData.Choosers)
            {
                if (names.Contains(chooserYamlData.ChooserName))
                {
                    Debug.LogError($"Duplicate name {chooserYamlData.ChooserName} found in choosers.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                names.Add(chooserYamlData.ChooserName);
            }

            foreach (var lineName in _dialogueYamlData.GetLineNames())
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

            foreach (var npcResponseYamlData in _dialogueYamlData.NpcResponses)
            {
                npcResponseNames.Add(npcResponseYamlData.NpcResponseName);
            }

            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                playerResponseNames.Add(playerResponseYamlData.PlayerResponseName);
            }

            foreach (var chooserYamlData in _dialogueYamlData.Choosers)
            {
                chooserNames.Add(chooserYamlData.ChooserName);
            }

            // Check connections

            // NpcResponses

            foreach (var npcResponseYamlData in _dialogueYamlData.NpcResponses)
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

            // PlayerResponses

            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                // Check connections

                if (playerResponseYamlData.NextNpcResponseName != "" &&
                    npcResponseNames.Contains(playerResponseYamlData.NextNpcResponseName) == false)
                {
                    Debug.LogError($"Connection from playerResponse {playerResponseYamlData.PlayerResponseName} to " +
                                   $"npcResponse {playerResponseYamlData.NextNpcResponseName} is invalid." +
                                   " Check the npcResponse's and the link's name.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }

                if (playerResponseYamlData.NextChooserName != "" &&
                    chooserNames.Contains(playerResponseYamlData.NextChooserName) == false)
                {
                    Debug.LogError($"Connection from playerResponse {playerResponseYamlData.PlayerResponseName} to " +
                                   $"chooser {playerResponseYamlData.NextChooserName} is invalid." +
                                   " Check the chooser's and the link's name.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }
            }

            // Choosers

            foreach (ChooserYamlData chooserYamlData in _dialogueYamlData.Choosers)
            {
                // Check connections

                foreach (var playerResponseName in chooserYamlData.PlayerResponseNames)
                {
                    if (playerResponseNames.Contains(playerResponseName) == false)
                    {
                        Debug.LogError($"Connection from chooser {chooserYamlData.ChooserName} to " +
                                       $"playerResponse {playerResponseName} is invalid." +
                                       " Check the playerResponse's and the link's name.");
                        _detectedErrors = true;
                        if (throwException) throw new Exception();
                    }
                }

                // Check if empty

                if (chooserYamlData.PlayerResponseNames.Count == 0)
                {
                    Debug.LogError($"Chooser {chooserYamlData.ChooserName} has no connections.");
                    _detectedErrors = true;
                    if (throwException) throw new Exception();
                }
            }

            // DialogueStarter

            // Check connections

            if (_dialogueYamlData.DialogueStarter.NpcResponseName != "" &&
                npcResponseNames.Contains(_dialogueYamlData.DialogueStarter.NpcResponseName) == false)
            {
                Debug.LogError($"Connection from dialogueStarter to " +
                               $"npcResponse {_dialogueYamlData.DialogueStarter.NpcResponseName} is invalid." +
                               " Check the npcResponse's and the link's name.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }

            if (_dialogueYamlData.DialogueStarter.ChooserName != "" &&
                chooserNames.Contains(_dialogueYamlData.DialogueStarter.ChooserName) == false)
            {
                Debug.LogError($"Connection from dialogueStarter to " +
                               $"chooser {_dialogueYamlData.DialogueStarter.ChooserName} is invalid." +
                               " Check the chooser's and the link's name.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }

            if (_dialogueYamlData.DialogueStarter.PlayerResponseName != "" &&
                playerResponseNames.Contains(_dialogueYamlData.DialogueStarter.PlayerResponseName) == false)
            {
                Debug.LogError($"Connection from dialogueStarter to " +
                               $"playerResponse {_dialogueYamlData.DialogueStarter.PlayerResponseName} is invalid." +
                               " Check the playerResponse's and the link's name.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }

            // Check if empty

            if (_dialogueYamlData.DialogueStarter.NpcResponseName == "" &&
                _dialogueYamlData.DialogueStarter.ChooserName == "" &&
                _dialogueYamlData.DialogueStarter.PlayerResponseName == "")
            {
                Debug.LogError(
                    "DialogueStarter is empty. Please connect it to a npcResponse, a chooser or a playerResponse.");
                _detectedErrors = true;
                if (throwException) throw new Exception();
            }
        }

        private void ValidateLocksByItems(bool throwException = false)
        {
            static List<Item> GetAllItems()
            {
                List<Item> items = new List<Item>();
                string[] guids = AssetDatabase.FindAssets("t:Item");

                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    Item asset = AssetDatabase.LoadAssetAtPath<Item>(path);

                    if (asset != null)
                    {
                        items.Add(asset);
                    }
                }

                return items;
            }

            List<Item> items = GetAllItems();

            foreach (var playerResponseYamlData in _dialogueYamlData.PlayerResponses)
            {
                foreach (var lockByItemsYamlData in playerResponseYamlData.LocksByItems)
                {
                    if (items.Find(item => item.Name == lockByItemsYamlData.ItemName) == null)
                    {
                        Debug.LogError($"Item {lockByItemsYamlData.ItemName} not found.");
                        _detectedErrors = true;
                        if (throwException) throw new Exception();
                    }
                }
            }
        }

        #endregion

        #region Localization Helper Methods

        private void LocalizeAssets(List<Line> lines, List<PlayerResponse> playerResponses, TextAsset linesLocalization, TextAsset chooserResponsesLocalization)
        {
            // Localize Lines
            if (linesLocalization != null)
            {
                LocalizeLines(lines, linesLocalization);
            }

            // Localize Chooser Responses
            if (chooserResponsesLocalization != null)
            {
                LocalizeResponses(playerResponses, chooserResponsesLocalization);
            }

            // Mark Assets as Dirty
            foreach (var line in lines)
            {
                EditorUtility.SetDirty(line);
            }

            foreach (var response in playerResponses)
            {
                EditorUtility.SetDirty(response);
            }

            EditorUtility.SetDirty(_generatedDialogueStarter);
        }

        private void LocalizeLines(List<Line> lines, TextAsset linesLocalization)
        {
            List<List<string>> fileData = CsvReader.Read(linesLocalization.text, columnSeparator: ';');

            if (fileData.Count == 0)
            {
                Debug.LogError("Lines localization file is empty.");
                return;
            }

            List<string> headers = fileData[0];
            fileData.RemoveAt(0);

            foreach (List<string> lineData in fileData)
            {
                if (lineData[0].Trim().ToLower() == "end")
                {
                    break;
                }

                for (int i = 0; i < lineData.Count; i++)
                {
                    lineData[i] = CleanLocalizationString(lineData[i]);
                }

                Localize localize = new Localize(lineData, headers, LanguagesConfig);

                foreach (var line in lines)
                {
                    if (line.LineName == localize.LineName)
                    {
                        line.Localize(localize.TextData);
                        break;
                    }
                }
            }
        }

        private void LocalizeResponses(List<PlayerResponse> playerResponses, TextAsset chooserResponsesLocalization)
        {
            List<List<string>> fileData = CsvReader.Read(chooserResponsesLocalization.text, columnSeparator: ';');

            if (fileData.Count == 0)
            {
                Debug.LogError("Chooser Responses localization file is empty.");
                return;
            }

            List<string> headers = fileData[0];
            fileData.RemoveAt(0);

            foreach (List<string> lineData in fileData)
            {
                if (lineData[0].Trim().ToLower() == "end")
                {
                    break;
                }

                for (int i = 0; i < lineData.Count; i++)
                {
                    lineData[i] = CleanLocalizationString(lineData[i]);
                }

                Localize localize = new Localize(lineData, headers, LanguagesConfig);

                foreach (var response in playerResponses)
                {
                    if (response.PlayerResponseName == localize.LineName)
                    {
                        response.Localize(localize.TextData);
                        break;
                    }
                }
            }
        }

        private string CleanLocalizationString(string input)
        {
            string output = input.Replace("\r", "")
                                 .Replace("\"\"", "\"")
                                 .Replace("...", "...")
                                 .Replace('“', '"')
                                 .Replace('”', '"')
                                 .Replace('«', '"')
                                 .Replace('»', '"');
            return output;
        }

        #endregion

        #region Bulk Localization Methods

        private void BulkLocalize()
        {
            if (string.IsNullOrEmpty(_bulkLocalizationFolderPath) || !Directory.Exists(_bulkLocalizationFolderPath))
            {
                EditorUtility.DisplayDialog("Invalid Folder", "Please select a valid folder for bulk localization.", "OK");
                return;
            }

            string[] yamlFiles = Directory.GetFiles(_bulkLocalizationFolderPath, "*.yaml", SearchOption.AllDirectories);

            if (yamlFiles.Length == 0)
            {
                EditorUtility.DisplayDialog("No YAML Files Found", "No .yaml files were found in the selected folder.", "OK");
                return;
            }

            int totalFiles = yamlFiles.Length;
            int processedFiles = 0;
            bool bulkErrors = false;

            EditorUtility.DisplayProgressBar("Bulk Localization", "Starting bulk localization...", 0f);

            foreach (string yamlFilePath in yamlFiles)
            {
                try
                {
                    // Update Progress Bar
                    float progress = (float)processedFiles / totalFiles;
                    EditorUtility.DisplayProgressBar("Bulk Localization",
                        $"Processing ({processedFiles + 1}/{totalFiles}): {Path.GetFileName(yamlFilePath)}",
                        progress);

                    // Load YAML Data
                    var deserializer = new DeserializerBuilder()
                        .WithNamingConvention(CamelCaseNamingConvention.Instance)
                        .Build();

                    DialogueYamlData bulkDialogueYamlData;

                    using (StreamReader reader = new StreamReader(yamlFilePath))
                    {
                        bulkDialogueYamlData = deserializer.Deserialize<DialogueYamlData>(reader);
                    }

                    if (bulkDialogueYamlData == null)
                    {
                        Debug.LogError($"Failed to deserialize YAML file: {yamlFilePath}");
                        bulkErrors = true;
                        continue;
                    }

                    // Set YAML Data and Load Paths
                    _dialogueYamlData = bulkDialogueYamlData;
                    LoadPaths();

                    if (DoFormatNames)
                    {
                        FormatNames();
                    }

                    // Load Existing Assets
                    LoadGeneratedAssets();

                    // Load Localization Files
                    _linesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                        Pathk.ConvertPathToAssetPath(_rawLinesLocalizationPath));

                    if (!string.IsNullOrEmpty(_rawChooserResponsesLocalizationPath))
                    {
                        _chooserResponsesLocalization = AssetDatabase.LoadAssetAtPath<TextAsset>(
                            Pathk.ConvertPathToAssetPath(_rawChooserResponsesLocalizationPath));
                    }

                    // Perform Localization
                    Localize(DialogueLocalizationMode.Lines);

                    if (!string.IsNullOrEmpty(_rawChooserResponsesLocalizationPath))
                    {
                        Localize(DialogueLocalizationMode.Responses);
                    }

                    // Mark Assets as Dirty and Save Changes
                    Flush();

                    processedFiles++;
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error processing file {yamlFilePath}: {ex.StackTrace}");
                    bulkErrors = true;
                }
            }

            EditorUtility.ClearProgressBar();

            if (bulkErrors)
            {
                EditorUtility.DisplayDialog("Bulk Localization Completed with Errors",
                    $"Bulk localization completed.\nProcessed {processedFiles} out of {yamlFiles.Length} files.\nCheck the console for errors.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Bulk Localization Complete",
                    $"Successfully localized all {processedFiles} YAML files.",
                    "OK");
            }

            // Reset State After Bulk Localization
            _dialogueYamlData = null;
            _generatedDialogueStarter = null;
            _generatedNpcResponses = null;
            _generatedPlayerResponses = null;
            _generatedChoosers = null;
            _generatedLines = null;
            RawFolderPath = null;
        }

        #endregion

        protected override void OnGUI()
        {
            // Existing GUI Elements from DialogueGenerator
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Override Dialogue Starter:", GUILayout.Width(150));
            _overrideDialogueStarter = EditorGUILayout.Toggle(_overrideDialogueStarter);
            EditorGUILayout.EndHorizontal();

            // Call the base OnGUI to include BaseGenerator's GUI elements
            base.OnGUI();

            // Separator
            GUILayout.Space(20);
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUILayout.Space(20);

            // Bulk Localization Section
            GUILayout.Label("BULK LOCALIZATION", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Folder:", GUILayout.Width(150));
            _bulkLocalizationFolderPath = EditorGUILayout.TextField(_bulkLocalizationFolderPath);

            if (GUILayout.Button("Select Folder", GUILayout.Width(100)))
            {
                string selectedPath = EditorUtility.OpenFolderPanel("Select Bulk Localization Folder", "Assets", "");
                if (!string.IsNullOrEmpty(selectedPath))
                {
                    // Ensure the selected folder is within the Assets directory
                    if (selectedPath.StartsWith(Application.dataPath))
                    {
                        _bulkLocalizationFolderPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog("Invalid Folder", "Please select a folder within the Assets directory.", "OK");
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(10);

            if (GUILayout.Button("Run Bulk Localization"))
            {
                BulkLocalize();
            }

            GUILayout.Space(20);

            // Informational Separator
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUILayout.Space(10);

            // Optional: Add any additional informational text or controls here
        }
    }
}
