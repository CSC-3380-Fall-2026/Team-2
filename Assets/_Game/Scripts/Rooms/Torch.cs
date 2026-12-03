using System.Collections;
using UnityEngine;

//Torch the burning player lights by touching it (Map 2 Room 2). Its place in the hidden
//order is set with order (1 = first). TorchPuzzle decides whether it stays lit.
public class Torch : MonoBehaviour
{
    [SerializeField] private int order = 1;
    [SerializeField] private TorchPuzzle puzzle;
    [SerializeField] private BurnStatus burnStatus;
    [SerializeField] private SpriteRenderer flameRenderer;
    [SerializeField] private Color unlitColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color litColor = new Color(1f, 0.6f, 0.1f, 1f);

    [Header("Wrong-order fizzle")]
    [SerializeField] private Color fizzleColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float fizzleTime = 0.5f;
    [SerializeField] private ParticleSystem fizzleParticles;
    //Optional, played through audioHandler when a clip exists
    [SerializeField] private AudioClip fizzleClip;

    private Coroutine fizzleRoutine;

    public int Order => order;
    public bool IsLit { get; private set; }

    void Awake()
    {
        SetLit(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsLit || puzzle == null || burnStatus == null || !burnStatus.IsBurning)
        {
            return;
        }
        if (other.GetComponentInParent<Player>() == null)
        {
            return;
        }

        puzzle.TryLight(this);
    }

    //Torch tried to catch but was the wrong one: flash red, puff, then back to unlit
    public void Fizzle()
    {
        if (fizzleRoutine != null)
        {
            StopCoroutine(fizzleRoutine);
        }
        fizzleRoutine = StartCoroutine(FizzleRoutine());
    }

    IEnumerator FizzleRoutine()
    {
        if (fizzleParticles != null)
        {
            fizzleParticles.Play();
        }
        audioHandler.Instance?.playSfx(fizzleClip);

        float t = 0f;
        while (t < fizzleTime)
        {
            t += Time.deltaTime;
            if (flameRenderer != null && !IsLit)
            {
                //Quick red flicker that fades back toward unlit
                bool on = Mathf.Repeat(t * 12f, 1f) < 0.6f;
                Color red = Color.Lerp(fizzleColor, unlitColor, t / fizzleTime);
                flameRenderer.color = on ? red : unlitColor;
            }
            yield return null;
        }

        fizzleRoutine = null;
        if (flameRenderer != null && !IsLit)
        {
            flameRenderer.color = unlitColor;
        }
    }

    public void SetLit(bool lit)
    {
        IsLit = lit;
        if (flameRenderer != null)
        {
            flameRenderer.color = lit ? litColor : unlitColor;
        }
    }
}
