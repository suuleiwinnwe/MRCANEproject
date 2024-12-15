import requests
import json
import os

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
    resources_directory = os.path.join(script_directory, "Resources")
    json_file_path = os.path.join(resources_directory, "English_Strings.json") # Joins resources directory path with second arg 
    spanish_file_path = os.path.join(resources_directory, "Spanish_Strings.json")
    chinese_file_path = os.path.join(resources_directory, "Chinese_Strings.json")
    albanian_file_path = os.path.join(resources_directory, "Albanian_Strings.json")

    target_language_code = "es" # Choose language code here
    data = load_json_file(json_file_path)
    translated_data = {} # Initialize a dictionary to hold translated JSON

    for key, value in data.items():
        translated_text = translate(data[key], target_language_code)
        translated_data[key] = translated_text
        print("Text in English: " + value)
        print("Text in " + target_language_code + ": " + translated_text)

    save_json_file(translated_data, spanish_file_path) # Choose file path here


if __name__ == "__main__":
    main()


# TODO: Find a way to connect and make target language, print statement, and file paths more dynamic
# TODO: Add more information to translate and file management functions documentation