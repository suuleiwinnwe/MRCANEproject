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
    response = requests.post(api_url, data=data)
    return response.json()['translatedText']


script_directory = os.path.dirname(os.path.abspath(__file__)) # Absolute path of current directory
json_file_path = os.path.join(script_directory, "English_Strings.json") # Joins current directory path with second arg 
spanish_file_path = os.path.join(script_directory, "Spanish_Strings.json")
chinese_file_path = os.path.join(script_directory, "Chinese_Strings.json")
albanian_file_path = os.path.join(script_directory, "Albanian_Strings.json")


if __name__ == "__main__":
    with open(json_file_path, "r") as file:
        data = json.load(file) # Load a json file into `data`

    translated_data = {} # Initialize a dictionary to hold translated JSON

    for key, value in data.items():
        translated_text = translate(data[key], "es")
        translated_data[key] = translated_text # Recall: A non-existent key will add a new key-value pair
        print("Text in English: " + value)
        print("Text in Chinese: " + translated_text)

    with open(spanish_file_path, "w", encoding="utf-8") as file:
        json.dump(translated_data, file, ensure_ascii=False, indent=4)
        print("Translation successful")

# TODO: Find a way to have target translate language more dynamic. Find what determines this.
# TODO: Find a way to connect and make target language, print statement, and file path more dynamic
# TODO: Add more information to function documentation
# TODO: Include exception handling for file manamgement