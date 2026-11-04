    using System;
    using DG.Tweening;
    using UnityEngine;

public class UIMove_JCY : MonoBehaviour
{
    [SerializeField] private RectTransform rect;
    [SerializeField] private bool isDisplay = false;
    
    [Header("Y랑 X 목표값")]
    [SerializeField] private float xValue;
    [SerializeField] private float yValue;

    [Header("지속시간")]
    [SerializeField] private float duration;

    private void Awake()
    {
        if (rect == null)
        {
            rect = GetComponent<RectTransform>();
        }
    }

    public void Move()
    {
        if (isDisplay)
        {
            isDisplay = false;
            rect.DOAnchorPos(new Vector2(rect.anchoredPosition.x - xValue ,rect.anchoredPosition.y - yValue) , duration);
        }
        else
        {
            isDisplay = true;
            rect.DOAnchorPos(new Vector2(rect.anchoredPosition.x + xValue ,rect.anchoredPosition.y + yValue) , duration);
        }
    }

}
