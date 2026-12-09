using UnityEngine;

public class SkillTreeOverlay : MonoBehaviour {
    
    //Variables
    public GameObject skillTreePanel;
    
    [Header ("Menu Panels")]
    [SerializeField] private GameObject overviewPanel;
    [SerializeField] private GameObject shieldPanel;
    [SerializeField] private GameObject speedPanel;
    [SerializeField] private GameObject controlPanel;
    [SerializeField] private SkillTreeUI skillTreeUI;

    private Player player;

    //Closes Skill Tree on startup.
    void Start() {
        CloseSkillTree();
    }

    //Method that opens the skill tree if all skill tree objects exist.
    internal bool openSkillTree() {
        player = Player.instance;
        if (player == null || skillTreePanel == null || overviewPanel == null || shieldPanel == null || speedPanel == null || controlPanel == null || skillTreeUI == null) {
            return false;
        }

        player.isSkillTreeOpen = true;
        skillTreePanel.SetActive(true);
        showPanel(overviewPanel);
        return true;
    }

    //Method which closes the skill tree.
    public void CloseSkillTree() {
        if (skillTreePanel != null) {
            skillTreePanel.SetActive(false);
        }
        
        if (player != null) {
            player.isSkillTreeOpen = false;
        }
    }

    //Shows selected panels and refreshes relevant panel info.
    private void showPanel(GameObject panel) {
        overviewPanel.SetActive(panel == overviewPanel);
        shieldPanel.SetActive(panel == shieldPanel);
        speedPanel.SetActive(panel == speedPanel);
        controlPanel.SetActive(panel == controlPanel);
        skillTreeUI.refreshUi();
    }
    
    //Methods which show each specific UI branch.
    public void showShield() => showPanel(shieldPanel);
    public void showSpeed() => showPanel(speedPanel);
    public void showControl() => showPanel(controlPanel);

    //Returns from the tree branch or directly back to the checkpoint menu.
    public void Back() {
        if (skillTreePanel == null || !skillTreePanel.activeSelf) {
            return;
        }

        if (!overviewPanel.activeSelf) {
            showPanel(overviewPanel);
            return;
        }
        
        if (pauseMenu.instance != null) {
            pauseMenu.instance.skillTreeReturn(this);
        }
    }















}