using UnityEngine;
using UnityEngine.UI;

// interaction "faire glisser le slider jusqu'au bout".
public class InteractionSlider : MonoBehaviour
{
    public Popup popup;
    public Slider slider;
    [Tooltip("Temps que met une souris autonome pour faire glisser le slider jusqu'au bout")]
    public float dureeGlissementSouris = 1f;

    bool glisseParUneSouris;

    // appelée par une souris autonome (via Popup.Action)
    public void GlisserParUneSouris()
    {
        glisseParUneSouris = true;
    }

    void Update()
    {
        // la souris fait avancer le slider petit a petit (de 0 a 1 en dureeGlissementSouris secondes)
        if (glisseParUneSouris) slider.value += Time.deltaTime / dureeGlissementSouris;

        if (slider.value >= 0.99f)
        {
            slider.value = 0f; // on remet à zéro (utile pour les popups a plusieurs interactions)
            glisseParUneSouris = false; // la souris a fini son interaction
            popup.Interaction();
        }
    }
}
