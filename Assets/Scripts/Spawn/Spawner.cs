using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Map map;
    [SerializeField] private Image pointPrefab;
    [SerializeField] private GameObject parent;

    private List<Image> points;

    private void Start()
    {
        points = new List<Image>();
    }

    public void SpawnNewPoint()
    {
        var field = EmptyField();
        SpawnFieldPoint(field, 1);
    }

    public void SpawnFieldPoint(Image field, int value)
    {
        if (field)
        {
            var point = GetPoint();
            var fieldData = new FieldData
            {
                content = point,
                value = value
            };
            map.SetFieldValue(field, fieldData);

            point.TryGetComponent(out Point pointScript);
            pointScript.Initialize(value);
            point.rectTransform.anchoredPosition = field.rectTransform.anchoredPosition;
        }
    }

    private Image EmptyField()
    {
        foreach (var fieldData in map.fieldValue)
        {
            if (fieldData.Value.value == 0)
            {
                return fieldData.Key;
            }
        }

        return null;
    }

    private Image GetPoint()
    {
        foreach (var point in points)
        {
            if (!point.gameObject.activeInHierarchy)
            {
                point.gameObject.SetActive(true);
                return point;
            }
        }

        return InstantiatePoint();
    }

    private Image InstantiatePoint()
    {
        var point = Instantiate(pointPrefab, parent.transform, true);
        points.Add(point);
        return point;
    }
}