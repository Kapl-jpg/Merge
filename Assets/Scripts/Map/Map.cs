using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Map: MonoBehaviour
{
    [SerializeField] private List<Image> fields;
    
    private Dictionary<Image, int> _fieldValue;

    private void Start()
    {
        _fieldValue = new Dictionary<Image, int>();
        
        foreach (var field in fields)
        {
            _fieldValue[field] = 0;
        }
    }
}