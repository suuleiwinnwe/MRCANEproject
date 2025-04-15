// GoogleTTSManager.cs
// This script handles Google Cloud Text-to-Speech using service account authentication and plays the audio in Unity.


/*
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Security.Cryptography;

public class GoogleTTSManager : MonoBehaviour
{
    [Header("Path to your Service Account .json")]
    public string serviceAccountPath = "SecureKeys/your-service-account.json";

    private string accessToken;
    private AudioSource audioSource;

    [Serializable]
    private class ServiceAccount
    {
        public string private_key;
        public string client_email;
        public string token_uri;
    }

    private ServiceAccount credentials;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        LoadServiceAccount();
        StartCoroutine(GetAccessToken());
    }

    private void LoadServiceAccount()
    {
        string path = Path.Combine(Application.dataPath, "../" + serviceAccountPath);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            credentials = JsonConvert.DeserializeObject<ServiceAccount>(json);
            Debug.Log("✅ Service account loaded.");
        }
        else
        {
            Debug.LogError("❌ Service account file not found at: " + path);
        }
    }

    private IEnumerator GetAccessToken()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long exp = now + 3600;

        var payload = new
        {
            iss = credentials.client_email,
            scope = "https://www.googleapis.com/auth/cloud-platform",
            aud = credentials.token_uri,
            exp,
            iat = now
        };

        string header = Base64UrlEncode("{\"alg\":\"RS256\",\"typ\":\"JWT\"}");
        string claim = Base64UrlEncode(JsonConvert.SerializeObject(payload));
        string data = $"{header}.{claim}";

        var rsa = RSA.Create();
        string key = credentials.private_key
            .Replace("-----BEGIN PRIVATE KEY-----", "")
            .Replace("-----END PRIVATE KEY-----", "")
            .Replace("\n", "")
            .Replace("\\n", "");

        byte[] privateKeyBytes = Convert.FromBase64String(key);
        rsa.ImportPkcs8PrivateKey(new ReadOnlySpan<byte>(privateKeyBytes), out _);

        byte[] signatureBytes = rsa.SignData(Encoding.UTF8.GetBytes(data), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        string signature = Base64UrlEncode(signatureBytes);
        string jwt = $"{data}.{signature}";

        WWWForm form = new WWWForm();
        form.AddField("grant_type", "urn:ietf:params:oauth:grant-type:jwt-bearer");
        form.AddField("assertion", jwt);

        UnityWebRequest www = UnityWebRequest.Post(credentials.token_uri, form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            var json = JsonConvert.DeserializeObject<Dictionary<string, object>>(www.downloadHandler.text);
            accessToken = json["access_token"].ToString();
            Debug.Log("✅ Access token retrieved.");
        }
        else
        {
            Debug.LogError("❌ Failed to get access token: " + www.error);
        }
    }

    public IEnumerator SynthesizeSpeech(string text, string languageCode = "en-US")
    {
        if (string.IsNullOrEmpty(accessToken))
        {
            Debug.LogError("⚠️ No access token available yet.");
            yield break;
        }

        string url = "https://texttospeech.googleapis.com/v1/text:synthesize";

        var requestData = new
        {
            input = new { text = text },
            voice = new { languageCode = languageCode },
            audioConfig = new { audioEncoding = "MP3" }
        };

        string jsonData = JsonConvert.SerializeObject(requestData);
        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + accessToken);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            var response = JsonConvert.DeserializeObject<Dictionary<string, string>>(request.downloadHandler.text);
            if (response.TryGetValue("audioContent", out string audioBase64))
            {
                byte[] audioBytes = Convert.FromBase64String(audioBase64);
                PlayAudioFromBytes(audioBytes);
            }
        }
        else
        {
            Debug.LogError("❌ TTS request failed: " + request.error);
            Debug.Log(request.downloadHandler.text);
        }
    }

    private void PlayAudioFromBytes(byte[] audioBytes)
    {
        // Create an audio clip from MP3 bytes using NAudio or other decoder if needed (Unity does not natively decode MP3)
        // For now, we can save the file and use an external player or convert to WAV with an external lib if needed.
        string tempPath = Path.Combine(Application.temporaryCachePath, "tts.mp3");
        File.WriteAllBytes(tempPath, audioBytes);
        Debug.Log("🎵 Audio file written to: " + tempPath);
        // You can load and play with an MP3 loader like NAudio for advanced use
    }

    private string Base64UrlEncode(string input)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(input))
                      .TrimEnd('=')
                      .Replace('+', '-')
                      .Replace('/', '_');
    }

    private string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
                      .TrimEnd('=')
                      .Replace('+', '-')
                      .Replace('/', '_');
    }
}
*/