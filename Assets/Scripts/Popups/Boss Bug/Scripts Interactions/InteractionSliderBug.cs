using UnityEngine;
using UnityEngine.UI;

public class InteractionSliderBug : MonoBehaviour
{
    public Slider slider;
    public Popup popup;

    void Update()
    {
        if (slider.value >= 0.99f)
        {
            popup.Interaction();
            slider.gameObject.SetActive(false);
        }
    }
}
