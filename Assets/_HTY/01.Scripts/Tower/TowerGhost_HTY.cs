using UnityEngine;

public class TowerGhost_HTY : MonoBehaviour
{
    public Transform _ghostTrm;

    private void Awake()
    {
        _ghostTrm = transform;
    }

    public void ShowGhost()
    {
        _ghostTrm.position= new Vector3Int((int)Utility_HTY.Instance._pointerPos.x, (int)Utility_HTY.Instance._pointerPos.y);
        gameObject.SetActive(true);
    }

    public void HideGhost()
    {
        gameObject.SetActive(false);
        _ghostTrm.position = Vector2.zero;
    }
}
