using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public enum ItemType
    {
        Coin,
        Bomb
    }

    [SerializeField] private ItemType itemType = ItemType.Coin;
    [SerializeField] private float fallSpeed = 4.5f;
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private float destroyY = -6f;

    public void Initialize(ItemType type, float speed)
    {
        itemType = type;
        fallSpeed = speed;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);

        if (itemType == ItemType.Coin)
        {
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }

        if (transform.position.y < destroyY)
        {
            if (itemType == ItemType.Coin && GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            if (itemType == ItemType.Coin)
            {
                GameManager.Instance.AddScore();
            }
            else
            {
                GameManager.Instance.LoseLife();
            }
        }

        // Trigger squash / bounce on player catcher
        var player = other.GetComponent<PlayerCatcher>();
        if (player != null)
        {
            player.OnItemCaught(itemType == ItemType.Coin);
        }

        Destroy(gameObject);
    }
}
