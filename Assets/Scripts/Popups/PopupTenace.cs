using UnityEngine;

// a mettre sur une popup à plusieurs interactions pour pousser le joueur à la bloquer (Clippy, BlueScreenGuy)
// si elle est bloquée chaque interaction compte double
public class PopupTenace : MonoBehaviour
{
    public Popup popup;

    int restantesAvant; // pour voir si quelqu'un vient d'agir sur la popup

    void Update()
    {
        if (popup.interactionsRestantes == restantesAvant) return; // rien de nouveau

        bool vientDeBaisser = popup.interactionsRestantes < restantesAvant;
        if (vientDeBaisser && popup.bloquee) popup.Interaction(); // la deuxième, offerte par le blocage

        restantesAvant = popup.interactionsRestantes;
    }
}
