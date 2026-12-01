using System;
using UnityEngine;

public class HQBuilding : Building {
    private enum State {
        Active,
        Collapsing,
        Destroyed
    }

    public event EventHandler OnStateChanged;

    [SerializeField] private float collapsingTimerMax = 3f;

    private State state = State.Active;
    private float collapsingTimer;

    private void Update() {
        switch (state) {
            case State.Active:
                break;
            case State.Collapsing:
                collapsingTimer -= Time.unscaledDeltaTime;

                if (collapsingTimer <= 0f) {
                    ChangeState(State.Destroyed);
                }

                break;
            case State.Destroyed:
                break;
            default:
                throw new NotImplementedException($"State {state} not implemented!");
        }
    }

    private void ChangeState(State state) {
        this.state = state;

        switch (state) {
            case State.Collapsing:
                collapsingTimer = collapsingTimerMax;

                break;
            case State.Destroyed:
                DestroySelf();

                break;
        }

        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void HealthSystem_OnDied(object sender, EventArgs e) {
        ChangeState(State.Collapsing);
    }

    public bool IsCollapsing() {
        return state == State.Collapsing;
    }
}
