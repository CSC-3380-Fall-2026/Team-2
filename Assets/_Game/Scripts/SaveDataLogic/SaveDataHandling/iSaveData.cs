using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//Implement iSaveData on any class that needs to save or load data.
public interface iSaveData {
    
    void loadData(SaveData data);

    void saveData(ref SaveData data);

}
