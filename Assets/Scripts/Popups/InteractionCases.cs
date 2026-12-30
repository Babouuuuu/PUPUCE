using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UI;

// interaction des case a coché
public class InteractionCases : MonoBehaviour
{
    public Popup popup;
    public Toggle[] cases;
    public Toggle[] badCases;
    
    // branchée sur le OnClick du bouton "Suivant"
    public void CliquerSuivant()
    {
        // on parcours la liste des cases a coché pour verif si elle sont toutes cocher ou non
        foreach (Toggle caseACocher in cases)
        {
            if (caseACocher.isOn == false)
            {
                popup.Trembler(); // il reste une case décochée : raté !
                Debug.Log("Manque case");
                return;
            }
        }

        // on parcours la liste des cases a ne pas cocher pour verif si il y en a des cochés ou non
        foreach (Toggle caseAPasCocher in badCases)
        {
            if (caseAPasCocher.isOn)
            {
                popup.Trembler(); // il y a une mauvaise case cochée : raté !
                Debug.Log("badcases");
                return;
            }
        }
        
        // validé si toutes cocher
        popup.Interaction();

        // On redécoche tout (utile pour les popups à plusieurs interactions)
        foreach (Toggle caseACocher in cases) caseACocher.isOn = false;
        foreach (Toggle caseAPasCocher in badCases) caseAPasCocher.isOn = false;
    }

    // appelée par une souris autonome ou le logo DVD (via Popup.Action) : ils ne font qu'UNE chose a la fois
    // -> cocher une bonne case, sinon décocher une mauvaise case, sinon cliquer sur "Suivant"
    public void ActionSouris()
    {
        Toggle caseAChanger = CaseAChanger(cases, badCases);
        if (caseAChanger != null) caseAChanger.isOn = !caseAChanger.isOn; // une case par clic : on la coche (ou on la décoche)
        else CliquerSuivant(); // tout est bon -> on valide
    }

    // l'endroit où la souris doit aller pour sa prochaine action -> la case a changer, sinon le bouton "Suivant"
    public Transform ElementVise()
    {
        Toggle caseAChanger = CaseAChanger(cases, badCases);
        if (caseAChanger != null) return CarreDeLaCase(caseAChanger);
        return popup.TrouverBouton(this, "CliquerSuivant");
    }

    // la case que la souris doit changer : une bonne case pas encore cochée, sinon une mauvaise case cochée
    // renvoie null si tout est déjà bon
    // static -> elle ne dépend d'aucune popup en particulier, le boss Captcha s'en sert aussi : InteractionCases.CaseAChanger(...)
    public static Toggle CaseAChanger(Toggle[] bonnesCases, Toggle[] mauvaisesCases)
    {
        foreach (Toggle caseACocher in bonnesCases)
        {
            if (caseACocher.isOn == false) return caseACocher;
        }

        foreach (Toggle caseAPasCocher in mauvaisesCases)
        {
            if (caseAPasCocher.isOn) return caseAPasCocher;
        }

        return null;
    }

    // le petit carré a cocher (le "Target Graphic" du Toggle) plutôt que toute la ligne avec le texte
    public static Transform CarreDeLaCase(Toggle laCase)
    {
        if (laCase.targetGraphic != null) return laCase.targetGraphic.transform;
        return laCase.transform;
    }
}
