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

    public void OnPointerEnter(PointerEventData eventData) {
        if (button.IsInteractable()) {
            audioHandler.Instance?.playHover();
        }
    }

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
