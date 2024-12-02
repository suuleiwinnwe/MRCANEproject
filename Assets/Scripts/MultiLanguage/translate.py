import requests
import json
import os

def translate(text, source_lang, target_lang, api_url="http://localhost:5000/translate"):
    """
    Translate text from source language to target language using LibreTranslate.

    Parameters
    ----------
    text : str
        The text to be translated
    source_lang : str
        The language of the text to be translated.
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
        'source': source_lang,
        'target': target_lang,
        'format': 'text'
    }
    response = requests.post(api_url, data=data)
    return response.json()['translatedText']


script_directory = os.path.dirname(os.path.abspath(__file__)) # Absolute path of current directory
json_file_path = os.path.join(script_directory, 'English_Strings.json') # Joins current directory path with second arg 

if __name__ == "__main__":
    arbituary_arg = "InstructionManager.cs_1" # To be replaced with method from LanguageManager

    with open(json_file_path, "r") as file:
        data = json.load(file)   # Load a json file
        text_to_translate = data[arbituary_arg] # Fetch text from key in JSON file
        translated_text = translate(text_to_translate, "en", "es") # Translate text
        print("Text in English: " + text_to_translate)
        print("Text in Spanish: " + translated_text)