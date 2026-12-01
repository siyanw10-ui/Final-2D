using UnityEngine;

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private ItemRarity _rarity;

    public ItemRarity Rarity => _rarity;

    private bool _wasKicked;
    private bool _hasExploded;
    private GameController _gameController;

    private void Start()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    public void Kick(Vector3 force)
    {
        if (_wasKicked)
        {
            return;
        }

        _wasKicked = true;

        _rigidbody.AddForce(
            new Vector2(force.x, force.y),
            ForceMode2D.Impulse
        );

        _gameController.Kicked(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_wasKicked && !_hasExploded)
        {
            Explode();
        }
    }

    private void Explode()
    {
        _hasExploded = true;

        if (_explosionVfxPrefab != null)
        {
            GameObject explosion = Instantiate(
                _explosionVfxPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(explosion, 2f);
        }

        Destroy(gameObject);
    }
}