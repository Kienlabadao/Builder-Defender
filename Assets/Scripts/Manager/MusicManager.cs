using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(AudioSource))]
public partial class MusicManager : MonoBehaviour {
    public static MusicManager Instance { get; private set; }
    private static int volume = 5;
    private static float musicTime;
    private static int currentTrack;

    private const string PLAYER_PREFS_MUSIC_VOLUME = "MusicVolume";
    private const int MAX_VOLUME = 10;

    public event EventHandler OnVolumeChanged;

    [SerializeField] private MusicRefsSO musicRefsSO;
    [SerializeField] private int defaultVolume = 5;

    private AudioSource audioSource;
    private bool wasPlaying = false;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Debug.LogError("There is more than one MusicManager instance!");
        }
        Instance = this;

        audioSource = GetComponent<AudioSource>();

        volume = PlayerPrefs.GetInt(PLAYER_PREFS_MUSIC_VOLUME, defaultVolume);
    }

    private void Start() {
        AudioClip[] musicAudioClipArray = musicRefsSO.game.musicAudioClipArray;

        audioSource.volume = GetVolumeNormalized();
        audioSource.clip = musicAudioClipArray[Mathf.Clamp(currentTrack, 0, musicAudioClipArray.Length - 1)];

        // Subtract 0.01s because seeking to the exact clip length throws a Unity error.
        float maxSeekTime = Mathf.Max(0f, audioSource.clip.length - 0.01f);

        musicTime = Mathf.Clamp(musicTime, 0f, maxSeekTime);
        audioSource.time = musicTime;

        audioSource.Play();
    }

    private void Update() {
        musicTime = audioSource.time;

        if (wasPlaying && !audioSource.isPlaying) {
            wasPlaying = false;
            OnMusicEnded();
        }

        // Update state if music just started
        if (audioSource.isPlaying) {
            wasPlaying = true;
        }
    }

    private void OnMusicEnded() {
        AudioClip[] musicAudioClipArray = musicRefsSO.game.musicAudioClipArray;
        currentTrack = (currentTrack + 1) % musicAudioClipArray.Length;

        audioSource.clip = musicAudioClipArray[currentTrack];
        audioSource.Play();
    }

    public void ChangeVolume(int newVolume) {
        volume = Mathf.Clamp(newVolume, 0, MAX_VOLUME);

        audioSource.volume = GetVolumeNormalized();

        PlayerPrefs.SetInt(PLAYER_PREFS_MUSIC_VOLUME, volume);
        PlayerPrefs.Save();

        OnVolumeChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetVolume() {
        return volume;
    }

    public float GetVolumeNormalized() {
        return ((float)volume) / MAX_VOLUME;
    }

    public static void ResetStaticData() {
        musicTime = 0f;
        currentTrack = 0;
    }
}
