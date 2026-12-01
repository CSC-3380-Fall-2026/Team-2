using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//Handles sound effects for UI Buttons.
[DisallowMultipleComponent]
[RequireComponent(typeof(Button))]
public class menuButtonSFX : MonoBehaviour, IPointerEnterHandler {
    private Button button;
    
    //Finds buttons and adds a relevant listener to it.
    private void Awake() {
        button = GetComponent<Button>();
        button.onClick.AddListener(playClick);
    }

    //Plays the hover sound effect when the mouse 
    //"hovers" over the button.
    public void OnPointerEnter(PointerEventData eventData) {
        if (button.IsInteractable()) {
            audioHandler.Instance?.playHover();
        }
    }

    //Plays click sound effect when the button is clicked.
    private void playClick() {
        audioHandler.Instance?.playClick();
    }

    //Removes listener script when its related component is destroyed.
    private void OnDestroy() {
        if(button != null) {
            button.onClick.RemoveListener(playClick);
        }
    }
}
