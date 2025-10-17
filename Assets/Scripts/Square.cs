using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Square : MonoBehaviour, IMoveable
{
    private RectTransform _rectTransform;
    private UnityEvent _onMove;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    public void OnMove()
    {
        _rectTransform.position = Input.mousePosition;
    }

    UnityEvent IMoveable.OnMove
    {
        get => _onMove;
        set => _onMove = value;
    }

    public void Move()
    {
        throw new System.NotImplementedException();
    }
}
