using System.Collections;
using System.Runtime.InteropServices;
using System.Timers;
using TMPro;
using UnityEngine;

//Code that runs the death screen logic.
public class deathUI : MonoBehaviour {
    //Variables
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private TMP_Text deathSplashText;
    private const float typeCharacter = 0.055f;
    private Coroutine typeRoutine;
    internal bool isTyping => isActiveAndEnabled && typeRoutine != null;
    
    //Death messages go inside the string.
    private static readonly string[] deathSplash = {
        "Curiousity got the rat."
        //more go here
    };

    //Shows the deathscreen, and then randomly picks a splash text.
    internal void Show() {
        if (deathPanel == null || deathSplashText == null) {
            return;
        }
    
        hide();
        deathSplashText.text = deathSplash.Length == 0 ? "" : deathSplash[Random.Range(0, deathSplash.Length)];
        deathSplashText.maxVisibleCharacters = 0;
        deathPanel.SetActive(true);
        if (!string.IsNullOrWhiteSpace(deathSplashText.text)) {
            typeRoutine = StartCoroutine(Type());
        }
    }

    //Promptly reveals the message at a standard rate, holds set text format.
    private IEnumerator Type() {
        deathSplashText.ForceMeshUpdate();
        int charCount = deathSplashText.textInfo.characterCount;
        
        for (int v = 1; v <= charCount; v++) {
            yield return new WaitForSecondsRealtime(typeCharacter);
            deathSplashText.maxVisibleCharacters = v;
            audioHandler.Instance?.playdeathType();
        }

        typeRoutine = null;
    }

    // Stops message reveal and then hides the panel after player respawns.
    internal void hide() {
        if (typeRoutine != null) {
            StopCoroutine(typeRoutine);
            typeRoutine = null;
        }
        if (deathPanel != null) {
            deathPanel.SetActive(false);
        }
    }
}