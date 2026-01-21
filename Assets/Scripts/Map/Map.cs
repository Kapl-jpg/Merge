using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Map: MonoBehaviour
{
    [SerializeField] private List<Image> fields;
    
    private Dictionary<Image, FieldData> _fieldValue;
    
    public Dictionary<Image, FieldData> fieldValue => _fieldValue;

    private void Start()
    {
        _fieldValue = new Dictionary<Image, FieldData>();
        
        foreach (var field in fields)
        {
            var data = new FieldData
            {
                value = 0
            };
            
            _fieldValue[field] = data;
        }
    }

    public void SetFieldValue(Image image, FieldData data)
    {
        _fieldValue[image] = data;
    }
}