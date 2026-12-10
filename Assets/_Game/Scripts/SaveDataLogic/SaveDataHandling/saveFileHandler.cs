using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
//Current File Path is iirc: 
//"C:\Users\(USERNAMEHERE)\AppData\LocalLow\ZABCU Games\AtomPhaser-unity"

//Handles the loading and saving of data to a file.
public class saveFileHandler {
    
    //Path to the save file.
    private readonly string fullPath;

    //Establishes the information within the fullPath variable.
    public saveFileHandler(string saveFilePath, string saveFileName) {
        fullPath = Path.Combine(saveFilePath, saveFileName);
    }

    //Loads savedata from the save file.
    public SaveData Load() {
        if (!File.Exists(fullPath)) {
            return null;
        }
        try {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(fullPath));
        }
        catch (Exception e) {
            Debug.LogError($"Can't read save file '{fullPath}':{e.Message}");
            return null;
        }
    }

    //Writes savedata to the save file.
    public void Save(SaveData data) {
        trySave(data, true);
    }

    //Writes fresh save data temporarily, then transfers it into 
    //the user's selected save file.
    public bool trySave(SaveData data, bool overwrite) {
        string tempPath = fullPath + "." + Guid.NewGuid().ToString() + ".tmp";
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));

            if (overwrite && File.Exists(fullPath)) {
                File.Replace(tempPath, fullPath, null);
            } 
            else {
                File.Move(tempPath, fullPath);
            }
            return true;
        }
        catch (Exception e) {
            Debug.LogError($"Can't Write to File'{fullPath}':{e.Message}");
            return false;
        }
        
        finally {
            try {
                File.Delete(tempPath);
            }
            catch (Exception e) {
                Debug.LogWarning($"Temp file '{tempPath}' unable to be removed: {e.Message}");
            }
        }
    }

    //Deletes the savefile related to the current handler when requested.
    public bool tryDelete() {
        try {
            File.Delete(fullPath);
            return true;
        }
        catch (Exception e) {
            Debug.LogError($"Couldn't delete requested save file '{fullPath}': {e.Message}");
            return false;
        }  
    }
}