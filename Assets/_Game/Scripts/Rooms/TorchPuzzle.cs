using System;
using UnityEngine;

//Hidden-order torch puzzle (Map 2 Room 2). Torches must be lit 1..N while burning.
//A wrong torch, being put out by water, or dying puts every torch out.
//Lighting the last one opens the key box (turns off keyBoxObjects).
public class TorchPuzzle : MonoBehaviour, iSaveData
{
    [SerializeField] private Torch[] torches;
    [SerializeField] private BurnStatus burnStatus;
    [SerializeField] private GameObject[] keyBoxObjects;
    //Once this key is saved the box stays open
    [SerializeField] private string keyId = "Map2_Key2";

    private int nextOrder = 1;

    public bool IsSolved { get; private set; }
    public int TorchCount => torches.Length;
    public int LitCount => IsSolved ? torches.Length : nextOrder - 1;

    //Fires with the number of torches now lit
    public event Action<int> TorchLit;
    //Fires when a torch was touched out of order (after the torches reset)
    public event Action WrongTorch;

    void Awake()
    {
        Player.Respawned += ResetTorches;
        if (burnStatus != null)
        {
            burnStatus.Extinguished += ResetTorches;
        }
    }

    void OnDestroy()
    {
        Player.Respawned -= ResetTorches;
        if (burnStatus != null)
        {
            burnStatus.Extinguished -= ResetTorches;
        }
    }

    public void TryLight(Torch torch)
    {
        if (IsSolved || torch.IsLit)
        {
            return;
        }

        if (torch.Order != nextOrder)
        {
            ResetTorches();
            torch.Fizzle();
            WrongTorch?.Invoke();
            return;
        }

        torch.SetLit(true);
        nextOrder++;
        if (nextOrder > torches.Length)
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

        nextOrder = 1;
        foreach (Torch torch in torches)
        {
            if (torch != null)
            {
                torch.SetLit(false);
            }
        }
    }

    void Solve()
    {
        IsSolved = true;
        foreach (Torch torch in torches)
        {
            if (torch != null)
            {
                torch.SetLit(true);
            }
        }
        foreach (GameObject obj in keyBoxObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    public void loadData(SaveData data)
    {
        if (data.collectedKeys != null && data.collectedKeys.Contains(keyId))
        {
            Solve();
        }
    }

    //Keys are written by KeyItem, the puzzle only reads them
    public void saveData(ref SaveData data) { }
}
