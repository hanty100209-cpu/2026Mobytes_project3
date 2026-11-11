using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AgentRenderer : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    
    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

     public void Flipx(float x)
     {
            if (x < 0)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else if(x > 0)
                transform.eulerAngles = new Vector3(0, 0, 0);
     }
}
