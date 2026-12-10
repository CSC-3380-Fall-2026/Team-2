using UnityEngine;
using UnityEngine.Audio;

[DisallowMultipleComponent] 
public class audioHandler : MonoBehaviour {

    //To add a sound effect, add its clip under a new header below.
    public enum Channel {
        Music, SFX
    }

    public const int maxStep = 10;
    private const string musicVol = "game.musicVolume";
    private const string sfxVol = "game.sfxVolume";
    public static audioHandler Instance { get; private set;}

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;
    
    [Header("UI Sounds")]
    [SerializeField] private AudioClip uiHover;
    [SerializeField] private AudioClip uiClick;
    [SerializeField] private AudioClip checkpointOpen;
    [SerializeField] private AudioClip checkpointClose;
    [SerializeField] private AudioClip deathType;
    
    [Header("Player Sounds")]
    [SerializeField] private AudioClip Death;

    //Keeps one audio handler on scene changes.
    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        uiSource.ignoreListenerPause = true;
    }

    //Applies saved volume settings before running the audio file.
    private void Start() {
        applyVolume(Channel.Music, getStep(Channel.Music));
        applyVolume(Channel.SFX, getStep(Channel.SFX));

        if (musicSource.clip != null) {
            musicSource.Play();
        }
    }

    //Saved volume for a channel, clamped to 0-100% (default 100%).
    public static int getStep(Channel channel) {
        return Mathf.Clamp(PlayerPrefs.GetInt(getKey(channel), maxStep), 0 , maxStep);
    }

    public void changeVolume (Channel channel, int change) {
        
        int currentStep = getStep(channel);
        int nextStep = Mathf.Clamp(currentStep + change, 0, maxStep);

        if (nextStep == currentStep) {
            return;
        }

        PlayerPrefs.SetInt(getKey(channel), nextStep);
        applyVolume(channel, nextStep);
        PlayerPrefs.Save();
    }

    //Doesn't restart the track if it is already playing.
    public void playMusic(AudioClip clip) {
        if (clip == null || (musicSource.clip == clip && musicSource.isPlaying)) {
            return;
        }

        musicSource.clip = clip;
        musicSource.Play();
    }

    public void playSfx(AudioClip clip) {
        if (clip != null) {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void playHover() {
        if (uiHover != null) {
            uiSource.PlayOneShot(uiHover);
        }
    }

    public void playClick() {
        if (uiClick != null) {
            uiSource.PlayOneShot(uiClick);
        }
    }

    public void playCheckpointOpen() {
        if (checkpointOpen != null) {
            uiSource.PlayOneShot(checkpointOpen);
        }
    }

    public void playCheckpointClose() {
        if (checkpointClose != null) {
            uiSource.PlayOneShot(checkpointClose);
        }
    }

    public void playDeath() {
        playSfx(Death);
    }
    public void playdeathType() {
        if (deathType != null) {
            uiSource.PlayOneShot(deathType);
        }
    }

    //Volume step to decibels: 0% = -80 dB, 100% = 20 dB.
    private void applyVolume(Channel channel, int step) {
        string para = channel == Channel.Music ? "MusicVolume" : "SfxVolume";
        float decibels = step == 0 ? -80f : 20f * Mathf.Log10(step / (float)maxStep);

        if(!mixer.SetFloat(para, decibels)) {
            Debug.LogError($"Can't Find exposed Mixer param '{para}'.", this);
        }
    }

    private static string getKey(Channel channel) {
        return channel == Channel.Music ? musicVol : sfxVol;
    }

    private void OnDestroy(){
        if(Instance == this) {
            Instance = null;
        }
    }
}