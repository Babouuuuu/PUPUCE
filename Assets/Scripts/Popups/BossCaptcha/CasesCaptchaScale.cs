using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CasesCaptchaScale : MonoBehaviour
{
    public Image imageCase;
    public Color originalColor;
    public Toggle toggleCase;
    
    void Start()
    {
        toggleCase = gameObject.GetComponent<Toggle>();
        imageCase = gameObject.GetComponent<Image>();
        originalColor = imageCase.color;
    }

    public void ColorCase()
    {
        if (toggleCase.isOn == true) imageCase.color = Color.skyBlue;
        else imageCase.color = originalColor;
    }
}
