using System;
using System.Collections;
using UnityEngine;

//Handles death and restores the player to the last checkpoint.
public class deathHandler : MonoBehaviour
{
    [SerializeField, Min(0f)] private float deathDelay = 3f;
    private const float messageDelay = 3f;    
    private bool isHandlingDeath;

    public bool handleDeath(Action onFinished = null, IEnumerator deathAnim = null) {
        if (isHandlingDeath) {
            return false;
        }
        if (saveDataHandler.instance == null) {
            Debug.LogError("Cannot handle death as no save data handler exists. deathHandler.cs", this);
            return false;
        }
        
        isHandlingDeath = true;
        StartCoroutine(loadAfterDeath(onFinished, deathAnim));
        return true;
    }

    private IEnumerator loadAfterDeath(Action onFinished, IEnumerator deathAnim) {
        deathUI screen = FindAnyObjectByType<deathUI>();

        try {
            audioHandler.Instance?.playDeath();
            
            if (deathAnim != null) {
                yield return deathAnim;
            }
            
            float respawn = Time.unscaledTime + deathDelay;
            screen?.Show();
            if(screen != null && screen.isTyping) {
                while (screen != null && screen.isTyping) {
                    yield return null;
                }
                if (screen != null && screen.isActiveAndEnabled) {
                    respawn = Mathf.Max(respawn, Time.unscaledTime + messageDelay);
                }
            }
            
            float remainingDelay = respawn - Time.unscaledTime;
            if (remainingDelay > 0f) {
                yield return new WaitForSecondsRealtime(remainingDelay);
            }
            if (saveDataHandler.instance == null) {
                Debug.LogError("Cannot load as no save data handler exists. deathHandler.cs", this);
            }
            else {
                yield return saveDataHandler.instance.loadFileRoutine();
            }
        }
        finally {
            if (screen != null) {
                screen.hide();
            }
            
            isHandlingDeath = false;
            onFinished?.Invoke();
        }
    }
}