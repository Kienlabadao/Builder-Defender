using UnityEngine;

[CreateAssetMenu(fileName = "MusicSO", menuName = "Scriptable Objects/MusicSO")]
public class MusicSO : ScriptableObject {
    public AudioClip[] musicAudioClipArray;
    public bool loop = true;
    public bool shuffle = false;
}
