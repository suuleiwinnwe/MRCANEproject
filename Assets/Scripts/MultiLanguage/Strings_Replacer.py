import os
import re
import json
import shutil

def backup_file_as_text(file_path, backup_directory):
    """
    Backup the original file to the backup directory as a .txt file.
    """
    relative_path = os.path.relpath(file_path, start=os.path.dirname(backup_directory))
    backup_path = os.path.join(backup_directory, relative_path + ".txt")  # Save as .txt
    os.makedirs(os.path.dirname(backup_path), exist_ok=True)
    shutil.copy2(file_path, backup_path)

def replace_strings_in_file(file_path, string_map, backup_directory):
    """
    Replace string literals in the file with the corresponding multiLanguageManager.GetString(key),
    and backup the original file as a .txt.
    """
    backup_file_as_text(file_path, backup_directory)

    with open(file_path, 'r', encoding='utf-8') as file:
        lines = file.readlines()

    updated_lines = []
    modified = False

    # Regex to find string literals (both single and double-quoted)
    string_literal_pattern = re.compile(r'(["\'])(.*?)(\1)')  # Matches strings enclosed in '' or ""

    for line in lines:
        original_line = line
        matches = string_literal_pattern.finditer(line)

        for match in matches:
            string_content = match.group(2)
            if string_content in string_map.values():
                key = next(k for k, v in string_map.items() if v == string_content)
                line = line.replace(match.group(0), f'MultiLanguageManager.Instance.GetString("{key}")')
                modified = True

        updated_lines.append(line)

    if modified:
        with open(file_path, 'w', encoding='utf-8') as file:
            file.writelines(updated_lines)

    return modified

def replace_strings_in_directory(directory, string_map, backup_directory, included_files):
    """
    Scan a directory for .cs files and replace string literals in them using string_map.
    Backup each file before making replacements, saving as .txt.
    Process only files in the included_files list.
    """
    for root, _, files in os.walk(directory):
        for file_name in files:
            if file_name.endswith('.cs') and file_name in included_files:
                file_path = os.path.join(root, file_name)
                try:
                    replaced = replace_strings_in_file(file_path, string_map, backup_directory)
                    if replaced:
                        print(f"Updated strings in {file_path}")
                except Exception as e:
                    print(f"Failed to update {file_path}: {e}")

def main():
    # Determine paths dynamically
    current_script_path = os.path.abspath(__file__)
    multi_language_directory = os.path.dirname(current_script_path)
    resources_directory = os.path.join(multi_language_directory, "Resources")
    scripts_directory = os.path.dirname(multi_language_directory)
    backup_directory = os.path.join(multi_language_directory, "Backup")

    # Path to the English strings JSON file
    json_file_path = os.path.join(resources_directory, "English_Strings.json")

    included_files = [ # INCLUDE FILES HERE
        "TrickyScenarioTargetProcess.cs", # Successful
        "AdvancedSettingsMenu.cs", # Successful
        "MainMenu.cs", # Successful
        "QuestionSceneProcess.cs", # Successful
        "WayPointTutorial_Circle.cs", # Successful (2 f strings)
        "WayPointTutorialProcess_Circle.cs", # Successful
        "WayPointTutorial_Walk.cs" # Successful (2 f strings)
        ]

    with open(json_file_path, 'r', encoding='utf-8') as json_file:
        string_map = json.load(json_file)

    replace_strings_in_directory(scripts_directory, string_map, backup_directory, included_files)

if __name__ == "__main__":
    main()
