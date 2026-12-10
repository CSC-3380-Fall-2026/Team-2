using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//Row of pips showing how many torches of a TorchPuzzle are lit. Put the prefab under the scene's Canvas
//and keep one pip child per torch (duplicate or delete pips to match the puzzle).
//Only shown while the player is burning. Flashes red and empties when a torch is lit out of order.
[RequireComponent(typeof(CanvasGroup))]
public class TorchPipsHUD : MonoBehaviour
{
    [Tooltip("Optional. Leave empty to use the TorchPuzzle in the scene.")]
    [SerializeField] private TorchPuzzle puzzle;
    [SerializeField] private Image[] pips;
    [SerializeField] private Color unlitColor = new Color(0.35f, 0.35f, 0.4f, 0.9f);
    [SerializeField] private Color litColor = new Color(1f, 0.6f, 0.1f, 1f);
    [SerializeField] private Color wrongColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float wrongFlashTime = 0.6f;

    private CanvasGroup group;
    private Coroutine flashRoutine;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;

        if (puzzle == null)
        {
            puzzle = FindAnyObjectByType<TorchPuzzle>();
        }
    }

    //Checked in Start so the puzzle has already found its torches in Awake
    void Start()
    {
        if (puzzle != null && pips.Length != puzzle.TorchCount)
        {
            Debug.LogWarning($"{name} has {pips.Length} pips but {puzzle.name} has {puzzle.TorchCount} torches.", this);
        }
        ShowCount(0);
    }

    void OnEnable()
    {
        if (puzzle != null)
        {
            puzzle.TorchLit += OnTorchLit;
            puzzle.WrongTorch += OnWrongTorch;
        }
    }

    void OnDisable()
    {
        if (puzzle != null)
        {
            puzzle.TorchLit -= OnTorchLit;
            puzzle.WrongTorch -= OnWrongTorch;
        }
    }

    void Update()
    {
        BurnStatus burnStatus = BurnStatus.Instance;
        bool burning = burnStatus != null && burnStatus.IsBurning;
        group.alpha = burning ? 1f : 0f;

        //Re-sync whenever not mid-flash (covers resets from water and respawns)
        if (flashRoutine == null && puzzle != null)
        {
            ShowCount(puzzle.LitCount);
        }
    }

    void OnTorchLit(int litCount)
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        ShowCount(litCount);
    }

    void OnWrongTorch()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(WrongFlash());
    }

    IEnumerator WrongFlash()
    {
        float t = 0f;
        while (t < wrongFlashTime)
        {
            t += Time.deltaTime;
            bool on = Mathf.Repeat(t * 8f, 1f) < 0.5f;
            foreach (Image pip in pips)
            {
                pip.color = on ? wrongColor : unlitColor;
            }
            yield return null;
        }

        flashRoutine = null;
        ShowCount(puzzle != null ? puzzle.LitCount : 0);
    }

    void ShowCount(int litCount)
    {
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i].color = i < litCount ? litColor : unlitColor;
        }
    }
}
