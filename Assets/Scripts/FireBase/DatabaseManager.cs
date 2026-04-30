using Firebase.Database;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

public class DatabaseManager : MonoBehaviour
{
    public TMP_InputField Name;
    public TMP_InputField ID;
    private string userID;
    private DatabaseReference databaseReference;

    public TMP_InputField nameSearchInput;

    public TMP_Text nameLoadedText;
    public TMP_Text idLoadedText;

    void Start()
    {
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
    }

    public void SaveUser()
    {
        userID = ID.text;
        int idInt = int.Parse(userID);
        User user = new User(Name.text, idInt);
        string json = JsonUtility.ToJson(user);
        databaseReference.Child("users").Child(userID).SetRawJsonValueAsync(json);
        Debug.Log("User saved: " + json);
    }

    public void QueryUser()
    {
        StartCoroutine(GetUser(nameSearchInput.text));
    }

    IEnumerator GetUser(string searchName)
    {
        var task = databaseReference.Child("users").GetValueAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
        {
            Debug.LogError("Query failed: " + task.Exception);
            yield break;
        }

        DataSnapshot snapshot = task.Result;
        foreach (DataSnapshot child in snapshot.Children)
        {
            string name = child.Child("name").Value.ToString();
            if (name == searchName)
            {
                nameLoadedText.text = "Name: " + name;
                idLoadedText.text = "ID: " + child.Child("id").Value.ToString();
                yield break;
            }
        }

        nameLoadedText.text = "Name: Not found";
        idLoadedText.text = "ID: -";
    }
}
