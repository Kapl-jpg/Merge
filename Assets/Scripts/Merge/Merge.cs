using UnityEngine;
using UnityEngine.UI;

public class Merge: MonoBehaviour
{
    [SerializeField] private Map map;
    [SerializeField] private Spawner spawner;

    private Point _touchPoint;
    
    private FieldData _touchField;
    private FieldData _releaseField;
    private Vector3 _pointOffset;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _touchField = GetTouchData();
            if (_touchField.value > 0)
            {
                _pointOffset = Input.mousePosition - _touchField.content.transform.position;
                
                _touchField.content.TryGetComponent(out Point point);
                _touchPoint = point;
                
                _touchPoint?.ChangeScale(true);
            }
        }

        if (_touchField.value > 0)
        {
            if (Input.GetMouseButton(0))
            {
                _touchField.content.transform.position = Input.mousePosition - _pointOffset;
            }

            if (Input.GetMouseButtonUp(0))
            {
                _touchPoint?.ChangeScale(false);
                _touchPoint = null;
                
                _releaseField = GetTouchData();
                TryMerge();
            }
        }
    }

    private void TryMerge()
    {
        if (CanMerge())
        {
            _touchField.content.gameObject.SetActive(false);
            _releaseField.content.gameObject.SetActive(false);
            
            map.SetFieldValue(GetField(_touchField), EmptyFieldData());
            spawner.SpawnFieldPoint(GetField(_releaseField), _releaseField.value + 1);
        }
        else
        {
            Reset();
        }
    }

    private bool CanMerge()
    {
        return _touchField.value > 0 && 
               _releaseField.value > 0 && 
               _touchField.value == _releaseField.value &&
               _touchField.content != _releaseField.content;
    }

    private void Reset()
    {
        _touchField.content.transform.position = GetField(_touchField).transform.position;

        _touchField = EmptyFieldData();
        _releaseField = EmptyFieldData();
    }

    private FieldData GetTouchData()
    {
        var mousePos = Input.mousePosition;
        
        foreach (var fieldData in map.fieldValue)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                fieldData.Key.rectTransform, 
                mousePos, 
                null,
                out Vector2 localPoint);

            if (fieldData.Key.rectTransform.rect.Contains(localPoint))
            {
                return fieldData.Value;
            }
        }
        
        return EmptyFieldData();
    }

    private FieldData EmptyFieldData()
    {
        return new FieldData{ content = null, value = 0};
    }

    private Image GetField(FieldData data)
    {
        foreach (var fieldData in map.fieldValue)
        {
            if (fieldData.Value.content == data.content)
            {
                return fieldData.Key;
            }
        }
        return null;
    }
}