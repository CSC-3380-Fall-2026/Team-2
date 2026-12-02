using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.IO;

//Start Menu Logic.
public class StartMenu : MonoBehaviour {
    //Vars & Constructors
    private const string map1ScenePath = "Assets/Scenes/Actual Rooms/Game.unity";
    private const int slotCount = 3;
    private static readonly string[] difficulties = { "Easy", "Medium", "Hard" };

    [Header("Panels")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject mapSelectorPanel;
    [SerializeField] private GameObject sharedSettingsPanel;
    [SerializeField] private GameObject slotActionsPanel;
    [SerializeField] private GameObject overwritePanel;
    [SerializeField] private GameObject difficultyPanel;
    [SerializeField] private CanvasGroup mapSelectorCanvas;

    [Header("Map #1")]
    [SerializeField] private DefaultSaveData map1Defaults;
    [SerializeField] private TMP_Text[] slotLabels = new TMP_Text[slotCount];
    [SerializeField] private TMP_Text slotDialogTitle;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text status;

    //[Header("Map #2")]
    //Values go here later.

    private int selectedSlot;
    private bool overwrite;
    private bool launch;

    //
    private void Start() {
        showTitle();
    }

    //
    public void showTitle() => showPanel(titlePanel);
    public void openSettings() => showPanel (sharedSettingsPanel);
    public void quit() => Application.Quit();

    //
    public void play() {
        for (int slot = 1; slot <= slotCount; slot++) {
            string fileName = getFileName(slot);
            string detail = "New Game";

            if (saveDataHandler.hasSave(fileName)) {
                SaveData data = readSlot(fileName);
                detail = data == null ? "Save unavailable" : difficulties[data.difficulty];
            }
            
            slotLabels[slot - 1].text = $"Slot {slot}\n{detail}";
        }

        showPanel(mapSelectorPanel);
    }

    //
    public void selectMap1Slot(int slot) {
        if (launch || slot < 1 || slot > slotCount) {
            return;
        }

        selectedSlot = slot;
        overwrite = false;

        if (saveDataHandler.hasSave(getFileName(selectedSlot))) {
            showSlotAction();
        }
        else {
            showPanel(difficultyPanel);
        }
    }

    //
    public void continueGame() {
        if (launch || !tryGetMap1Scene(out int sceneIndex)) {
            return;
        }

        string fileName = getFileName(selectedSlot);
        SaveData data = readSlot(fileName);

        if (data == null) {
            showSlotAction();
            status.text = "This save is unavailable.";
            return;
        }

        launchMap(sceneIndex, fileName, data, true);
    }

    public void askOverwrite() => showPanel(overwritePanel);
    public void cancelOverwrite() => showSlotAction();

    //
    public void confirmOverwrite() {
        overwrite = true;
        showPanel(difficultyPanel);
    }

    //
    public void backDifficulty() {
        bool backFromSlot = overwrite;
        overwrite = false;

        if (backFromSlot) {
            showSlotAction();
        }
        else {
            play();
        }        
    }

    //
    public void chooseDifficulty(int difficulty) {
        if (launch || difficulty < 0 || difficulty >= difficulties.Length || !tryGetMap1Scene(out int sceneIndex)) {
            return;
        }

        string fileName = getFileName(selectedSlot);
        SaveData data = saveDataHandler.createNewSave(map1Defaults, difficulty);

        if (!openFile(fileName).trySave(data, overwrite)) {
            status.text = "Could not write in this save slot.";
            return;
        }
        
        launchMap(sceneIndex, fileName, data, false);
    }

    //
    private void showSlotAction() {
        string fileName = getFileName(selectedSlot);
        slotDialogTitle.text = $"Map 1 - Slot {selectedSlot}";
        continueButton.interactable = readSlot(fileName) != null;
        showPanel(slotActionsPanel);
    }

    //
    private void showPanel(GameObject panel) {
        bool showMap = panel != titlePanel && panel != sharedSettingsPanel;
        titlePanel.SetActive(panel == titlePanel);
        mapSelectorCanvas.interactable = panel == mapSelectorPanel;
        mapSelectorCanvas.blocksRaycasts = panel == mapSelectorPanel;
        mapSelectorPanel.SetActive(showMap);
        sharedSettingsPanel.SetActive(panel == sharedSettingsPanel);
        slotActionsPanel.SetActive(panel == slotActionsPanel);
        overwritePanel.SetActive(panel == overwritePanel);
        difficultyPanel.SetActive(panel == difficultyPanel);
        status.text = "";
        EventSystem events = EventSystem.current;

        if (events == null) {
            return;
        }

        events.SetSelectedGameObject(null);
        foreach (Button button in panel.GetComponentsInChildren<Button>()) {
            if (button.IsInteractable()) {
                events.SetSelectedGameObject(button.gameObject);
                break;
            }
        }
    }

    //
    private bool tryGetMap1Scene(out int sceneIndex) {
        sceneIndex = SceneUtility.GetBuildIndexByScenePath(map1ScenePath);

        if (sceneIndex >= 0 && Application.CanStreamedLevelBeLoaded(sceneIndex)) {
            return true;
        }

        status.text = "Map 1 is not defined/found in the scene list.";
        return false;
    }

    //
    private void launchMap(int sceneIndex, string fileName, SaveData data, bool restoreCheckpoint) {
        launch = true;
        saveDataHandler.prepareSlotLaunch(fileName, data, restoreCheckpoint);

        try {
            SceneManager.LoadSceneAsync(sceneIndex);
        }
        catch (Exception e) {
            saveDataHandler.clearSlotLaunch();
            launch = false;
            showSlotAction();
            status.text = "Unable to load Map 1.";
            Debug.LogException(e, this);
        }
    }

    //
    private static string getFileName(int slot) {
        return $"map1-slot{slot}.json";
    }

    //
    private static saveFileHandler openFile(string fileName) {
        return new saveFileHandler(Application.persistentDataPath, fileName);
    }

    //
    private static SaveData readSlot (string fileName) {
        SaveData data = openFile(fileName).Load();
        if (data == null || data.sceneData == null || data.difficulty < 0 || data.difficulty >= difficulties.Length) {
            return null;
        }
        
        bool hasCheckpointId = !string.IsNullOrWhiteSpace(data.checkpointId);
        bool hasCheckpointScene = !string.IsNullOrWhiteSpace(data.checkpointScene);

        if (hasCheckpointId != hasCheckpointScene || (hasCheckpointScene && SceneUtility.GetBuildIndexByScenePath(data.checkpointScene) < 0 )) {
            return null;
        }

        return data;
    }
}