using UnityEngine;
using UnityEngine.UI;

// la popup qui revend le dessin que le joueur a fait pendant le boss Paint
public class MasterpieceArt : MonoBehaviour
{
    public static Sprite chefDoeuvre; // rempli par InterractionPaint quand le boss est battu

    public Image image;

    void Start()
    {
        if (chefDoeuvre != null) image.sprite = chefDoeuvre;
    }
}
