using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Text.RegularExpressions;
using System.IO;

//Save Data Handler, manages all the logic that relating to save files currently.
public class saveDataHandler : MonoBehaviour {

    [SerializeField] private string saveName;
    [SerializeField] private DefaultSaveData defaultSaveData;   

    //From SaveData.cs Script
    private SaveData saveData;
    private List<iSaveData> SaveDataObjects;
    private SceneData sceneData;

    //Creates a new instance of the saveFileHandler class, which is used to load and save data to a file.
    private saveFileHandler saveHandler;
    public static saveDataHandler instance { get; private set; }
    public bool isLoading {get; private set;}

    //Set when the next checkpoint restore must reload the scene even if it is already open (e.g. a carried key was lost).
    private bool forceSceneReload;
    
    //Holds the save slot until the game loads.
    private static (string fileName, SaveData data, bool restoreCheckpoint, string startPath, string startMarker, DefaultSaveData defaults)? pendingSlot;
    
    //Default checkpoint start variables.
    private const string startM1Path = "Assets/Scenes/Actual Rooms/Game.unity";
    private string activeStartPath = startM1Path;
    private string activeStartMarker = checkpointIdent.Start;
    private DefaultSaveData activeDefault;

    //Passes the seleceted file, and its relevant data to the gameplay handler.
    public static void prepareSlotLaunch(string fileName, SaveData data, bool restoreCheckpoint, string startPath, string startMarker, DefaultSaveData defaults) {
        pendingSlot = (fileName, data, restoreCheckpoint, startPath, startMarker, defaults);
    }

