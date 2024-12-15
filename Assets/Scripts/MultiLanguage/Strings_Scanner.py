import os
import re
import json

def find_string_literals_in_file(file_path):
    string_literal_pattern = re.compile(r'"(.*?)"|\'(.*?)\'')
    results = []

    with open(file_path, 'r', encoding='utf-8') as file:
        for line_number, line in enumerate(file, start=1):
            matches = string_literal_pattern.findall(line)
            for match in matches:
                string_content = match[0] or match[1]
                if string_content.strip():  # exclude empty whitespace-only strings
                    results.append((line_number, line.strip(), string_content))
    return results

def scan_directory_for_strings(directory, file_exclusions, line_exclusions):
    results = []
    excluded_files = {name.lower() for name in file_exclusions} 

    for root, _, files in os.walk(directory):
        for file_name in files:
            # filters out non-C# files and files meeting conditions for exclusion
            if not file_name.endswith('.cs') or any(exclusion.lower() in file_name.lower() for exclusion in excluded_files):
                continue

            file_path = os.path.join(root, file_name)
            try:
                file_results = find_string_literals_in_file(file_path)
                for line_number, line_content, string_content in file_results:
                    # filters out/skips lines with excluded conditions
                    if any(exclusion in line_content for exclusion in line_exclusions):
                        continue
                    results.append({
                        'file': file_path,
                        'line_number': line_number,
                        'line_content': line_content,
                        'string': string_content
                    })
            except (UnicodeDecodeError, PermissionError) as e:
                print(f"Skipped file {file_path}: {e}")
                continue

    return results

def get_display_path(file_path):
    parts = file_path.split(os.sep)
    return os.sep.join(parts[-1:]) if len(parts) >= 3 else file_path


def main():
    
    current_script_path = os.path.abspath(__file__)
    multi_language_directory = os.path.dirname(current_script_path)
    scripts_directory = os.path.dirname(multi_language_directory)
    resources_directory = os.path.join(multi_language_directory, "Resources")
    
    print("Scanning directory:", scripts_directory)

    output_file = os.path.join(resources_directory, "English_Strings.json")


    # don't scan files with these keywords in the name
    file_exclusions = [
        'Assembly', 'RelativePositionHelper', 'GenerateEmbeddedObject',
        'GestureMenu', 'UserMovement_IOS', 'Laser', 'HeadNod', 'MenuBase', 
        'StopVibrationByType', 'CaneContact', 'Controller', 
        'MaterialLearnManager', 'SurroundInfoRetriever', 'MultiLanguageManager'
    ]
    # don't store strings in lines which contain these keywords
    line_exclusions = [
        '//', '/*', '*', 'NULL', 'N/A', 'case', '!=' , '==', '{ {', '.Find', 'Add', 
        'Contains', '.Log', 'None', 'NA', 'Camera', 'Accessibility', 'SettingManager',
        'List', '.LoadScene', 'StringToHash', 'Color', 'GetString', 'InvokeRepeating', 
        'StopFeedbackAudioByType', 'SwitchScene', 'Split', 'SetString', 'Replace', 
        '.name' , 'nametag', 'SystemName' , 'Remove', 'shorelineStatus'
    ]


    results = scan_directory_for_strings(scripts_directory, file_exclusions, line_exclusions)

    # counter to store results in a modifiable and accessible way, using indexing
    num = 1
    strings_dict = {}

    # iterates through results to extract string by itself
    for result in results:
        display_path = get_display_path(result['file'])

        # displays strings for debugging purposes
        # COMMENT THIS OUT for actual program
        print(f" #{num}, File: {display_path}, Line: {result['line_number']}, Content: {result['line_content']}, \n STRING: {result['string']} \n \n")

        # sets key and value pairs to output to JSON file
        key = f"{display_path}_{num}"
        value = result['string']
        strings_dict[key] = value

        num += 1

    # outputs dictionary of strings with key (fileName_indexNumber : 'string here') to JSON file
    with open(output_file, 'w', encoding='utf-8') as json_file:
        json.dump(strings_dict, json_file, indent=4)

    print(f"Results saved to {output_file}")

if __name__ == "__main__":
    main()
