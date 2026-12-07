using UnityEngine;
using UnityEngine.InputSystem;

public class SkillTreeOverlay : MonoBehaviour
{
    public GameObject skillTreePanel;

    private Player player;

    void Start()
    {
        player = Player.instance;

        skillTreePanel.SetActive(false);
    }

    void Update()
    {
        if (pauseMenu.isPaused) {
            return;
        }
       
        if (Keyboard.current != null &&
            Keyboard.current.mKey.wasPressedThisFrame)
        {
            ToggleSkillTree();
        }
    }

    public void ToggleSkillTree()
    {
        bool isOpen = !skillTreePanel.activeSelf;

        skillTreePanel.SetActive(isOpen);

        if (player != null)
        {
            player.isSkillTreeOpen = isOpen;
        }
    }

    internal bool openSkillTree() {
        if (skillTreePanel == null) {
            return false;
        }

        player = Player.instance;
        if (!skillTreePanel.activeSelf) {
            ToggleSkillTree();
        }

        return true;
    }

    public void CloseSkillTree()
    {
        skillTreePanel.SetActive(false);

        if (player != null)
        {
            player.isSkillTreeOpen = false;
        }
    }
}