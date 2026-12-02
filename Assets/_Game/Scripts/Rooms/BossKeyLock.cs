using System.Collections.Generic;
using UnityEngine;

//Boss room lock that needs every key in requiredKeys (collected with KeyItem).
//Lights one slot sprite per key held and opens the doors once all of them are held.
public class BossKeyLock : MonoBehaviour, iSaveData
{
    [SerializeField] private string[] requiredKeys = { "Map2_Key1", "Map2_Key2", "Map2_Key3" };
    //Door wall objects that get turned off when unlocked
    [SerializeField] private GameObject[] doorObjects;
    //Slot sprites; slot i lights up when requiredKeys[i % requiredKeys.Length] is held
    [SerializeField] private SpriteRenderer[] slotRenderers;
    [SerializeField] private Color litColor = Color.white;
    [SerializeField] private Color dimColor = new Color(0.2f, 0.2f, 0.2f, 0.6f);

    private readonly HashSet<string> heldKeys = new HashSet<string>();

    public bool IsUnlocked { get; private set; }

    void Awake()
    {
        KeyItem.Collected += OnKeyCollected;
        Refresh();
    }

    void OnDestroy()
    {
        KeyItem.Collected -= OnKeyCollected;
    }

    void OnKeyCollected(string keyId)
    {
        heldKeys.Add(keyId);
        Refresh();
    }

    public void loadData(SaveData data)
    {
        heldKeys.Clear();
        if (data.collectedKeys != null)
        {
            heldKeys.UnionWith(data.collectedKeys);
        }
        Refresh();
    }

    //Keys are written by KeyItem, the lock only reads them
    public void saveData(ref SaveData data) { }

    void Refresh()
    {
        IsUnlocked = requiredKeys.Length > 0;
        foreach (string key in requiredKeys)
        {
            if (!heldKeys.Contains(key))
            {
                IsUnlocked = false;
            }
        }

        for (int i = 0; i < slotRenderers.Length; i++)
        {
            if (slotRenderers[i] == null || requiredKeys.Length == 0)
            {
                continue;
            }
            bool lit = heldKeys.Contains(requiredKeys[i % requiredKeys.Length]);
            slotRenderers[i].color = lit ? litColor : dimColor;
        }

        foreach (GameObject door in doorObjects)
        {
            if (door != null)
            {
                door.SetActive(!IsUnlocked);
            }
        }
    }
}
