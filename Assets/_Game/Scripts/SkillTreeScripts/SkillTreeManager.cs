using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;



public class SkillTree : MonoBehaviour, iSaveData
{
    public Player player;
    public List<Skill> skills = new List<Skill>();
    private static SkillTree instance;

    private float baseAcceleration;
    private float baseDeceleration;
    private float baseShield;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        player = FindAnyObjectByType<Player>();
        if (player == null)
        {
            Debug.LogError("Player Not Found!");
            return;
        }

        //Apply Previously unlocked skills upon load

     baseAcceleration = player.acceleration;
     baseDeceleration = player.deceleration;
     baseShield = player.numOfShield;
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
            ApplySkills(skill);
            Debug.Log("Unlocked Skill: " + skill.skillName);
            Debug.Log("Remainging SKill Points: " + player.skillPoints);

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
        player = FindAnyObjectByType<Player>();

        if (player == null)
        {
            return;
        }

    }



    public void ApplySkills(Skill skill)
    {
        if (player == null)
        {
            Debug.LogError("player not found");
            return;
        }
        player.numOfShield += skill.shieldEffect;
        player.acceleration += skill.accelerationEffect;
        player.deceleration += skill.decelerationEffect;
        player.skillMaxSpeedBonus += skill.maxSpeedEffect;
    }


    private void AddSkills()
    {
        skills.Add(new Skill
        {
            skillName = "Shield 1\nCost: 1\nShield+\nAcceleration-",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            accelerationEffect = -player.acceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Shield 2\nCost: 1\nShield+\nAcceleration-\nDeceleration+",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            accelerationEffect = -player.acceleration * 0.325f,
            decelerationEffect = player.deceleration * 0.45f
        });

        skills.Add(new Skill
        {
            skillName = "Shield 3\n Cost: 1\nShield+\nTop Speed-",
            skillBranch = 1,
            skillCost = 1.0,
            shieldEffect = 1,
            maxSpeedEffect = -player.maxSpeed * 0.1f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 1\nCost: 1\nAcceleration+",
            skillBranch = 2,
            skillCost = 1.0,
            accelerationEffect = player.acceleration * 0.10f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 2\nCost: 1\nTop Speed+\nDeceleration-",
            skillBranch = 2,
            skillCost = 1.0,
            maxSpeedEffect = player.maxSpeed * 0.5f,
            decelerationEffect = -player.deceleration * 0.25f
        });

        skills.Add(new Skill
        {
            skillName = "Speed 3\nCost: 1\nTop Speed+\nAcceleration+\nDeceleration-",
            skillBranch = 2,
            skillCost = 1.0,
            maxSpeedEffect = player.maxSpeed * 0.5f,
            accelerationEffect = player.acceleration * 0.5f,
            decelerationEffect = -player.deceleration * 0.25f
        });

        skills.Add(new Skill
        {
            skillName = "Control 1\n Deceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.deceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Control 2\nCost: 1\nDeceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.deceleration * 0.35f
        });

        skills.Add(new Skill
        {
            skillName = "Control 3\nCost: 1\nDeceleration+",
            skillBranch = 3,
            skillCost = 1.0,
            decelerationEffect = player.deceleration * 0.35f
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
            if (skills[i].isUnlocked)
            {
                ApplySkills(skills[i]);
            }
        }
    }

}
