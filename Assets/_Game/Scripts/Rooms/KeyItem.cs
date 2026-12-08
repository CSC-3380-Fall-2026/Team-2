using System;
using System.Collections.Generic;
using UnityEngine;

//Key the player has to carry back to a KeyDropOff (the Map 2 Hub) before it counts.
//Touching it picks it up: it trails the player, survives room changes and fires PickedUp so the room can let the player out.
//Reaching a KeyDropOff collects it for good and saves. Dying while carrying it drops it and reloads the checkpoint scene, so the puzzle has to be done again.
public class KeyItem : MonoBehaviour, iSaveData
{
    [SerializeField] private string keyId;

    [Header("Carrying")]
    //Where the key trails behind the player; each extra key carried is spaced out by carrySpacing
    [SerializeField] private Vector2 followOffset = new Vector2(-0.8f, 0.8f);
    [SerializeField] private Vector2 carrySpacing = new Vector2(-0.6f, 0f);
    [SerializeField] private float followSmoothTime = 0.15f;

    private static readonly List<KeyItem> carriedKeys = new List<KeyItem>();

    private Vector3 followVelocity;

    //Fires with the key's id when the player picks it up in its room (not saved yet)
    public static event Action<string> PickedUp;
    //Fires with the key's id when a carried key is dropped because the player died
    public static event Action<string> Dropped;
    //Fires with the key's id when the key reaches a KeyDropOff and is saved for good
    public static event Action<string> Collected;

    public string KeyId => keyId;
    public bool IsCarried { get; private set; }
    public bool IsCollected { get; private set; }

    public static bool IsCarrying(string id) => carriedKeys.Exists(k => k.keyId == id);
    public static int CarriedCount => carriedKeys.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearStatics()
    {
        carriedKeys.Clear();
        PickedUp = null;
        Dropped = null;
        Collected = null;
    }

    void Awake()
    {
        if (string.IsNullOrEmpty(keyId))
        {
            Debug.LogWarning($"{name} has no keyId, so it can't be saved.", this);
        }
        //Player walked back into the room still carrying this key
        if (IsCarrying(keyId))
        {
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsCarried || IsCollected || other.GetComponentInParent<Player>() == null)
        {
            return;
        }

        PickUp();
    }

    void PickUp()
    {
        IsCarried = true;
        carriedKeys.Add(this);

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        //Root objects only, so it can follow the player out of the room
        transform.SetParent(null, true);
        DontDestroyOnLoad(gameObject);

        PickedUp?.Invoke(keyId);
    }

    void LateUpdate()
    {
        if (!IsCarried)
        {
            return;
        }

        Player player = Player.instance;
        //Player removed (back to the main menu), so nothing is left to carry it
        if (player == null)
        {
            Discard();
            return;
        }
        if (player.isDead)
        {
            Drop();
            return;
        }

        int slot = carriedKeys.IndexOf(this);
        Vector3 target = player.transform.position + (Vector3)(followOffset + carrySpacing * slot);
        target.z = transform.position.z;
        transform.position = Vector3.SmoothDamp(transform.position, target, ref followVelocity, followSmoothTime);
    }

    //Player died with the key, so it is lost and the room starts over when they respawn
    void Drop()
    {
        if (saveDataHandler.instance != null)
        {
            saveDataHandler.instance.reloadSceneOnNextRestore();
        }
        Dropped?.Invoke(keyId);
        Discard();
    }

    void Discard()
    {
        IsCarried = false;
        carriedKeys.Remove(this);
        Destroy(gameObject);
    }

    //Called by KeyDropOff. Collects every carried key and saves once.
    public static void CollectCarriedKeys()
    {
        if (carriedKeys.Count == 0)
        {
            return;
        }

        List<KeyItem> keys = new List<KeyItem>(carriedKeys);
        foreach (KeyItem key in keys)
        {
            key.IsCollected = true;
            Collected?.Invoke(key.keyId);
        }

        //Saved while the keys still exist, so saveData writes them
        if (saveDataHandler.instance != null)
        {
            saveDataHandler.instance.saveFile();
        }

        foreach (KeyItem key in keys)
        {
            key.Discard();
        }
    }

    void OnDestroy()
    {
        carriedKeys.Remove(this);
    }

    public void loadData(SaveData data)
    {
        if (IsCarried)
        {
            return;
        }

        bool alreadyCollected = data.collectedKeys != null && data.collectedKeys.Contains(keyId);
        IsCollected = alreadyCollected;
        //Hidden if it is saved, or if the player walked back in still carrying this same key
        gameObject.SetActive(!alreadyCollected && !IsCarrying(keyId));
    }

    public void saveData(ref SaveData data)
    {
        if (!IsCollected || string.IsNullOrEmpty(keyId))
        {
            return;
        }

        data.collectedKeys ??= new List<string>();
        if (!data.collectedKeys.Contains(keyId))
        {
            data.collectedKeys.Add(keyId);
        }
    }
}
