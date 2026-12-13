using UnityEngine;

public class TowerGhost_HTY : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField] private SpriteRenderer _towerSr;
    private Vector3? originalScale;

    public void ShowSkill(Sprite sprite, Vector3 center, Vector2Int area)
    {
        if (!sprite) return;
        transform.position = center;
        if (_sr.sprite == sprite && gameObject.activeSelf) return;
        originalScale ??= _sr.transform.localScale;
        _towerSr.sprite = null;
        _sr.sprite = sprite;
        var size = sprite.bounds.size;
        float scale = Mathf.Min(area.x / size.x, area.y / size.y);
        var parentScale = transform.lossyScale;
        _sr.transform.localScale = new Vector3(scale / parentScale.x, scale / parentScale.y, 1f);
        gameObject.SetActive(true);
    }

    public void ShowGhost()
    {
        transform.position= new Vector3Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        gameObject.SetActive(true);
    }

    public void ChangeImage(Sprite sprite)
    {
        _sr.sprite = sprite;
    }
    public void TowerImage(Sprite sprite)
    {
        _towerSr.sprite = sprite;
    }

    public void HideGhost()
    {
        if (originalScale.HasValue)
        {
            _sr.transform.localScale = originalScale.Value;
            originalScale = null;
        }
        _sr.sprite = null;
        _towerSr.sprite = null;
        gameObject.SetActive(false);
        transform.position = Vector2.zero;
    }
}
