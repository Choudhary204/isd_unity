using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float edgePadding = 0.8f;

    private float _minX = -8f;
    private float _maxX = 8f;

    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
        {
            float halfWidth = cam.orthographicSize * cam.aspect;
            _minX = -halfWidth + edgePadding;
            _maxX = halfWidth - edgePadding;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        float moveInput = 0f;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            {
                moveInput -= 1f;
            }
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            {
                moveInput += 1f;
            }
        }

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + moveInput * moveSpeed * Time.deltaTime, _minX, _maxX);
            transform.position = pos;
        }
    }
}
