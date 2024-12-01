import requests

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


if __name__ == "__main__":
    translated_text = translate("Hello World!", "en", "es")
    print("Translated Text:", translated_text)
