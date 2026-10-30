using UnityEngine;

public class TowerGhost_HTY : MonoBehaviour
{
    public void ShowGhost()
    {
        transform.position= new Vector3Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        gameObject.SetActive(true);
    }

    public void HideGhost()
    {
        gameObject.SetActive(false);
        transform.position = Vector2.zero;
    }
}
