using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCatcher : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 11f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float edgePadding = 0.85f;
    [SerializeField] private float maxTiltAngle = 4f;

    private float _minX = -8f;
    private float _maxX = 8f;
    private float _currentVelocityX = 0f;
    private Vector3 _baseScale;
    private float _scaleBounceTimer = 0f;

    private void Start()
    {
        _baseScale = transform.localScale;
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

        // Handle keyboard input (Arrows or A/D)
        float targetInput = 0f;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            {
                targetInput -= 1f;
            }
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            {
                targetInput += 1f;
            }
        }

        // Smooth acceleration / deceleration
        float targetVelocity = targetInput * moveSpeed;
        _currentVelocityX = Mathf.MoveTowards(_currentVelocityX, targetVelocity, acceleration * Time.deltaTime);

        // Position clamping
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + _currentVelocityX * Time.deltaTime, _minX, _maxX);
        transform.position = pos;

        // Dynamic banking / tilt effect when steering
        float tiltZ = -(_currentVelocityX / moveSpeed) * maxTiltAngle;
        transform.rotation = Quaternion.Euler(0f, 0f, tiltZ);

        // Catch bounce animation decay
        if (_scaleBounceTimer > 0f)
        {
            _scaleBounceTimer -= Time.deltaTime * 5f;
            float factor = Mathf.Sin(_scaleBounceTimer * Mathf.PI);
            transform.localScale = new Vector3(_baseScale.x * (1f + factor * 0.15f), _baseScale.y * (1f - factor * 0.15f), _baseScale.z);
        }
        else
        {
            transform.localScale = _baseScale;
        }
    }

    /// <summary>
    /// Visual bounce effect when an item is collected.
    /// </summary>
    public void OnItemCaught(bool isCoin)
    {
        _scaleBounceTimer = 1f;
    }
}
