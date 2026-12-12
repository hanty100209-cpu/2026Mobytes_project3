using UnityEngine;

public class TowerGhost_HTY : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField] private SpriteRenderer _towerSr;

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
        _sr.sprite = null;
        _towerSr.sprite = null;
        gameObject.SetActive(false);
        transform.position = Vector2.zero;
    }
}
