using System.Collections;
using UnityEngine;
using UnityEngine.UI;

//Row of pips showing how many torches of a TorchPuzzle are lit. Put the prefab under the scene's Canvas.
//Only shown while the player is burning. Flashes red and empties when a torch is lit out of order.
public class TorchPipsHUD : MonoBehaviour
{
    [Tooltip("Optional. Leave empty to use the TorchPuzzle in the scene.")]
    [SerializeField] private TorchPuzzle puzzle;
    [SerializeField] private float pipSize = 28f;
    [SerializeField] private float pipSpacing = 12f;
    [SerializeField] private Color unlitColor = new Color(0.35f, 0.35f, 0.4f, 0.9f);
    [SerializeField] private Color litColor = new Color(1f, 0.6f, 0.1f, 1f);
    [SerializeField] private Color wrongColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float wrongFlashTime = 0.6f;

    private Image[] pips;
    private CanvasGroup group;
    private Coroutine flashRoutine;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = gameObject.AddComponent<CanvasGroup>();
        }
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.interactable = false;

        if (puzzle == null)
        {
            puzzle = FindAnyObjectByType<TorchPuzzle>();
        }
    }

    //Built in Start so the puzzle has already found its torches in Awake
    void Start()
    {
        BuildPips();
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

    void BuildPips()
    {
        int count = puzzle != null ? puzzle.TorchCount : 0;
        pips = new Image[count];
        float width = count * pipSize + (count - 1) * pipSpacing;
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Pip_" + (i + 1), typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(pipSize, pipSize);
            rt.anchoredPosition = new Vector2(-width / 2f + pipSize / 2f + i * (pipSize + pipSpacing), 0f);
            pips[i] = go.GetComponent<Image>();
            pips[i].raycastTarget = false;
        }
        ShowCount(0);
    }

    void Update()
    {
        BurnStatus burnStatus = BurnStatus.Instance;
        bool burning = burnStatus != null && burnStatus.IsBurning;
        group.alpha = burning ? 1f : 0f;
        if (pips == null)
        {
            return;
        }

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
