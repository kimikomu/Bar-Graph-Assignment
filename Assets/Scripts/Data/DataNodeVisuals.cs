using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DataNodeVisuals : MonoBehaviour
{
    [SerializeField] private DataNode node;
    [SerializeField] private TMP_Text dataText;
    [SerializeField] private TMP_Text indexText;
    [SerializeField] private List<Color> colors;

    private Material _mat;
    private Renderer _renderer;
    private int _index;

    public void SetIndexText(int index)
    {
        indexText.text = ((index + 1) * 10).ToString();
    }

    public void SetDataText(int data)
    {
        dataText.text = data.ToString();
    }
    
    public void SetColor(int index, bool selected)
    {
        _renderer = GetComponent<Renderer>();
        _mat = new Material(_renderer.material);
        int colorIndex = index % colors.Count;
        if (selected)
        {
            _mat.color = Color.yellow;
        }
        else
        {
            _mat.color = colors[colorIndex];
        }
        
        _renderer.material = _mat;
    }

    public Material GetMaterial()
    {
        return _mat;
    }
}
