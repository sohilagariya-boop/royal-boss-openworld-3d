using UnityEngine;

public class MobileInputBridge : MonoBehaviour
{
    [Header("Target Player")]
    public PlayerController3D playerController;

    private Vector2 currentMove = Vector2.zero;

    public void MoveForward(bool pressed) => UpdateAxisY(pressed ? 1f : 0f);
    public void MoveBackward(bool pressed) => UpdateAxisY(pressed ? -1f : 0f);
    public void MoveLeft(bool pressed) => UpdateAxisX(pressed ? -1f : 0f);
    public void MoveRight(bool pressed) => UpdateAxisX(pressed ? 1f : 0f);

    public void SetSprintState(bool sprinting)
    {
        if (playerController != null)
        {
            playerController.SetSprint(sprinting);
        }
    }

    public void JumpAction()
    {
        if (playerController != null)
        {
            playerController.TriggerJump();
        }
    }

    private void UpdateAxisX(float xVal)
    {
        currentMove.x = xVal;
        PushMove();
    }

    private void UpdateAxisY(float yVal)
    {
        currentMove.y = yVal;
        PushMove();
    }

    private void PushMove()
    {
        if (playerController != null)
        {
            playerController.SetMobileMove(currentMove);
        }
    }
}
