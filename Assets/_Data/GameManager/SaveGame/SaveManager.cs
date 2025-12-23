using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class SaveManager
{
    private static readonly string folderPath = Path.Combine(Application.persistentDataPath, "SaveData");

    public static void Saves(object data, string fileName)
    {
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string path = Path.Combine(folderPath, fileName + ".json");
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log("Saved to" + path);
    }

    public static T Loads<T>(string fileName) where T : new()
    {
        string path = Path.Combine(folderPath, fileName + ".json");
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }
        else
        {
            Debug.LogWarning("File " + fileName + ".json not found, returning new data.");
            return new T();
        }
    }


    public static void ResetSaveData(string fileName)
    {
        string path = Path.Combine(folderPath, fileName + ".json");
        if (!File.Exists(path)) return;
        File.Delete(path);
    }
  
}
