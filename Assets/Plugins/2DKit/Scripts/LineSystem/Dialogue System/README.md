# DialogueSystem

This is a dialogue system for Unity.

## Features

- Simple to use
- Localization support

## How to use

### Stage 1: Create a new dialogue in the .yaml file

DialogueSystem uses a .yaml file to store the dialogue connections and settings. 
You can create a new dialogue by creating a new .yaml file.

You can find an example of the .yaml file here: [ExampleDialogue.yaml](ExampleDialogue.yaml)

Let's look at what has to be in the .yaml file. 
First, you will need to write the path to the folder where the dialogue files will created.

```yaml
path: Resources/Dialogues
```

> NOTE: Although the .yaml file can be created anywhere,
it is recommended to create it in the `Assets/Resources/Dialogues/ YOUR SCENE NAME` folder.

> NOTE: It is recommended to write the path as `Resources/Dialogues/Your scene name/ DIALOGUE DIRECTORY NAME`.

It is also required to connect localization files to the dialogue.
These are .csv files that contain the lines that will be displayed in the dialogue window.

You can do this by writing the following:

```yaml
linesLocalizationPath: "Dialogues/Spaceship/Intro AI Dialogue.csv"
chooserResponsesLocalizationPath: "Dialogues/Spaceship/Intro AI Dialogue Chooser Responses.csv"
```

> NOTE: chooserResponsesLocalizationPath is required only if you are using the Chooser dialogue object.

Then, you will need to implement the dialogue objects.
There are several of them:

- DialogueStarter
- PlayerResponse
- NpcResponse
- Chooser

#### DialogueStarter

This is the first dialogue object in the dialogue chain.
It is used to start the dialogue.

```yaml
dialogueStarter:
  dialogueStarterName: ''
  npcResponseName: '' # Provide one of the three
  playerResponseName: '' # Provide one of the three
  chooserName: '' # Provide one of the three
  canBeRepeatedlyExecuted: false # Optional
```

`dialogueStarterName` is the name of the dialogue starter. 
It identifies the dialogue starter between other dialogue starters.

`npcResponseName`, `playerResponseName` and `chooserName` are the names of the dialogue objects 
that will be executed after the dialogue starter. You must specify one of them.
We will talk about them later.

`canBeRepeatedlyExecuted` is an optional boolean value that indicates 
whether the dialogue starter can be executed repeatedly on a single npc.

Write dialogue starters in the following format:

```yaml
dialogueStarter:
  dialogueStarterName: 'cat_dialogue'
  npcResponseName: 'npc1_have_you_seen_my_cat'
```

#### PlayerResponse

This is the dialogue object that is used to display the player's response.

```yaml
playerResponse:
  playerResponseName: ''
  lineNames: []
  nextNpcResponseName: '' # Optionally provide one of the two
  nextChooserName: '' # Optionally provide one of the two
  hideByDefault: false # Optional
```

`playerResponseName` is the name of the player response. Make sure it is unique.

`lineNames` is a list of lines that will be displayed in the dialogue window.
They correspond to the line names that will be used in the localization file.
More than that, each line has a separate presenter in the game.

`nextNpcResponseName` and `nextChooserName` are the names of the dialogue objects
that will be executed after the player response. You must specify one of them to continue the dialogue.

`hideByDefault` is an optional boolean value that indicates whether the player response
will be hidden by default. This value can be changed through code later to reveal the response.

> NOTE: To exit the dialogue, leave the `nextNpcResponseName` and `nextChooserName` fields empty.

Write player responses in the following format:

```yaml
playerResponses:
  #Player: Um, excuse me, can I ask you something?
  - playerResponseName: 'player_ask_question'
    lineNames: ['player_ask_question_0']
    nextNpcResponseName: 'npc1_ask_question'
    
  #Player: I think I saw someone in a black hoodie earlier, too. Do you think it could be related to your missing cat?
  - playerResponseName: 'player_saw_black_hoodie'
    lineNames: ['player_saw_black_hoodie_0']
    nextNpcResponseName: 'npc1_good_point'
```

#### NpcResponse

This is the dialogue object that is used to display the npc's response.

```yaml
NpcResponse:
  npcResponseName: ''
  lineNames: []
  nextChooserName: '' # Optionally provide one of the three
  nextPlayerResponseName: '' # Optionally provide one of the three
  nextNpcResponseName: '' # Optionally provide one of the three
  dialogueableNpcTag: 0 # Can be ignored if there is only one NPC in the dialogue
```

`npcResponseName` is the name of the npc response. Make sure it is unique.

`lineNames` is a list of lines that will be displayed in the dialogue window.

`nextChooserName`, `nextPlayerResponseName` and `nextNpcResponseName` are the names of the dialogue objects
that will be executed after the npc response. You must specify one of them.

`dialogueableNpcTag` is an optional integer value that indicates the tag of the npc that will be used in the response.
It is used when there are several dialogueable npcs in the scene.

> NOTE: To exit the dialogue, leave the `nextChooserName`, `nextPlayerResponseName` and `nextNpcResponseName` fields empty.

Write npc responses in the following format:

```yaml
npcResponses:
  #NPC1: Hey, have you seen my cat around here? I can't seem to find him anywhere.
  - npcResponseName: 'npc1_have_you_seen_my_cat'
    lineNames: ['npc1_have_you_seen_my_cat_0']
    nextNpcResponseName: 'npc2_have_not_seen_cat'
    dialogueableNpcTag: 1
    
  #NPC2: No, I haven't seen him. But I did see something strange earlier. There was a guy in a black hoodie wandering around the area, and he looked suspicious.
  - npcResponseName: 'npc2_have_not_seen_cat'
    lineNames: ['npc2_have_not_seen_cat_0', 'npc2_have_not_seen_cat_1']
    nextPlayerResponseName: 'player_ask_question'
    dialogueableNpcTag: 2
```

#### Chooser

This is the dialogue object that is used for player to be able to choose one of the responses.

```yaml
Chooser:
  chooserName: ''
  playerResponseNames: []
```

`chooserName` is the name of the chooser. Make sure it is unique.

`playerResponseNames` is a list of player responses that will be displayed in the dialogue window.

Write choosers in the following format:

```yaml
choosers:
  - chooserName: 'will_help_or_not'
    playerResponseNames: ['player_should_i_go_with_npc2', 'player_dont_have_time']
```

### Stage 2: Dialogue Generator window

Open the Dialogue Generator window from the menu `Window -> Dialogue Generator`.

You have opened the Dialogue Generator window. 

![Dialogue Generator Window](images/dialogue-generator-window.png)

It has the following fields:

`yamlFile` - the file that contains the dialogue data, drag and drop the file here;

`clearDialogueFolderIfExists` - if the dialogue folder already exists, it will be cleared;

`formatNames` - will format the names of the dialogue objects into a consistent format by adding 
_response to responses, _0, _1, _2, etc. to lines, _starter to the dialogue starter and _chooser to the chooser;

It also has the following buttons:

`Validate YAML` - checks the sanity of the dialogue file;

`Create Assets` - creates the dialogue assets;

`Initialize Assets` - fills the dialogue assets with the dialogue data and connects them;

`Localize` - localizes the dialogue data;

`Run Everything` - runs all the above steps.