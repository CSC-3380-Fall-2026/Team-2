using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

//Pause Menu System
public class pauseMenu : MonoBehaviour {
    
    //Variables related to functions associated with the pause menu system.
    [Header("Pause Vars")]
    internal static pauseMenu instance { get; private set; }
    public static bool isPaused => instance != null && (instance.paused || instance.returningToMenu);
    private bool paused;
    private bool returningToMenu;
    private float prevTimeScale;
    private bool prevAudioPause;
    private bool prevCursorVisibility;
    private CursorLockMode prevCursorLock;

    [Header("Pause Menu Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Scene Vars")]
    [SerializeField] private string mainMenuScene = "Start Menu";
    [SerializeField] private string[] nonGameplayScenes = {"Start Menu"};
    
    [Header("Checkpoint Menu")]
    [SerializeField] private GameObject checkpointPanel;
    [SerializeField] private TMP_Text checkpointStatus;
    private bool checkpointOpen;
    private checkpointIdent activeCheckpoint;
    private SkillTreeOverlay skillTree;

    [Header("Victory Menu")]
    [SerializeField] private GameObject vicPanel;
    [SerializeField] private TMP_Text vicStatus;
    private bool vicOpen => vicPanel != null && vicPanel.activeSelf;

    //Preps the pause menu system for general use, includes error checks before init.
    private void Awake() {
        if (instance != null && instance != this) {
            Debug.LogError("Multiple pauseMenu instances found. pauseMenu.cs");
            Destroy(gameObject);
            return;
        }
        if (!isntGameplayScene(gameObject.scene)) {
            Debug.LogError("pauseMenu instance in non-gameplay scene destroyed. pauseMenu.cs");
            Destroy(gameObject);
            return;
        }
        if (pausePanel == null || settingsPanel == null) {
            Debug.LogError("Menu Panels not assigned. pauseMenu.cs");
            Destroy(gameObject);
            return;
        }

        instance = this;
        hidePanels();
        DontDestroyOnLoad(gameObject);
    }

    //Starts listening for scene changes to determine if the pause menu is needed.
    private void OnEnable() {
        if (instance == this) {
            SceneManager.sceneLoaded += onSceneLoaded;
        }
    } 

    //Stops listening for scene changes and restores gameplay if pauseed.
    private void OnDisable() {
        if (instance != this) {
            return;
        }
        
        SceneManager.sceneLoaded -= onSceneLoaded;
        restoreGameplay();
        hidePanels();
    }
    
    //Handles exiting the pause menu's with key presses, ESC closes the menu.
    private void Update() {
        if (instance != this || returningToMenu || vicOpen || (Player.instance != null && Player.instance.isDead)) {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) {
            return;
        }
        if (checkpointOpen) {
            if (skillTree != null) {
                skillTree.Back();
            }
            else {
                saveCheckpointResume();
            }

            return;
        }

        if (!paused) {
            Pause();
        }
        else if (settingsPanel.activeSelf) {
            closeSettings();
        }
        else {
            Resume();
        }
    }

