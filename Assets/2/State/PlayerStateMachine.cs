using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerState currentState = PlayerState.Idle;  // 初期状態

    void Update()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                HandleIdle();
                break;
            case PlayerState.Walking:
                HandleWalking();
                break;
            case PlayerState.Jumping:
                HandleJumping();
                break;
            case PlayerState.Attacking:
                HandleAttacking();
                break;
        }
    }

    void HandleIdle()
    {
        if (Input.GetKey(KeyCode.W))
        {
            ChangeState(PlayerState.Walking);
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeState(PlayerState.Jumping);
        }
    }

    void HandleWalking()
    {
        if (!Input.GetKey(KeyCode.W))
        {
            ChangeState(PlayerState.Idle);
        }
    }

    void HandleJumping()
    {
        // ジャンプ後の処理
        ChangeState(PlayerState.Idle);
    }

    void HandleAttacking()
    {
        // 攻撃後の処理
        ChangeState(PlayerState.Idle);
    }

    void ChangeState(PlayerState newState)
    {
        currentState = newState;
    }
}