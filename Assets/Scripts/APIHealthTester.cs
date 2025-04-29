using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class APIHealthTester : MonoBehaviour
{
    [SerializeField] private string testApiKey = "YOUR-API-KEY-HERE"; // <-- Paste your key here

    private void Start()
    {
        StartCoroutine(TestGoogleTTSAPI());
    }

    private IEnumerator TestGoogleTTSAPI()
    {
        string url = $"https://texttospeech.googleapis.com/v1/text:synthesize?key={testApiKey}";

        string dummyRequest = "{\"input\":{\"text\":\"Hello World\"},\"voice\":{\"languageCode\":\"en-US\"},\"audioConfig\":{\"audioEncoding\":\"MP3\"}}";

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(dummyRequest);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Google TTS API key is working!");
        }
        else
        {
            Debug.LogError($"❌ API Key Test Failed: {request.error} | Response: {request.downloadHandler.text}");
        }
    }
}
