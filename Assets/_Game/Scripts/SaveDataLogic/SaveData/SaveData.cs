using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Save Data, variables that need to be saved are initialized in the
//public class, their values are then set in the public method.
//Additional changes will be needed down the line to deal with diff
//things that need saving, but for now this works fine.

[System.Serializable]
public class SaveData {
    //public int placeholder; <- Create var like this. 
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
        //this.placeholder = 0; <- Assign default here.
        this.sceneData = new SceneData();
    }
}

