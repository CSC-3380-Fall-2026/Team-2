using UnityEngine;
using UnityEngine.Audio;

//Handler for all audio related features within the game.
[DisallowMultipleComponent] 
public class audioHandler : MonoBehaviour {

    //Sound Effect Variables, if you want to add new sound effects
    //make sure to add the name of the clips below in a new header.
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

    //Reads the saved volume settings for selected channel, default
    //value is 100% and holds the range to between 0% and 100%.
    public static int getStep(Channel channel) {
        return Mathf.Clamp(PlayerPrefs.GetInt(getKey(channel), maxStep), 0 , maxStep);
    }

    //Adjusts the volume for the selected channel by the amount of steps
    //decided on by the user and saves it.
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

    //Switches and plays the correct audio track, checks if correct one is running.
    public void playMusic(AudioClip clip) {
        if (clip == null || (musicSource.clip == clip && musicSource.isPlaying)) {
            return;
        }

        musicSource.clip = clip;
        musicSource.Play();
    }

    //Plays a sound effec through the sfx source.
    public void playSfx(AudioClip clip) {
        if (clip != null) {
            sfxSource.PlayOneShot(clip);
        }
    }

    //Plays hover sound.
    public void playHover() {
        if (uiHover != null) {
            uiSource.PlayOneShot(uiHover);
        }
    }

    //Plays click sound.
    public void playClick() {
        if (uiClick != null) {
            uiSource.PlayOneShot(uiClick);
        }
    }

    //Plays checkpoint open sound.
    public void playCheckpointOpen() {
        if (checkpointOpen != null) {
            uiSource.PlayOneShot(checkpointOpen);
        }
    }

    //Plays checkpoint open sound.
    public void playCheckpointClose() {
        if (checkpointClose != null) {
            uiSource.PlayOneShot(checkpointClose);
        }
    }

    //Plays death sound.
    public void playDeath() {
        playSfx(Death);
    }
    //Plays death splash text type sound.
    public void playdeathType() {
        if (deathType != null) {
            uiSource.PlayOneShot(deathType);
        }
    }

    //Converts the volume step to decibles, -80 = 0% & 20 = 100%,
    //and applies it to it's mixer group.
    private void applyVolume(Channel channel, int step) {
        string para = channel == Channel.Music ? "MusicVolume" : "SfxVolume";
        float decibels = step == 0 ? -80f : 20f * Mathf.Log10(step / (float)maxStep);

        if(!mixer.SetFloat(para, decibels)) {
            Debug.LogError($"Can't Find exposed Mixer param '{para}'.", this);
        }
    }

    //Returns the PlayerPrefs key for a given audio channel.
    private static string getKey(Channel channel) {
        return channel == Channel.Music ? musicVol : sfxVol;
    }

    //Clears the reference when the audio handler is destroyed.
    private void OnDestroy(){
        if(Instance == this) {
            Instance = null;
        }
    }
}