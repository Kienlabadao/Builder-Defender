using UnityEngine;

public class ResetStaticDataManager : MonoBehaviour {
    private void Awake() {
        MusicManager.ResetStaticData();
    }
}
