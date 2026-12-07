using UnityEngine;

// Add an enum to represent an item's rarity.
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
    // Add a member variable to represent this item's rarity.
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _explosionClip;
    [SerializeField] private ItemRarity _rarity = ItemRarity.Common;
    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked.
        _wasKicked = true;

        if (_rigidbody != null)
        {
            _rigidbody.AddForce(force, ForceMode2D.Impulse);
        }

        
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
        if (_wasKicked)
        {
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        if (_gameController != null)
        {
            _gameController.Kicked(gameObject, _rarity);
        }
        
        if (_audioSource != null && _explosionClip != null)
        {
            AudioSource.PlayClipAtPoint(_explosionClip, transform.position);
        }
        
        if (_explosionVfxPrefab != null) 
        {
            Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);  
        }


        Destroy(gameObject);
        // Destroy this item.
    }
    
}
