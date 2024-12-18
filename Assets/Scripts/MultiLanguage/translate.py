import requests
import json
import os
import re

def translate(text, target_lang, api_url="http://localhost:5000/translate"):
    """
    Translate text from source language to target language using LibreTranslate.

    Parameters
    ----------
    text : str
        The text to be translated
    target_lang : str
        The desired language to translate to.

    Returns
    -------
    str
        The translated text

    Description
    -----------
    This function translates text given the source language and the language
    to translate to.

    Examples
    --------
    >>> print(translate("Hello, world!", "en", "es"))
    '¡Hola, mundo!`
    >>> print(translate("How are you?", "en", "zh"))
    '你好吗?'
    """

    data = {
        'q': text,
        'source': 'en',
        'target': target_lang,
        'format': 'text'
    }
    # Text will always be translated from English ('source': 'en')
    
    try:
        response = requests.post(api_url, data=data)
        response.raise_for_status()
        return response.json()['translatedText']
    except requests.RequestException as e:
        print(f"Error during translation request: {e}")
        return text


def load_json_file(file_path):
    """ Load JSON data from a file. """
    try:
        with open(file_path, "r", encoding='utf-8') as file:
            return json.load(file)
    except FileNotFoundError:
        print(f"File not found: {file_path}")
        return {} # Return empty dict to continue program (json.load returns dict)
    except json.JSONDecodeError:
        print(f"Error decoding JSON from {file_path}")
        return {}


def save_json_file(data, file_path):
    """ Save JSON data to a file with proper exception handling. """
    try:
        with open(file_path, "w", encoding="utf-8") as file:
            json.dump(data, file, ensure_ascii=False, indent=4)
            print(f"Translation successful: Data saved to {file_path}")
    except IOError as e:
        print(f"An error occurred while writing to {file_path}: {e}")


def main():
    # Paths for each language files
    script_directory = os.path.dirname(os.path.abspath(__file__)) # Absolute path of current directory
    #test versions
    #original_file_path = os.path.join(script_directory, "Test_English.json") # Joins current directory path with second arg 
    #english_file_path = os.path.join(script_directory, "Test_English_OPVERSION.json")
    #spanish_file_path = os.path.join(script_directory, "Spanish_Strings_OPVERSION.json")

    #actual files:
    original_file_path = os.path.join(script_directory, "English_Strings.json") # Joins current directory path with second arg 
    #english_file_path = os.path.join(script_directory, "Test_English_OPVERSION.json")
    spanish_file_path = os.path.join(script_directory, "Spanish_Strings.json")

    target_language_code = "es"
    data = load_json_file(original_file_path) # loads english 'data' (key value pairs with each string)

    #save_json_file(data, original_file_path)


    # PRE-PROCESSING THE STRINGS
    # finds each instance of curly braces
    pattern = r'\{.*?\}'

    # PADS extra character buffers around any instance of curly braces to protect them from translator
    extrabraces = {key: re.sub(r'\{', r'{{', value) for key, value in data.items()}
    extrabraces = {key: re.sub(r'\}', r'}}]]}', value) for key, value in extrabraces.items()}

    # PRINTS the original english dictionary after subbing in the extra braces
    print("Extra Braces dictionary: \n")
    for keys, values in extrabraces.items():
       print(f"{keys}: {values} \n\n")
   
    # REMOVE LATER, THIS JUST FILLS THE TRANSLATED-DATA DICTIONARY WITH THE PRE-TRANSLATED TEXT FROM THE FILE RATHER THAN TRANSLATING AGAIN, TO SAVE TIME
    """with open(spanish_file_path, "r") as file:
        translated_data = json.load(file)"""

    translated_data = {}


    # SENDS those extra braces strings to the translator
    for key, value in extrabraces.items():
        translated_text = translate(extrabraces[key], target_language_code)
        translated_text = translate(extrabraces[key], target_language_code)
        translated_data[key] = translated_text # Recall: A non-existent key will add a new key-value pair

    pattern2 = r'\{.*?\]\}\]\}|\{.*?\}\]\}\]|\{.*?\]\]\'|\{.*?\]\}'

    removerandomquote = r'\s\'\s'

    # FINDS each match from pattern above
    for (key, eng_value), (key, span_value) in zip(data.items(), translated_data.items()):
        matches_en = re.findall(pattern, eng_value)
        matches_sp = re.findall(pattern2, span_value)

        new_value = span_value
        # PRINTS each match
        print(key)
        print("EN:", matches_en)
        print("SP: ", matches_sp)

        for match_en, match_sp in zip(matches_en, matches_sp):
            span_value = span_value.replace(match_sp, match_en)  

        removerandomquote = r'\s\'\s'
        span_value = re.sub(removerandomquote, ' ', span_value)

        #remove leftover braces
        span_value = re.sub('{{', '{', span_value)
        span_value = re.sub('}]', '}', span_value)
        span_value = re.sub('}}', '}', span_value)

        translated_data[key] = span_value

        if '{' in eng_value:
            print(f"Key: {key}\n")
            print(f"  Original English value: {eng_value}\n")
            print(f"  PADDED English values:    {extrabraces[key]}\n")
            print(f"  PADDED value post-translation:      {new_value}\n")
            print(f"\n**FINAL value post-translation: {span_value}\n\n")


    for key, value in translated_data.items():
        print(f"{key}: {value}\n")


    # Save both the original and translated data
    #save_json_file(data, english_file_path)

    save_json_file(translated_data, spanish_file_path) #UNCOMMENT TO WRITE TO FILE

if __name__ == "__main__":
    main()