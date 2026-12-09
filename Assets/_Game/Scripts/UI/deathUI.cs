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
        "Curiousity got the rat.",
        "Someone here drastically overestimated their skill.",
        "Next time try not to touch the obvious danger.",
        "Maybe you should start a new save and allocate points better.",
        "That looked painful.                 How about you do it again?",
        "The AI is embarrassed for you.",
        "Back to the last checkpoint.                                    Again.",
        "That barely counted as an attempt.",
        "Your hitbox is not that big, you walked into it.",
        "The loading screen lasted longer than you did.",
        "One Hit.                  you are a rat, not a tank.",
        "All whiskers, zero reflexes.",
        "Scurry a little faster next time?",
        "The pi remains unclaimed.",
        "Congrats, You are now a cautionary tail.",
        "Turns out being quantum sized has its downsides.",
        "Maybe you should use that ChickFilA Red membership instead of playing this game?",
        "Don't worry, theres plenty more from where that came from.",
        "No pi, no glory.         Just a tiny chalk outline.",
        "Your ancestors survived the plague for this?"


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
    //Plays a typing sound for characters, but not spaces.
    private IEnumerator Type() {
        deathSplashText.ForceMeshUpdate();
        int charCount = deathSplashText.textInfo.characterCount;
        
        for (int v = 1; v <= charCount; v++) {
            yield return new WaitForSecondsRealtime(typeCharacter);
            deathSplashText.maxVisibleCharacters = v;
            if (!char.IsWhiteSpace(deathSplashText.textInfo.characterInfo[v - 1].character)) {
                audioHandler.Instance?.playdeathType();
            }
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