    //Clears the pending slot when requested.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void clearSlotLaunch() {
        pendingSlot = null;
    }

    //Builds the path to the save file inside unity.
    public static string savePath(string fileName) {
        return System.IO.Path.Combine(Application.persistentDataPath, fileName);
    }

    //Checks if a savefile exists for a given slot.
    public static bool hasSave(string fileName) {
        return !string.IsNullOrEmpty(fileName) && System.IO.File.Exists(savePath(fileName));
    }

    //Deletes a save file for a given slot.
    public static void deleteSave(string fileName) {
        if (hasSave(fileName)) {
            System.IO.File.Delete(savePath(fileName));
        }
        if (instance != null) {
            instance.newSave();
        }
    }

    //Initializes the save manager, checks for duplicates to destroy.
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (pendingSlot.HasValue) {
            return;
        }

        string fileName = string.IsNullOrWhiteSpace(saveName) ? "devSave1" : saveName;
        saveHandler = new saveFileHandler(Application.persistentDataPath, fileName);
        saveData = saveHandler.Load() ?? createNewSave(defaultSaveData, 1);
    }
    
    //Listens for scene loads, to properly manage save manager.
    private void OnEnable() {
        if (instance == this)
            SceneManager.sceneLoaded += onSceneLoaded;
    }

    //opposite of the above, stops listening.
    private void OnDisable() {
        SceneManager.sceneLoaded -= onSceneLoaded;
    }

    //Clears shared instances of save managers.
    private void OnDestroy() {
        if (instance == this)
            instance = null;
    }

    //Switches to the selected slot, and then loads data.
    private void onSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (isLoading || mode == LoadSceneMode.Additive || scene.name == "Start Menu") {
            return;
        }        
    
        if (pendingSlot.HasValue) {
            var slot = pendingSlot.Value;
            clearSlotLaunch();

            saveHandler = new saveFileHandler(Application.persistentDataPath, slot.fileName);
            saveData = slot.data;
            activeStartPath = slot.startPath;
            activeStartMarker = slot.startMarker;
            activeDefault = slot.defaults;

            if (slot.restoreCheckpoint && !string.IsNullOrWhiteSpace(saveData.checkpointId) && !string.IsNullOrWhiteSpace(saveData.checkpointScene)) {
                StartCoroutine(restoreCheckpoint(saveData));
                return;
            }
        }
        
        applySceneData();
        enemyResetHandler.applyInScene(scene, saveData);
    }

    //Pushes saved data into current objects in the scene.
    private void applySceneData() {
        foreach (iSaveData saveDataObject in findSaveDataObjects()) {
            saveDataObject.loadData(saveData);
        }

        if(Player.instance != null)
        {
            Player.instance.skillPoints = saveData.skillPoints;
            Player.instance.xp = saveData.xp;

            //each difficulty has seperate xp multiplier 
         switch (saveData.difficulty) {
            case 0:
                Player.instance.xpMultiplier = 1.50;
                break;
            case 1:
                Player.instance.xpMultiplier = 1.0;
                break;
            case 2:
                Player.instance.xpMultiplier = 0.50;
                break;
        }
        }
    }

    //Collects the states of current objects, pushes them into save data.
    private void captureSceneState() {
        foreach (iSaveData saveDataObject in findSaveDataObjects()) {
            saveDataObject.saveData(ref saveData);
        }

        if (Player.instance != null)
        {
            saveData.skillPoints = Player.instance.skillPoints;
            saveData.xp = Player.instance.xp;
        }
    }

    //Calls for the creation of a new save file, defaults to Medium.
    public void newSave() {
        saveData = createNewSave(defaultSaveData, 1);
    }

    //Creates a save file with the player's selected difficulty.
    public static SaveData createNewSave(DefaultSaveData temp, int difficulty) {
        SaveData data = new SaveData { difficulty = difficulty };
        if (temp != null) {
            data.sceneData = JsonUtility.FromJson<SceneData>(JsonUtility.ToJson(temp.sceneData));
        }

        return data;
    }

    //Calls for the save file to be loaded. if one doesn't exist, it will call "newSave()" to make a file.
    public void loadFile()
    {
        StartCoroutine(loadFileRoutine());
    }
    
    //Deletes the selected save slot when requested.
    internal bool tryDeleteActive() {
        return !isLoading && saveHandler != null && saveHandler.tryDelete();
    }

    //Saves the current data to the file, reports whether it was written.
    public bool saveFile() {
        if (isLoading || saveHandler == null || saveData == null) {
            return false;
        }
        
        //Cannot save on hard difficulty
        if(saveData.difficulty == 2)
        {
            return false;
        }

        captureSceneState();
        return saveHandler.trySave(saveData, true);
    }

    //Captures state before loading next scene.
    public void changeScene(string sceneName) {
        if (isLoading) {
            return;
        }
        
        captureSceneState();
        SceneManager.LoadScene(sceneName);
    }

    //Debug method for saving and loading data manually pre-checkpoints.
    //MUST BE HOLDING CTRL, O = Save, L = Load
    private void Update() {
        if (instance != this || SceneManager.GetActiveScene().name == "Start Menu" || pauseMenu.isPaused) {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.ctrlKey.isPressed) {
            return;
        }
        if (keyboard.oKey.wasPressedThisFrame) {
            Debug.Log("Debug Save Called.");
            saveFile();
        }
        else if (keyboard.lKey.wasPressedThisFrame) {
            Debug.Log("Debug Load Called.");
            loadFile();
        }
    }

    //Selects a checkpoint and writes the checkpoint to the save file.
    //if the write fails, keep the previous data saved.
    public bool saveCheckpoint(checkpointIdent checkpoint) {
        if (isLoading || checkpoint == null || saveData == null) {
            return false;
        }

        if (!checkpoint.isConfigured()) {
            Debug.LogError("Checkpoint missing information. SaveDataHandler.cs", checkpoint);
            return false;
        } 

        string scenePath = checkpoint.gameObject.scene.path;

        if (string.IsNullOrEmpty(scenePath) || !Application.CanStreamedLevelBeLoaded(scenePath)) {
            Debug.LogError("Checkpoint scene must be saved. SaveDataHandler.cs", checkpoint);
            return false;
        }

        string prevId = saveData.checkpointId;
        string prevScene = saveData.checkpointScene;
        saveData.checkpointId = checkpoint.checkpointId;
        saveData.checkpointScene = scenePath;
        if (saveFile()) {
            Debug.Log("Save Called.");
            return true;
        }

        saveData.checkpointId = prevId;
        saveData.checkpointScene = prevScene;
        return false;
    }

    //Makes the next checkpoint restore reload its scene from scratch, so every puzzle in it resets.
    public void reloadSceneOnNextRestore() {
        forceSceneReload = true;
    }

    //Starts the routine for loading the save file when requested.
    public IEnumerator loadFileRoutine() {
        return restoreCheckpoint(null);
    }    
        
    //Restores the player at the correct checkpoint in the loaded save.
    private IEnumerator restoreCheckpoint(SaveData loadedData) {
        if (isLoading) {
            while (isLoading) { 
                yield return null;
            }
            yield break;        
        }

        isLoading = true;
        Player player = null;
        bool restorePhysics = false;
        bool prevSimulated = false;
        bool reloadScene = false;

        try {
            //Used up by this restore whether or not it gets to the scene load.
            reloadScene = forceSceneReload;
            forceSceneReload = false;

            loadedData ??= saveHandler.Load();
            loadedData ??= createNewSave(activeDefault ?? defaultSaveData, saveData?.difficulty ?? 1);

            bool hasCheckpoint = !string.IsNullOrWhiteSpace(loadedData.checkpointId) && !string.IsNullOrWhiteSpace(loadedData.checkpointScene);
            string destinationScene = hasCheckpoint ? loadedData.checkpointScene : activeStartPath;
            string destinationId = hasCheckpoint ? loadedData.checkpointId : activeStartMarker;
            
            if (!Application.CanStreamedLevelBeLoaded(destinationScene)) {
                Debug.LogError("Checkpoint Scene Unavailable: " + destinationScene);
                yield break;
            }

            player = FindAnyObjectByType<Player>();
            if (player == null || player.rb == null) {
                Debug.LogError("Can't Respawn, Missing Player or RigidBody.");
                yield break; 
            }

            prevSimulated = player.rb.simulated;
            restorePhysics = true;
            player.rb.linearVelocity = Vector2.zero;
            player.rb.angularVelocity = 0f;
            player.rb.simulated = false;
            saveData = loadedData;

            if (reloadScene || SceneManager.GetActiveScene().path != destinationScene) {
                AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(destinationScene, LoadSceneMode.Single);
                yield return sceneLoad;
            }

            yield return null;
            checkpointIdent checkpoint = findSavedCheckpoint(destinationId, destinationScene);
            if (checkpoint == null) {
                Debug.LogError("Saved Checkpoint missing or duplicated: " + destinationId);
                yield break;
            }

            if (!checkpoint.isConfigured()) {
                Debug.LogError("Saved Checkpoint Missing Spawn or Room References.", checkpoint);
                yield break;
            }

            applySceneData();
            enemyResetHandler.applyInScene(checkpoint.gameObject.scene, saveData, checkpointReload: true);
            SummonerEnemyAI.resetSummonScene(checkpoint.gameObject.scene);
            FallingFloor.ResetInScene(checkpoint.gameObject.scene);
            checkpoint.respawn(player);
        }
        finally {
            if (restorePhysics && player != null && player.rb != null) {
                player.rb.simulated = prevSimulated;
            }

            isLoading = false;
        }
    }
    
    //Finds the active checkpoint that matches the savefile, returns null if it can't.
    private checkpointIdent findSavedCheckpoint(string checkpointId, string scenePath) {
        checkpointIdent match = null;
        checkpointIdent[] checkpoints = FindObjectsByType<checkpointIdent>();

        foreach (checkpointIdent checkpoint in checkpoints) {
            if (!checkpoint.isActiveAndEnabled || checkpoint.gameObject.scene.path != scenePath || checkpoint.checkpointId != checkpointId) {
                continue;
            }

            if (match != null) {
                Debug.LogError("Duplicate ID in the Scene: " + checkpointId, checkpoint);
                return null;
            }

            match = checkpoint;    
        }

        return match;
    }

    //The save flow writes a record of enemy deaths to the savefile.
    internal void recordRoomEnemyDeath(string roomId, string enemyName) {
        if (saveData == null || isLoading) {
            return;
        }

        saveData.rooms ??= new List<SceneData>();
        SceneData room = saveData.rooms.Find(entry => entry != null && entry.roomID == roomId);
        if (room == null) {
            room = new SceneData { roomID = roomId };
            saveData.rooms.Add(room);
        }

        room.enemyNameList ??= new List<string>();
        room.isEnemyAliveList ??= new List<bool>();
        room.isEnemyAbleRespawnList ??= new List<bool>();

        int index = room.enemyNameList.IndexOf(enemyName);
        if (index < 0) {
            index = room.enemyNameList.Count;
            room.enemyNameList.Add(enemyName);
        }

        while (room.isEnemyAliveList.Count <= index) {
            room.isEnemyAliveList.Add(true);
        }

        while (room.isEnemyAbleRespawnList.Count <= index) {
            room.isEnemyAbleRespawnList.Add(true);
        }

        room.isEnemyAliveList[index] = false;
        room.isEnemyAbleRespawnList[index] = false;
    }

    //Writes XP, skill points and unlocked skills into the current run's data as soon as they change (like
    //enemy deaths above). Scene loads re-apply this data, so without this they rolled back to the last save.
    //Dying still restores the last saved file, so progress since the last checkpoint is lost along with the kills.
    internal void recordPlayerProgress() {
        if (saveData == null || isLoading || Player.instance == null) {
            return;
        }

        saveData.skillPoints = Player.instance.skillPoints;
        saveData.xp = Player.instance.xp;

        SkillTree skillTree = FindAnyObjectByType<SkillTree>();
        if (skillTree != null) {
            skillTree.saveData(ref saveData);
        }
    }

    //Uses current run's enemy state when player enters new room inside
    //the same scene, checkpoints restore state thru restoreCheckpoint().
    internal void applyEnemyRoom(Scene scene, RoomData room) {
        if (!isLoading) {
            enemyResetHandler.applyInScene(scene, saveData, room);
        }
    }

    //fixed line to a non depreciated version.
    private List<iSaveData> findSaveDataObjects() {
        return FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include).OfType<iSaveData>().ToList(); 
    }
}