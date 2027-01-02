using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// interaction "garder le bouton enfoncé pendant X secondes"
// IPointerDownHandler et IPointerUpHandler : grâce à eux, Unity appelle OnPointerDown / OnPointerUp quand on appuie / relâche le clic sur cet objet (UNITY BON CHIEN)
public class InteractionMaintenir : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // reference du parent
    public Popup popup;
    public float duree = 1.2f;
    public Image jauge;

    bool appuye;
    bool appuyeParUneSouris; // une souris autonome reste appuyée dessus jusqu'a ce que la jauge soit pleine
    float tempsAppuye;

    public void OnPointerDown(PointerEventData eventData)
    {
        appuye = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        appuye = false;
    }

    // appelée par une souris autonome (via Popup.Action)
    public void AppuyerParUneSouris()
    {
        appuyeParUneSouris = true;
    }

    void Update()
    {
        if (appuye) tempsAppuye += Time.deltaTime * FlecheRedo.VitesseMaintien(); // chaque flèche redo accélère le maintien du joueur
        else if (appuyeParUneSouris) tempsAppuye += Time.deltaTime; // pas de bonus pour les souris autonomes
        else tempsAppuye = 0f; // si on lache on recommence de 0

        jauge.fillAmount = tempsAppuye / duree;

        // quand le joueur (ou la souris) a fini
        if (tempsAppuye >= duree)
        {
            tempsAppuye = 0f;
            appuye = false; // il faudra relâcher et rappuyer pour l'interaction suivante
            appuyeParUneSouris = false; // pareil pour la souris : une seule interaction
            popup.Interaction();
        }
    }
}
