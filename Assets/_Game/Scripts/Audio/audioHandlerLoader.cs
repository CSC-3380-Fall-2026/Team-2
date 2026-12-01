using UnityEngine;

//This script is used to load the audioHandler prefab.
public static class audioHandlerLoader {
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void loadAudioHandler() {
        if (audioHandler.Instance != null) {
            return;
        }
        
        audioHandler prefab = Resources.Load<GameObject>("audioHandler")?.GetComponent<audioHandler>();
        
        if (prefab == null) {
            Debug.LogError("audioHandler prefab is missing.");
            return;
        }

        Object.Instantiate(prefab.gameObject);
    }
}