    //Main method for pausing the game, calls the actions method if checks are met.
    public void Pause() {
        if (instance != this || paused || returningToMenu) {
            return;
        }

        pauseGameplay();
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    //Action method that freezes gaemplay and allows player to move cursor.
    private void pauseGameplay() {
        prevTimeScale = Time.timeScale;
        prevAudioPause = AudioListener.pause;
        prevCursorVisibility = Cursor.visible;
        prevCursorLock = Cursor.lockState;
        paused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    //Main method for resuming the game, hides the pause menu and unfreezes gameplay.
    public void Resume() {
        if (instance != this || !paused || returningToMenu || vicOpen) {
            return;
        }

        hidePanels();
        restoreGameplay();

    }

    //Main method for opening the settings panel while the game is paused.
    public void openSettings() {
        if (instance != this || !paused || returningToMenu) {
            return;
        }
        
        pausePanel.SetActive(false); 
        settingsPanel.SetActive(true);
    }

    //Main method for closing the settings panel and returning to the pause menu.
    public void closeSettings() {
        if (instance != this || !paused || returningToMenu) {
            return;
        }
    
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true); 
    }

    //Locates selected checkpoint and opens the checkpoint panel/
    internal void openCheckpoint(checkpointIdent checkpoint) {
        if (paused || returningToMenu || checkpoint == null) {
            return;
        }
        if (checkpointPanel == null || checkpointStatus == null) {
            Debug.LogError("Assign the Panel and Status field son.");
            return;
        }

        activeCheckpoint = checkpoint;
        checkpointOpen = true;
        checkpointStatus.text = "";
        pauseGameplay();
        checkpointPanel.SetActive(true);
        audioHandler.Instance?.playCheckpointOpen();
    }

    //Checks if it can save, throws an error if it can't save, otherwise saves.
    private bool saveOpenCheckpoint() {
        saveDataHandler save = saveDataHandler.instance;
        if (save == null || !save.saveCheckpoint(activeCheckpoint)) {
            checkpointStatus.text = "Couldn't save, try again.";
            return false;
        }

        return true;
    }

    //Functions calls the resume function upon above being true.
    public void saveCheckpointResume() {
        if (checkpointOpen && skillTree == null && saveOpenCheckpoint()) {
                audioHandler.Instance?.playCheckpointClose();
                Resume();
        }
    }

    //Opens the existing skill tree, also maintains the checkpoint menu state.
    public void openSkillTree() {
        if (!checkpointOpen || skillTree != null) {
            return;
        }

        SkillTreeOverlay overlay = FindAnyObjectByType<SkillTreeOverlay>();
        if (overlay == null || !overlay.openSkillTree()) {
            checkpointStatus.text = "Skill Tree Unavailable.";
            return;
        }

    skillTree = overlay;
    checkpointPanel.SetActive(false);
    }

    //Returns to checkpoint panel when called.
    internal void skillTreeReturn(SkillTreeOverlay overlay) {
        if (!checkpointOpen || skillTree == null || skillTree != overlay) {
            return;
        }

        skillTree.CloseSkillTree();
        skillTree = null;
        checkpointPanel.SetActive(true);
    }
    

    //Method handles returning to the main menu scene "start menu" from whatever gameplay scene
    //the player is currently in, and cleans up gameplay objects to prevent duplicates.
    public void returnToMenu() {
        if (instance != this || !paused || returningToMenu || vicOpen) {
            return;
        }
        if (!Application.CanStreamedLevelBeLoaded(mainMenuScene)) {
            return;
        }
        if (checkpointOpen && !saveOpenCheckpoint()) {
            return;
        }

        loadMainMenu();
    }

    //Freezes gameplay and opens the win screen
    //when the player collects the pi.
    internal bool tryWin() {
        saveDataHandler save = saveDataHandler.instance;
        if (instance != this || paused || returningToMenu || vicPanel == null || save == null || save.isLoading) {
            return false;
        }

        hidePanels();
        if(vicStatus != null) {
            vicStatus.text = "";
        }
        pauseGameplay();
        vicPanel.SetActive(true);
        return true;
    }

    //Deletes the completed runs save before returning to the main menu.
    public void returnAfterWin() {
        if (instance != this || returningToMenu || !vicOpen) {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(mainMenuScene)) {
            if (vicStatus != null) {
                vicStatus.text = "Main Menu can not be found.";
                }
            return;
            }

        saveDataHandler save = saveDataHandler.instance;
            if (save == null || !save.tryDeleteActive()) {
                if (vicStatus != null) {
                vicStatus.text = "Couldn't delete the current save. Try again.";
                }
            return;
            }

        loadMainMenu();
    }

    //Clears all gameplay objects in scope and then returns
    //to the main menu.
    private void loadMainMenu() {
        returningToMenu = true;
        hidePanels();
        restoreGameplay();
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        removeGameplayObjects();
        SceneManager.LoadScene(mainMenuScene);
    }


    //Method reacts to the currently loaded scene, determines what scene is loaded and whether
    //to resume gameplay or destroy the pause menu instance.
    private void onSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (mode == LoadSceneMode.Additive) {
            return;
        }
        if (isntGameplayScene(scene)) {
            Resume();
            return;
        }

        hidePanels();
        restoreGameplay();
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Destroy(gameObject);
    }

    //Restores all gameplay functions to their normal playing states.
    private void restoreGameplay() {
        if (!paused) {
            return;
        }
        Time.timeScale = prevTimeScale;
        AudioListener.pause = prevAudioPause;
        Cursor.lockState = prevCursorLock;
        Cursor.visible = prevCursorVisibility;
        paused = false;
    }

    //Hides all active menu panels when resuming current gameplay.
    private void hidePanels() {
        if (pausePanel != null) {
            pausePanel.SetActive(false);
        }
        if (settingsPanel != null) {
            settingsPanel.SetActive(false);
        }
        if (skillTree != null) {
            skillTree.CloseSkillTree();
            skillTree = null;
        }
        if (checkpointPanel != null) {
            checkpointPanel.SetActive(false);
        }
        if (vicPanel != null) {
            vicPanel.SetActive(false);
        }

        checkpointOpen = false;
        activeCheckpoint = null;
    }

    //Function determines whether the loaded scene isn't 
    //a gameplay scene related to the serialized string array.
    public bool isntGameplayScene(Scene scene) {
        if(!scene.IsValid()) {
            return false;
        }
        
        foreach (string sceneName in nonGameplayScenes) {
            if (scene.name == sceneName) {
                return false;
            }
        }
        
        return true;
    }

    //Destroys all persistant gameplay objects that are currently in scene.
    private void removeGameplayObjects() {
        Player player = FindAnyObjectByType<Player>(FindObjectsInactive.Include);
        if (player != null) {
            GameObject playerRoot = player.playerObject != null ? player.playerObject : player.gameObject;
            playerRoot.SetActive(false);
            Destroy(playerRoot);
        }

        SkillTree skilltree = FindAnyObjectByType<SkillTree>(FindObjectsInactive.Include);
        if (skilltree != null) {
            skilltree.gameObject.SetActive(false);
            Destroy(skilltree.gameObject);
        }
    }

    //Method called to clean up the pause menu object when it is destroyed.
    private void OnDestroy() {
        if (instance != this) {
            return;
        }

        SceneManager.sceneLoaded -= onSceneLoaded;
        restoreGameplay();
        instance = null;
    }

}