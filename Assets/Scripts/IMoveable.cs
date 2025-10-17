using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface IMoveable
{
    public UnityEvent OnMove { get; set; }
    public void Move();
}
