using UnityEngine;
using UnityEngine.UI;

public class ImageWiki : MonoBehaviour
{
    public GameObject imageApparu;
    public Toggle toggleGrise;

    public void TrouverImage()
    {
        if (imageApparu == null | toggleGrise == null) return;
        imageApparu.SetActive(true);
        toggleGrise.isOn = true;
    }
}
