
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SkillTreeUI : MonoBehaviour
{
    public SkillTree skillTree;
    public TMP_Text skillPointsText;
    public Button[] skillButtons;
    public TMP_Text[] skillButtonText;

    public Player player;
    public TMP_Text[] skillDescText;
    
    //Refreshes the points balance, descriptions, and buttons.
    public void refreshUi() {
        if (skillTree == null) {
            skillTree = FindAnyObjectByType<SkillTree>();
        }
        if (skillTree == null) {
            Debug.LogError("Skill Tree not found");
            return;
        }

        player = skillTree.player;
        UpdateSkillPointsUI();
        for (int i = 0; i < skillTree.skills.Count; i++) {
            Skill skill = skillTree.skills[i];
            ShowSkillDesc(i);
            if (skillButtons != null && i < skillButtons.Length && skillButtons[i] != null) {
                skillButtons[i].interactable = player != null && !skill.isUnlocked && player.skillPoints >= skill.skillCost && skillTree.meetsPrereq(i);
            }
            if (skillButtonText != null && i < skillButtonText.Length && skillButtonText[i] != null) {
                skillButtonText[i].text = skill.isUnlocked ? "Unlocked" : "Unlock";
            }
        }
    }

    private float baseFontSize = -1f;

    //Shows points plus progress to the next one, e.g. "Skill Points: 2  XP 40/100".
    //Auto-sizes on one line so the longer text stays inside the existing box.
    public void UpdateSkillPointsUI()
    {
        if (player != null && skillPointsText != null)
        {
            if (baseFontSize < 0f)
            {
                baseFontSize = skillPointsText.fontSize;
                skillPointsText.enableAutoSizing = true;
                skillPointsText.fontSizeMax = baseFontSize;
                skillPointsText.textWrappingMode = TextWrappingModes.NoWrap;
            }

            int xpPerPoint = Mathf.Max(1, CombatSettings.Instance.xpPerSkillPoint);
            int xpShown = Mathf.FloorToInt((float)player.xp);
            skillPointsText.text = "Skill Points: " + player.skillPoints +
                "  <size=60%>XP " + xpShown + "/" + xpPerPoint + "</size>";
        }
    }

    public void UnlockSkill(int index)
    {
        if (skillTree == null)
            return;

        if (index < 0 || index >= skillTree.skills.Count)
            return;

        skillTree.UnlockSkill(index);
        refreshUi();
    }


    public void ShowSkillDesc(int index)
    {
        if (skillTree == null || skillDescText == null || index < 0 || index >= skillTree.skills.Count || index >= skillDescText.Length || skillDescText[index] == null) {
            return;
        }

        skillDescText[index].text = skillTree.skills[index].skillName;
    }
}