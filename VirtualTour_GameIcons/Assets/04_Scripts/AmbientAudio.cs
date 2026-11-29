using UnityEngine;

/// <summary>
/// Música ambiente única para toda la aplicación. Se crea en la escena Home y persiste.
/// En WebGL el navegador bloquea el audio hasta que hay un toque o clic: arranca ahí.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AmbientAudio : MonoBehaviour
{
    public static AmbientAudio Instance { get; private set; }

    [Range(0f, 1f)] public float volume = 0.3f;
    [Header("Icono del botón de sonido")]
    [SerializeField] private UnityEngine.UI.Image iconImage;
    [SerializeField] private Sprite spriteOn;
    [SerializeField] private Sprite spriteOff;

    private const string PrefKey = "ambient_muted";
    private AudioSource src;
    private bool muted;
    private bool started;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }   // al volver a Home no se duplica
        Instance = this;
        DontDestroyOnLoad(gameObject);

        src = GetComponent<AudioSource>();
        src.loop = true;
        src.playOnAwake = false;
        src.volume = volume;

        muted = PlayerPrefs.GetInt(PrefKey, 0) == 1;
        src.mute = muted;

        LanguageManager.OnLanguageChanged += RefreshLabel;
        RefreshLabel();
    }

    private void OnDestroy()
    {
        if (Instance == this) LanguageManager.OnLanguageChanged -= RefreshLabel;
    }

    private void Update()
    {
        if (started) return;
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            started = true;
            src.Play();
        }
    }

    // Conectar al OnClick del botón de sonido.
    public void Toggle()
    {
        muted = !muted;
        src.mute = muted;
        PlayerPrefs.SetInt(PrefKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        RefreshLabel();
    }

        private void RefreshLabel()
    {
        if (iconImage == null) return;
        iconImage.sprite = muted ? spriteOff : spriteOn;
    }
}