using TMPro;
using UnityEngine;

public class Point : MonoBehaviour
{
    [SerializeField] private TMP_Text pointText;

    public void Initialize(int value)
    {
        pointText.text = value.ToString();
    }
}