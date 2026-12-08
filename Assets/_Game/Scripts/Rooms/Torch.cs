using System.Collections;
using UnityEngine;

//Torch the burning player lights by touching it. Place it as a child of a TorchPuzzle; the puzzle decides whether it stays lit.
//order sets its place in the hidden sequence (1 = first). Numbers only need to go up, gaps are fine.
[RequireComponent(typeof(Collider2D))]
public class Torch : MonoBehaviour
{
    [Tooltip("Place in the lighting sequence. Lower lights first. Must be unique within the puzzle.")]
    [SerializeField] private int order = 1;
    [SerializeField] private SpriteRenderer flameRenderer;
    [SerializeField] private Color unlitColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private Color litColor = new Color(1f, 0.6f, 0.1f, 1f);

    [Header("Wrong-order fizzle")]
    [SerializeField] private Color fizzleColor = new Color(1f, 0.1f, 0.1f, 1f);
    [SerializeField] private float fizzleTime = 0.5f;
    [SerializeField] private ParticleSystem fizzleParticles;

    private TorchPuzzle puzzle;
    private Coroutine fizzleRoutine;

    public int Order => order;
    public bool IsLit { get; private set; }

    void Awake()
    {
        puzzle = GetComponentInParent<TorchPuzzle>();
        if (puzzle == null)
        {
            Debug.LogWarning($"{name} is not under a TorchPuzzle, so it can never be lit.", this);
        }
        SetLit(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        BurnStatus burnStatus = BurnStatus.Instance;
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

    //Torch tried to catch but was the wrong one, so it flashes red, puffs, then goes back to unlit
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

#if UNITY_EDITOR
    //Shows the torch's order number in the Scene view so the sequence is easy to read while designing
    void OnDrawGizmos()
    {
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.5f, order.ToString(), UnityEditor.EditorStyles.boldLabel);
    }
#endif
}
