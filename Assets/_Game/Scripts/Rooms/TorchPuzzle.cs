using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

//Hidden-order torch puzzle. Drop Torch prefabs in as children and set each one's order; the puzzle finds them by itself.
//Torches must be lit in order while the player is burning. A wrong torch, being put out by water, or dying puts every torch out.
//Lighting the last one solves it: objectsToDisable are turned off, objectsToEnable are turned on and onSolved fires.
public class TorchPuzzle : MonoBehaviour, iSaveData
{
    [Tooltip("Turned off when solved, e.g. the walls of a key box.")]
    [FormerlySerializedAs("keyBoxObjects")]
    [SerializeField] private GameObject[] objectsToDisable;
    [Tooltip("Turned on when solved, e.g. a bridge or reward.")]
    [SerializeField] private GameObject[] objectsToEnable;
    [Tooltip("Anything else that should happen when the puzzle is solved.")]
    [SerializeField] private UnityEvent onSolved;

    [Tooltip("Optional. If this key is already in the save file, the puzzle loads as solved.")]
    [FormerlySerializedAs("keyId")]
    [SerializeField] private string solvedWhenKeyCollected;

    private readonly List<Torch> torches = new List<Torch>();
    private int nextIndex;

    public bool IsSolved { get; private set; }
    public int TorchCount => torches.Count;
    public int LitCount => IsSolved ? torches.Count : nextIndex;

    //Fires with the number of torches now lit
    public event Action<int> TorchLit;
    //Fires when a torch was touched out of order (after the torches reset)
    public event Action WrongTorch;
    //Fires when every torch is put out without the puzzle being solved
    public event Action TorchesReset;

    void Awake()
    {
        CollectTorches();
        Player.Respawned += ResetTorches;
    }

    void Start()
    {
        //Subscribed in Start so BurnStatus.Instance is set no matter which Awake ran first
        if (BurnStatus.Instance != null)
        {
            BurnStatus.Instance.Extinguished += ResetTorches;
        }
    }

    void OnDestroy()
    {
        Player.Respawned -= ResetTorches;
        if (BurnStatus.Instance != null)
        {
            BurnStatus.Instance.Extinguished -= ResetTorches;
        }
    }

    //Child torches sorted by their order number
    void CollectTorches()
    {
        torches.Clear();
        torches.AddRange(GetComponentsInChildren<Torch>(true));
        torches.Sort((a, b) => a.Order.CompareTo(b.Order));

        for (int i = 1; i < torches.Count; i++)
        {
            if (torches[i].Order == torches[i - 1].Order)
            {
                Debug.LogWarning($"{name}: {torches[i - 1].name} and {torches[i].name} share order {torches[i].Order}. Give every torch a unique order.", this);
            }
        }
    }

    public void TryLight(Torch torch)
    {
        if (IsSolved || torch.IsLit || nextIndex >= torches.Count)
        {
            return;
        }

        if (torch != torches[nextIndex])
        {
            ResetTorches();
            torch.Fizzle();
            WrongTorch?.Invoke();
            return;
        }

        torch.SetLit(true);
        nextIndex++;
        if (nextIndex >= torches.Count)
        {
            Solve();
        }
        TorchLit?.Invoke(LitCount);
    }

    public void ResetTorches()
    {
        if (IsSolved)
        {
            return;
        }

        nextIndex = 0;
        foreach (Torch torch in torches)
        {
            if (torch != null)
            {
                torch.SetLit(false);
            }
        }
        TorchesReset?.Invoke();
    }

    void Solve()
    {
        if (IsSolved)
        {
            return;
        }

        IsSolved = true;
        foreach (Torch torch in torches)
        {
            if (torch != null)
            {
                torch.SetLit(true);
            }
        }
        SetAllActive(objectsToDisable, false);
        SetAllActive(objectsToEnable, true);
        onSolved?.Invoke();
    }

    static void SetAllActive(GameObject[] objects, bool active)
    {
        if (objects == null)
        {
            return;
        }
        foreach (GameObject obj in objects)
        {
            if (obj != null)
            {
                obj.SetActive(active);
            }
        }
    }

    public void loadData(SaveData data)
    {
        if (!string.IsNullOrEmpty(solvedWhenKeyCollected) && data.collectedKeys != null && data.collectedKeys.Contains(solvedWhenKeyCollected))
        {
            Solve();
        }
    }

    //Keys are written by KeyItem, the puzzle only reads them
    public void saveData(ref SaveData data) { }
}
