using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;

//Handles loading the pauseMenu prefab into scenes.
public class pauseMenuLoader {
    private static GameObject pauseMenu;

    //Finds the pauseMenu prefab and checks the starting scene.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] 
    private static void Initialize() {
        SceneManager.sceneLoaded -= onSceneLoaded;
        pauseMenu = Resources.Load<GameObject>("pauseMenu");
        if (pauseMenu == null) {
            Debug.LogError("pauseMenu prefab not found, add prefab into assets. pauseMenuLoader.cs");
            return;
        }

        SceneManager.sceneLoaded += onSceneLoaded;
        ensurePauseMenu(SceneManager.GetActiveScene());
    }

    //Additive loads are ignored.
    private static void onSceneLoaded(Scene scene, LoadSceneMode mode) {
        if (mode == LoadSceneMode.Additive) {
            return;
        }

        ensurePauseMenu(scene);
    }

    //Creates the pause menu in the gameplay scenes listed in the array.
    private static void ensurePauseMenu(Scene scene) {
        pauseMenu scenes = pauseMenu.GetComponent<pauseMenu>();
        if (!scenes.isntGameplayScene(scene)) {
            return;
        }

        ensureEventSystem();
        if (Object.FindAnyObjectByType<pauseMenu>() != null) {
            return;
        }

        Object.Instantiate(pauseMenu);
    }

    //Loads eventsystem if no event system is found.
    private static void ensureEventSystem() {
        if (EventSystem.current != null) {
            return;
        }
        
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }


}