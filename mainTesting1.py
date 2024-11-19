import os
import re
import pprint as pp
import json


def findstring_literals_in_file(file_path):
    """Find string literals in a file and return their line number and content."""
    results = []
    string_literal_pattern = re.compile(r'(["\'])(?:(?=(\\?))\2.)*?\1')


    with open(file_path, 'r', encoding='utf-8') as file:
        for line_number, line in enumerate(file, start=1):
            matches = string_literal_pattern.findall(line)
            if matches:
                results.append((line_number, line.strip()))
    return results

def scan_directory_for_strings(directory):
    """Traverse a directory and scan for string literals in all files."""
    results = []
    count = 0
    for root, _, files in os.walk(directory):
        for file_name in files:

            if not file_name.endswith('.cs') or 'Assembly' in file_name:
                continue

            file_path = os.path.join(root, file_name)

            try:
                file_results = findstring_literals_in_file(file_path)
                for line_number, line_content in file_results:
                    #filters out quotations from comments -- assumes each comment has its own line, modify if needed
                    if '//' in line_content or '/*' in line_content or line_content.lstrip().startswith('*'):
                        continue

                    #filters out other list items:
                    if line_content.lstrip().startswith('"'):
                        continue

                    #filters out comparisons, or lists:
                    if '!= ' in line_content or '==' in line_content or 'if' in line_content or '{ {' in line_content:
                        continue

                    #filter special case: formatted string
                    #if '{' in line_content and '$' in line_content:

                    #filters out common keywords:
                    if 'NULL' in line_content or 'N/A' in line_content or "case" in line_content or 'None' in line_content or 'NA' in line_content:
                        continue

                    #filters out string variable declarations:
                    if 'name' in line_content or 'Name' in line_content or 'Replace' in line_content:
                        continue

                    #filters out non-user facing strings like .find and .add function
                    if '.Find' in line_content or 'Add' in line_content or 'Contains' in line_content:
                        continue

                    if 'InvokeRepeating' in line_content  or 'GetString' in line_content or 'StopFeedbackAudioByType' in line_content:
                        continue

                    if 'SwitchScene' in line_content or 'Split' in line_content:
                        continue
                                        
                    if '.Log' in line_content or 'List' in line_content:
                        continue

                    if '.LoadScene' in line_content:
                        continue

                    if 'StringToHash' in line_content or 'Contains' in line_content or 'Color' in line_content:
                        continue

                    if 'StringToHash' in line_content or 'shoreLineStatus' in line_content or 'GameObject' in line_content:
                        continue

                    #filters out unnecessary files:
                    if 'GlobalSetting' in file_path or 'RelativePositionHelper' in file_path or 'GenerateEmbeddedObject' in file_path:
                        continue

                    if 'SetString' in line_content:
                        continue
                    
                    if 'GestureMenu' in file_path or 'UserMovement_IOS' in file_path or 'Laser' in file_path or 'HeadNod' in file_path:
                        continue

                    if 'MenuBase' in file_path or 'StopVibrationByType' in file_path or 'shorelineStatus' in file_path or 'CaneContact' in file_path:
                        continue

                    if 'Controller' in file_path or 'MaterialLearnManager' in file_path: #or 'StopVibrationByType' in file_path or 'shorelineStatus' in file_path or 'CaneContact' in file_path:
                        continue

                    if 'FrontInfoRetriever' in file_path or 'SurroundInfoRetriever' in file_path:
                        if "message" not in line_content:
                            continue

                    #finally filtered out whitespace strings
                    filtered_content = omit_nonStrings(line_content)

                    if filtered_content:
                        results.append({
                            'file': file_path,
                            'line_number': line_number,
                            'line_content': line_content
                        })

                        count += 1
            except (UnicodeDecodeError, PermissionError):
                # Skip files that can't be read or are restricted
                continue
    print("Current***Lines$: ", count)
    return results

""" def omit_nonStrings(results):
    pattern = r'"(.*?)"'
    string = re.findall(pattern, results)

    return string """

""" #removes the rest of the line besides the string
def omit_nonStrings(line_content):
    pattern = r'"(.*?)"'
    match = re.search(pattern, line_content)
    return match.group(1) if match else "" """

"""def omit_nonStrings(line_content):
    pattern = r'"(.*?)"'
    match = re.search(pattern, line_content)
    if match:
        result = match.group(1)
        # Return the string only if it is not empty or just spaces
        if result.strip() and result:
            return result"""

def omit_nonStrings(line_content):
    pattern = r'"(.*?)"'

    if '+' in line_content:
        # Split by '+' and find all string literals in each segment
        segments = line_content.split('+')
        strings = []

        for segment in segments:
            matches = re.findall(pattern, segment)
            if matches:
                for match in matches:
                    # Only add non-empty, non-space strings
                    if match.strip():
                        strings.append(match)

        return strings if strings else None  # Return a list if found, or None

    else:
        # For lines without '+', return a single string match
        match = re.search(pattern, line_content)
        if match:
            result = match.group(1)
            return result if result.strip() else None 


def get_file_path(file_path):
    """Return the last two folders and the file name from a given file path."""
    parts = file_path.split(os.sep)  # Split the path into parts based on the OS separator
    # Get the last folder and the file name and joining them
    return os.sep.join(parts[-1:]) if len(parts) >= 3 else file_path


""" *Test folder*
directory_to_scan = "C:\\Users\\lanas\\OneDrive\\Documents\\School\\Fall 2024\\CSC 350H - Software Engineering\\MultilingualModule VR Cane\\DummyFolder" """

directory_to_scan = r"C:\Users\lanas\OneDrive\Documents\School\Fall 2024\CSC 350H - Software Engineering\MultilingualModule VR Cane\MRCane-main\Assets\Scripts"

results = scan_directory_for_strings(directory_to_scan)

print('********************************new compile**************************')

num = 1
strings_dict = {}


for result in results:
    display_path = get_file_path(result['file'])


    #version that only shows the string
    #print(f"File: {display_path}, Line: {result['line_number']}, Content: {omit_nonStrings(result['line_content'])}")

    #version that shows whole line:
    #print(f" #{num}, File: {display_path}, Line: {result['line_number']}, Content: {result['line_content']}")
    #num += 1

    #debug version of print
    print(f" #{num}, File: {display_path}, Line: {result['line_number']}, Content: {result['line_content']}, \n STRING: {omit_nonStrings(result['line_content'])} \n \n")

    key = f"{display_path}_{num}"
    value = f"{omit_nonStrings(result['line_content'])}"

    strings_dict[key] = value

    num += 1

pp.pp(strings_dict)

with open('English_Strings.json', 'w') as json_file:
    json.dump(strings_dict, json_file, indent=4)