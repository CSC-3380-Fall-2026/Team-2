using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Fields saved to disk. Add a field here and set its default in the constructor.

[System.Serializable]
public class SaveData {
    public string currentRoomId;

    public string checkpointId;
    public string checkpointScene;
    public int difficulty;

    public double skillPoints = 0.0;
    public double xp = 0.0;

    public List<SceneData> rooms = new List<SceneData>();

    //IDs of keys the player has collected (Map 2 key rooms).
    public List<string> collectedKeys = new List<string>();

    public SceneData sceneData;

    public List<int> unlockedSkills = new List<int>();
    
    public SaveData() {
        this.sceneData = new SceneData();
    }
}

