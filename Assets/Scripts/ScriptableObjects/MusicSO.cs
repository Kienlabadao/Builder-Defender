using UnityEngine;

[CreateAssetMenu(fileName = "MusicSO", menuName = "Scriptable Objects/MusicSO")]
public class MusicSO : ScriptableObject {
    public AudioClip[] musicAudioClipArray;
    public bool loopTrack = true;
    public bool shuffle = false;
}
