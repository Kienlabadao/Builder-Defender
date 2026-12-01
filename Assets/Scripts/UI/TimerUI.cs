using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour {
    private const float SECONDS_IN_A_MINUTE = 60;

    [SerializeField] private TextMeshProUGUI timerText;

    private void Update() {
        float totalGameTime = Mathf.Floor(GameManager.Instance.GetTotalGameTime());

        int minute = Mathf.FloorToInt(totalGameTime / SECONDS_IN_A_MINUTE);
        int second = (int)(totalGameTime % SECONDS_IN_A_MINUTE);

        timerText.text = $"{minute:00}:{second:00}";
    }

    public void Hide() {
        gameObject.SetActive(false);
    }
}
