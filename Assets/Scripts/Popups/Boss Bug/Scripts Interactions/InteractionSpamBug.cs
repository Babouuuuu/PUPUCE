using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class InteractionSpamBug : MonoBehaviour
{
    public Text titre;
    [HideInInspector] public string titreDeBase;
    public int nombreClics = 4;
    public Popup popup;

    void Start()
    {
        titreDeBase  = titre.text;
        titre.text = titreDeBase + " (" + nombreClics + ")";
    }

    public void Spam()
    {
        nombreClics--;
        if (nombreClics <= 0)
        {
            popup.Interaction();
            gameObject.SetActive(false);
        }
        else
        {
            titre.text = titreDeBase + " (" + nombreClics + ")";
        }
    }
}
