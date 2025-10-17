using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

public class DataSet : MonoBehaviour
{
    [SerializeField] public List<DataNode> nodes;
    [SerializeField] private List<int> setData;
    [SerializeField] public DataNode dataNode;
    [SerializeField] public Material selectedMaterial;
    
    private DataNode _selectedNode;
    private int _dataCount;
    private int _middleIndex;
    private bool _nodeSelected;
 
    private void Awake()
    {
        _dataCount = setData.Count;

        for (int i = 0; i < _dataCount; i++)
        {
            DataNode node = Instantiate(this.dataNode, transform);
            node.name = $"Node {i}";
            node.data = setData[i];
            nodes.Add(node);
        }
    }

    private void Start()
    {
        for (int i = 0; i < _dataCount; i++)
        {
            if (i > 0)
            {
                nodes[i].previous = nodes[i - 1];
            }
            if (i < _dataCount - 1)
            {
                nodes[i].next = nodes[i + 1];
            }
            
            var indexGo = nodes[i].transform.GetChild(0).gameObject;
            var dataGo = nodes[i].transform.GetChild(1).gameObject;
            var box = nodes[i].GetComponent<BoxCollider>();
            
            DataNodeVisuals visual = nodes[i].gameObject.GetComponentInChildren<DataNodeVisuals>();
            visual.SetIndexText(i);
            visual.SetDataText(nodes[i].data);
            visual.SetColor(i, false);
            visual.transform.localScale = new Vector3(1f, nodes[i].data, 1f);
            box.size = visual.transform.localScale;
            dataGo.transform.position = new Vector3(dataGo.transform.position.x, (nodes[i].data / 2f), dataGo.transform.position.z);
            indexGo.transform.position = new Vector3(indexGo.transform.position.x, (-nodes[i].data / 2f) - 0.68f, indexGo.transform.position.z);
        }
        
        _middleIndex = nodes.Count / 2;
        if (_middleIndex % 2 == 1)
        {
            _middleIndex--;
        }
        
        UpdateSetPosition();
    }
    
    private void UpdateSetPosition()
    {
        nodes[_middleIndex].transform.localPosition = new Vector3(0, (nodes[_middleIndex].data / 2f) - 1f, 0);
        
        for (int i = _middleIndex - 1; i >= 0; i--)
        {
            float leftXPos = nodes[i + 1].transform.localPosition.x - 1;
            nodes[i].transform.localPosition = new Vector3(leftXPos, (nodes[i].data / 2f) - 1f, 0);
        }

        for (int i = _middleIndex + 1; i < _dataCount; i++)
        {
            float rightXPos = nodes[i - 1].transform.localPosition.x + 1;
            nodes[i].transform.localPosition = new Vector3(rightXPos, (nodes[i].data / 2f) - 1f, 0);
        }
    }
    
    
    public void SelectNodeAtIndex(int targetIndex)
    {
        if (!_nodeSelected)
        {
            TakeNodeAtIndex(targetIndex);
        }
        else
        {
            ReturnNodeAtIndex(targetIndex);
        }
    }

    private void TakeNodeAtIndex(int targetIndex)
    {
        _nodeSelected = true;
        _selectedNode = nodes[targetIndex];
        
        if (targetIndex - 1 > 0)
        {
            nodes[targetIndex - 1].next = _selectedNode.next;
        }
        
        if (targetIndex + 1  < nodes.Count)
        {
            nodes[targetIndex + 1].previous = _selectedNode.previous;
        }
        
        _selectedNode.previous = null;
        _selectedNode.next = null;
        nodes.RemoveAt(targetIndex);
        
        // DataNodeVisuals visual = nodes[targetIndex].gameObject.GetComponentInChildren<DataNodeVisuals>();
        // visual.SetColor(targetIndex, true);
        
        _selectedNode.transform.localPosition = new Vector3( _selectedNode.transform.localPosition.x, _selectedNode.transform.localPosition.y, _selectedNode.transform.localPosition.z - 2);
        
        _selectedNode.gameObject.GetComponent<BoxCollider>().enabled = false;
        
        _dataCount--;

        UpdateSetPosition();
    }

    private void ReturnNodeAtIndex(int returnTargetIndex)
    {
        _nodeSelected = false;
        
        if (returnTargetIndex - 1 > 0)
        {
            nodes[returnTargetIndex - 1].next = _selectedNode;
            _selectedNode.previous = nodes[returnTargetIndex - 1];
        }
        
        if (returnTargetIndex + 1  < nodes.Count)
        {
            nodes[returnTargetIndex + 1].previous = _selectedNode;
            _selectedNode.next =  nodes[returnTargetIndex + 1];
        }
        
        nodes.Insert(returnTargetIndex, _selectedNode);
        
        _selectedNode.transform.localPosition = nodes[returnTargetIndex].transform.localPosition;
        _selectedNode.gameObject.GetComponent<BoxCollider>().enabled = true;
        _dataCount++;

        UpdateSetPosition();
    }
    
    // Debug
    private void WriteLinkedList()
    {
        DataNode current = nodes[0];
        while (current != null)
        {
            Debug.Log((current.data).ToString());
            current = current.next;
        }
    }
}
