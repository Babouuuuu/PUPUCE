using UnityEngine;

// le visuel d'une pile de fenêtres d'erreur ->chaque interaction en ferme une
// le nombre de fenêtres c'est "Interactions Necessaires" dans le script Popup
public class PopupPile : MonoBehaviour
{
    public Popup popup;
    [Tooltip("Les fenêtres dessinées derrière celle de devant, de la plus proche à la plus lointaine")]
    public GameObject[] fenetresDerriere;

    void Update()
    {
        // celle de devant compte pour une s'il reste 3 interactions on en voit 2 derrière
        for (int i = 0; i < fenetresDerriere.Length; i++)
        {
            fenetresDerriere[i].SetActive(i < popup.interactionsRestantes - 1);
        }
    }
}
