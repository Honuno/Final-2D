using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;

    public GameObject _requiredItem;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.
        _requiredItem = itemObject;

        if (_requiredItem != null && _itemImage != null)
        {
            SpriteRenderer itemSpriteRenderer = _requiredItem.GetComponent<SpriteRenderer>();
            if (itemSpriteRenderer != null)
            {
                _itemImage.sprite = itemSpriteRenderer.sprite;
            }
        }
        // Change our item sprite to the itemObject's SpriteRenderer's sprite.

    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        // Change our checkbox sprite to the filled checkbox version.
        if (_checkImage != null && _filledCheckSprite != null)
        {
            _checkImage.sprite = _filledCheckSprite;
        }
    }

}