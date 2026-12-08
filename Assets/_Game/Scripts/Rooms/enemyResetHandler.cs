using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

//File handles reseting enemy positions on both checkpoint and scene loads.
public class enemyResetHandler : MonoBehaviour {
    //Vars
    [SerializeField] private RoomData roomData;
    [SerializeField] private EnemyHealth[] enemies;

    //Connects each placed enemy to a room so deaths can be recorded.
    private void Awake() {
        if (roomData == null || string.IsNullOrWhiteSpace(roomData.roomID) || enemies == null) {
            Debug.LogWarning("Assign RoomData with an ID and placed enemies.");
            return;
        }

        foreach (EnemyHealth enemy in enemies) {
            if (enemy == null) {
                continue;
            }
            if (getEnemyIndex(enemy) < 0) {
                Debug.LogWarning($"No starting pos for '{enemy.name}' in '{roomData.roomID}'.");
                continue;
            }
        
        enemy.RoomReset = this;
        }
    }

    //Records room id and enemy name death to save data.
    internal void RecordDeath(EnemyHealth enemy) {
        if (saveDataHandler.instance != null) {
            saveDataHandler.instance.recordRoomEnemyDeath(roomData.roomID, enemy.name);
        }
    }

    //Finds enemies by name and checks if it has a start pos.
    private int getEnemyIndex(EnemyHealth enemy) {
        int index = roomData.enemyNameList.IndexOf(enemy.name);
        return index >= 0 && index < roomData.enemyLocationList.Count ? index : -1;
    }

    //Applies enemy state thru the current scene or room currently in.
    public static void applyInScene(Scene scene, SaveData data, RoomData onlyRoom = null, bool checkpointReload = false) {
        foreach (enemyResetHandler room in FindObjectsByType<enemyResetHandler>()) {
            if (room.gameObject.scene != scene || room.roomData == null) {
                continue;
            }
            if (onlyRoom != null && room.roomData != onlyRoom) {
                continue;
            }
        
        room.Apply(data, checkpointReload);
        }
    }

    //Applies room defaults for enemies without records, conversly applies one
    //when an dead/alive state exists. living enemies return to start pos.
    private void Apply(SaveData data, bool checkpointReload) {
        if (enemies == null) {
            return;
        }

        SceneData savedRoom = data?.rooms?.Find(room => room != null && room.roomID == roomData.roomID);
        foreach (EnemyHealth enemy in enemies) {
            if (enemy == null) {
                continue;
            }
                
            int index = getEnemyIndex(enemy);
            if (index < 0) {
                continue;
            }

            bool alive = roomData.isEnemyAliveList == null || index >= roomData.isEnemyAliveList.Count || roomData.isEnemyAliveList[index];
            int savedIndex = savedRoom?.enemyNameList?.IndexOf(enemy.name) ?? -1;
            if (savedIndex >= 0 && savedRoom.isEnemyAliveList != null && savedIndex < savedRoom.isEnemyAliveList.Count) {
                alive = savedRoom.isEnemyAliveList[savedIndex];
            }
        
        enemy.applyRoomState(roomData.enemyLocationList[index], alive, checkpointReload);
        }
    }
}