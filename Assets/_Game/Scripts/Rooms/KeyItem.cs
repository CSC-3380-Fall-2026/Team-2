using System;
using UnityEngine;

//Key that is kept across scenes, deaths and save files (Map 2 key rooms).
//Touching it collects it and saves right away, so dying never takes it back.
public class KeyItem : MonoBehaviour, iSaveData
{
    [SerializeField] private string keyId;

    //Fires with the key's id when it is picked up
    public static event Action<string> Collected;

    public string KeyId => keyId;
    public bool IsCollected { get; private set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCollected || other.GetComponentInParent<Player>() == null)
        {
            return;
        }

        IsCollected = true;
        gameObject.SetActive(false);
        Collected?.Invoke(keyId);

        if (saveDataHandler.instance != null)
        {
            saveDataHandler.instance.saveFile();
        }
    }

    public void loadData(SaveData data)
    {
        bool alreadyCollected = data.collectedKeys != null && data.collectedKeys.Contains(keyId);
        IsCollected = alreadyCollected;
        gameObject.SetActive(!alreadyCollected);
    }

    public void saveData(ref SaveData data)
    {
        if (!IsCollected)
        {
            return;
        }

        data.collectedKeys ??= new System.Collections.Generic.List<string>();
        if (!data.collectedKeys.Contains(keyId))
        {
            data.collectedKeys.Add(keyId);
        }
    }
}
