# Multilanguage Module Project

A module assigned as a project for CSC 350H Software Development (Honors) to improve the MRCane app developed for the Blind and Visually Impaired (BVI) people.

## Table of Contents

- [Informational/About](#informationalabout)
  - [MRCane](#mrcane)
  - [Multilanguage Module](#multilanguage-module)
  - [Developers and Roles/Contributions](#developers-and-rolescontributions)
  
- [Technical (For developers)](#technical-for-developers)
  - [Tools](#tools)
  - [`MultiLanguageManager` Class](#multilanguagemanager-class)
  - [JSON File Structure](#json-file-structure)

## Informational/About

### MRCane

MRCane is an app with the goal of helping the Blind and Visually Impaired (BLV) people with their perception by utilizing Virtual Reality and a "Mixed Reality Cane". The app eliminates the need of a big physical room, as users can use their iPhones, stay in the same spot, and still be able to walk around the virtual room. As a result, this app is a more cost-friendly alternative to the expensive virtual reality headsets.

### Multilanguage Module

One downside of the MRCane app is that it's only written in English, making it inaccessible for people who are non-English speakers. 

### Developers and Roles/Contributions

**Jason Palma (Group Coordinator)**:

- Utilized Git for Version Control extensively and helped group members with version control and pushing code.
  - Tested each commit rigorously to ensure implementation

- Implemented the LibreTranslate API utilized in the translate.py program
- Updated the `MultiLanguageManager` class
- Created and connected a language setting dropdown in Unity with the `MultiLanguageManager` class
- Created Strings_Replacer.py and Strings_Replacer_Undoer.py programs inspired by Lana's Strings_Scanner.py

**Lana Sullivan**:

- Developed Strings_Scanner.py by learning and implementing regular expressions 
- Implemented traversal through each file to find each user-facing string
- Developed JSON file structure for strings of different languages
- Assisted in creating the language setting dropdown in Unity
- Fixed formatted strings in translator tool so that variables within formatted strings remain in English

**Fakriha Kamal**:

- Initiated development of the `MultiLanguageManager` class

## Technical (For Developers)

Not just for developers but for anyone who wants a brief summary on some of the code developed in this Multilanguage Module, listed below is some of the tools, UML diagram, and further explanation of the code.

### Tools

There's certain tools developed that is not dependent on the Unity project itself. However, the Unity project is dependent on using these tools. The following tools are to be ran in order to generate JSON files for the respective language.

1. **Scan Tool (Strings_Scanner)**: Scans for C# files under the Scripts directory and scans each file for user-facing strings. The scanner is driven by regular expressions. Generates a the English_Strings.json file under the Resources directory.
2. **Translate (translate.py)**: Communicates with the LibreTranslate API. Must first open port before running the Python program. Please look at the translate.py files for further instructions on how and where to switch language. (Requires further modifications for ease-of-use).
3. **Strings Replacer (Strings_Replacer.py)**: Replaces string literals with a function call to the `MultiLanguageManager`'s `GetString` method. This allows a dynamic retrieval of the text from the correct JSON file depending on the current language setting. Must generate the English_Strings.json file with the Scan Tool

### `MultiLanguageManager` Class

#### UML Diagram

```mermaid
classDiagram
    class MultiLanguageManager {
        %% Static Fields
        - static MultiLanguageManager _instance

        %% Properties
        + string CurrentLanguage
        + Dictionary<string, string> Translations

        %% Methods
        + static MultiLanguageManager Instance()
        + void Awake()
        + void SwitchLanguage(string languageCode)
        - void LoadTranslations()
        + string GetFilePath(string fileName)
        + string GetString(string key)
    }

```

This class is implemented in a singleton pattern. There's only one instance of the `MultiLanguageManager` class that exists throughout every scene.

#### Attributes

- `MultiLanguageManager _instance`: An instance of the class itself to implement a singleton pattern
- `CurrentLanguage`: The current language the object is set to.
- `Translations`: Hold the value of the localized string/text depending on the what the `CurrentLanguage` is selected to

#### Methods

- `Awake()`: Part of a Unity function, used to initialize certain values or scripts that are dependent on each other 
- `SwitchLanguage(string languageCode)`: Switches the language
- `LoadTranslations()`: Loads the correct JSON file (Ex. English_Strings.json, Spanish_Strings.json, etc.) depending on what `CurrentLanguage` is set to.
- `GetFilePath(string fileName)`: Gets the correct file path depending on the OS using Unity directives (Ex. `#if UNITY_EDITOR`)
- `GetString(string key)`: Returns the string from the JSON file provided the key. Function calls are to replace string literals to utilize the different languages.

### JSON File Structure

In order to associate each JSON file for each language, the JSON structure follows this format:

```json
"FileOfString.cs_INDEX": "Text"
```

The scan tool searches through each C# file under the Scripts directory (with some exclusions) and for each user-facing string it finds, it generates the key with the file name and incrementing the index by 1 for the next string. This forms a English_Strings.json file in this format:

```json
{
    "SampleFile.cs_1": "Hello!",
    "SampleFile.cs_2": "How are you?",
    "OtherSampleFile.cs_3": "Walk forward"
}
```

When the translate tool runs, it keeps the same format but changes the value (the string) to its translated counterpart:

```json
{
    "SampleFile.cs_1": "Hola!",
    "SampleFile.cs_2": "Como estas?",
    "OtherSampleFile.cs_3": "Camina derecho"
}
```

