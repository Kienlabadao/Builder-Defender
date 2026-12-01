using UnityEngine;

public class GradientHolder : MonoBehaviour {
    [SerializeField] private Gradient gradient;

    public Gradient GetGradient() {
        return gradient;
    }
}
