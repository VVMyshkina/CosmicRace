using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    [SerializeField] public Sprite[] frames;
    [SerializeField] public float fps = 20f;
    [SerializeField] public float startScale = 0.5f;
    [SerializeField] public float endScale = 3f;

    private SpriteRenderer _sr;
    private float _elapsed;
    private float _duration;
    private int _lastFrame = -1;

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        if (frames == null || frames.Length == 0) { Destroy(gameObject); return; }
        _duration = frames.Length / Mathf.Max(fps, 1f);
        _sr.sprite = frames[0];
        transform.localScale = Vector3.one * startScale;
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);

        transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);

        if (t > 0.6f)
            _sr.color = new Color(1f, 1f, 1f, 1f - (t - 0.6f) / 0.4f);

        int frame = Mathf.FloorToInt(t * frames.Length);
        if (frame >= frames.Length) { Destroy(gameObject); return; }

        if (frame != _lastFrame)
        {
            _lastFrame = frame;
            _sr.sprite = frames[frame];
        }
    }
}
