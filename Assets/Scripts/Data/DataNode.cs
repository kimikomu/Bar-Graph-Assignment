using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DataNode : MonoBehaviour
{
    [SerializeField] public int data;
    [SerializeField] public DataNode next;
    [SerializeField] public DataNode previous;

    public DataNode(int data)
    {
        this.data = data;
        next = null;
        previous = null;
    }
}
