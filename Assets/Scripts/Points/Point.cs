using DG.Tweening;
using TMPro;
using UnityEngine;

public class Point : MonoBehaviour
{
    [SerializeField] private TMP_Text pointText;
    
    [SerializeField, Min(1f)] private float choseSize;
    [SerializeField] private float transitionTime;

    public void Initialize(int value)
    {
        pointText.text = value.ToString();
    }

    public void ChangeScale(bool increase)
    {
        transform.DOKill();
        
        if (increase)
        {
            transform.DOScale(Vector3.one * choseSize, transitionTime);
            transform.SetAsLastSibling();
        }
        else
        {
            transform.DOScale(Vector3.one, transitionTime);
        }
    }
}