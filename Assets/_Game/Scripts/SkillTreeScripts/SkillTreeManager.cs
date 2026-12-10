using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;



public class SkillTree : MonoBehaviour, iSaveData
{
    public Player player;
    public List<Skill> skills = new List<Skill>();
    private static SkillTree instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        //Player.instance is the player that carries over between scenes; a scene's own copy deletes itself
        player = Player.instance != null ? Player.instance : FindAnyObjectByType<Player>();
        if (player == null)
        {
            Debug.LogError("Player Not Found!");
            return;
        }

        AddSkills();
    }

    //Method checks whether previous skills in the branch are unlocked.
    internal bool meetsPrereq(int index)
    {
        int branch = skills[index].skillBranch;
        for (int prereqIndex = 0; prereqIndex < index; prereqIndex++)
        {
            Skill prereqSkill = skills[prereqIndex];
            if (prereqSkill.skillBranch == branch && !prereqSkill.isUnlocked)
            {
                return false;
            }
        }

        return true;
    }

    public void UnlockSkill(int index)
    {
        if (index < 0 || index >= skills.Count)
        {
            Debug.Log("Invalid Index");
            return;
        }
        Skill skill = skills[index];
        if (skill.isUnlocked) { return; }

        if (player == null)
        {
            Debug.LogError("Player refrence not found");
            return;
        }

        if (!meetsPrereq(index))
        {
            Debug.Log("unlock earlier skills in this branch first.");
            return;
        }


        if (player.skillPoints >= skill.skillCost)
        {

            player.skillPoints -= skill.skillCost;
            skill.isUnlocked = true;
            ApplySkills();
            Debug.Log("Unlocked Skill: " + skill.skillName);
            Debug.Log("Remainging SKill Points: " + player.skillPoints);

            //Keep the run's data current so the next scene load doesn't undo the purchase
            if (saveDataHandler.instance != null)
            {
                saveDataHandler.instance.recordPlayerProgress();
            }

            return;
        }
        else
        {
            Debug.Log("Not enough skill points");
            return;
        }

    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        player = Player.instance != null ? Player.instance : FindAnyObjectByType<Player>();

        if (player == null)
        {
            return;
        }

    }



    //Sums every unlocked skill and hands the totals to the player, which applies only the difference.
    //Safe to call repeatedly: scene loads and save loads re-run this without stacking effects.
    public void ApplySkills()
    {
        if (player == null)
        {
            Debug.LogError("player not found");
            return;
        }

        float acceleration = 0f, deceleration = 0f, maxSpeed = 0f, shields = 0f;
        foreach (Skill skill in skills)
        {
            if (!skill.isUnlocked) continue;
            acceleration += skill.accelerationEffect;
            deceleration += skill.decelerationEffect;
            maxSpeed += skill.maxSpeedEffect;
            shields += skill.shieldEffect;
        }

        player.ApplySkillTotals(acceleration, deceleration, maxSpeed, shields);
    }


    private void AddSkills()
    {
        skills.Add(new Skill
        {
            skillName = "Shield 1\nCost: 1\nShield+\nAcceleration-",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            accelerationEffect = -player.BaseAcceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Shield 2\nCost: 1\nShield+\nAcceleration-\nDeceleration+",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            accelerationEffect = -player.BaseAcceleration * 0.325f,
            decelerationEffect = player.BaseDeceleration * 0.45f
        });

        skills.Add(new Skill
        {
            skillName = "Shield 3\n Cost: 1\nShield+\nTop Speed-",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            maxSpeedEffect = -player.baseMaxSpeed * 0.1f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 1\nCost: 1\nAcceleration+",
            skillBranch = 2,
            skillCost = 1.0,
            accelerationEffect = player.BaseAcceleration * 0.10f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 2\nCost: 1\nTop Speed+\nDeceleration-",
            skillBranch = 2,
            skillCost = 1.0,
            maxSpeedEffect = player.baseMaxSpeed * 0.5f,
            decelerationEffect = -player.BaseDeceleration * 0.25f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 3\nCost: 1\nTop Speed+\nAcceleration+\nDeceleration-",
            skillBranch = 2,
            skillCost = 1.0,
            maxSpeedEffect = player.baseMaxSpeed * 0.5f,
            accelerationEffect = player.BaseAcceleration * 0.5f,
            decelerationEffect = -player.BaseDeceleration * 0.25f
        });

        skills.Add(new Skill
        {
            skillName = "Control 1\n Deceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.BaseDeceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Control 2\nCost: 1\nDeceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.BaseDeceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Control 3\nCost: 1\nDeceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.BaseDeceleration * 0.35f
        });
    }
    //save unlocked skills to save data
    public void saveData(ref SaveData data)
    {
        data.unlockedSkills = new List<int>();

        for (int i = 0; i < skills.Count; i++)
        {
            if (skills[i].isUnlocked)
            {
                data.unlockedSkills.Add(i);
            }
        }
    }

    public void loadData(SaveData data)
    {
        for (int i = 0; i < skills.Count; i++)
        {
            skills[i].isUnlocked = data.unlockedSkills != null && data.unlockedSkills.Contains(i);
        }
        ApplySkills();
    }

}
