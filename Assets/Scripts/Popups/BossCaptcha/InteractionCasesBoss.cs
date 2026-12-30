using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UI;

// interaction des case a coché
public class InteractionCasesBoss : MonoBehaviour
{
    public Popup popup;

    public Toggle[] casesV;
    public Toggle[] badCasesV;
    public Toggle[] casesC;
    public Toggle[] badCasesC;
    public Toggle[] casesG;
    public Toggle[] badCasesG;

    public BossCaptcha bossCaptcha;
    
    // branchée sur le OnClick du bouton "Suivant"
    public void CliquerSuivant()
    {
       
       if (bossCaptcha.captchaCar.activeInHierarchy == true)
        {
                // on parcours la liste des cases a coché pour verif si elle sont toutes cocher ou non
            foreach (Toggle caseACocher in casesV)
            {
                if (caseACocher.isOn == false)
                {
                    popup.Trembler(); // il reste une case décochée : raté !
                    Debug.Log("Manque case");
                    return;
               }
            }

        // on parcours la liste des cases a ne pas cocher pour verif si il y en a des cochés ou non
            foreach (Toggle caseAPasCocher in badCasesV)
            {
                if (caseAPasCocher.isOn)
                {
                    popup.Trembler(); // il y a une mauvaise case cochée : raté !
                    Debug.Log("badcases");
                    return;
                }
            }
        }
        else if (bossCaptcha.captchaDog.activeInHierarchy == true)
        {
                // on parcours la liste des cases a coché pour verif si elle sont toutes cocher ou non
            foreach (Toggle caseACocher in casesC)
            {
                if (caseACocher.isOn == false)
                {
                    popup.Trembler(); // il reste une case décochée : raté !
                    Debug.Log("Manque case");
                    return;
               }
            }

                    // on parcours la liste des cases a ne pas cocher pour verif si il y en a des cochés ou non
            foreach (Toggle caseAPasCocher in badCasesC)
            {
                if (caseAPasCocher.isOn)
                {
                    popup.Trembler(); // il y a une mauvaise case cochée : raté !
                    Debug.Log("badcases");
                    return;
                }
            }
        }
        else if (bossCaptcha.captchaGame.activeInHierarchy == true)
        {
                // on parcours la liste des cases a coché pour verif si elle sont toutes cocher ou non
            foreach (Toggle caseACocher in casesG)
            {
                if (caseACocher.isOn == false)
                {
                    popup.Trembler(); // il reste une case décochée : raté !
                    Debug.Log("Manque case");
                    return;
               }
            }

                    // on parcours la liste des cases a ne pas cocher pour verif si il y en a des cochés ou non
            foreach (Toggle caseAPasCocher in badCasesG)
            {
                if (caseAPasCocher.isOn)
                {
                    popup.Trembler(); // il y a une mauvaise case cochée : raté !
                    Debug.Log("badcases");
                    return;
                }
            }
        }        

        // validé si toutes cocher
        popup.Interaction();

        // On redécoche tout (utile pour les popups à plusieurs interactions)
        foreach (Toggle caseACocher in casesV) caseACocher.isOn = false;
        foreach (Toggle caseAPasCocher in badCasesV) caseAPasCocher.isOn = false;
        foreach (Toggle caseACocher in casesG) caseACocher.isOn = false;
        foreach (Toggle caseAPasCocher in badCasesG) caseAPasCocher.isOn = false;
        foreach (Toggle caseACocher in casesC) caseACocher.isOn = false;
        foreach (Toggle caseAPasCocher in badCasesC) caseAPasCocher.isOn = false;

        bossCaptcha.ResetCaptcha();
    }

    public void CliquerRobot()
    {
        bossCaptcha.captchaRobot.SetActive(false);
        bossCaptcha.StartCaptcha();
    }

    // appelée par une souris autonome ou le logo DVD (via Popup.Action) : ils ne font qu'UNE chose a la fois
    // -> cliquer sur "je ne suis pas un robot", sinon cocher / décocher une case de la grille affichée, sinon cliquer sur "Suivant"
    public void ActionSouris()
    {
        if (bossCaptcha.captchaRobot.activeInHierarchy == true)
        {
            CliquerRobot();
            return;
        }

        Toggle caseAChanger = CaseAChanger();
        if (caseAChanger != null) caseAChanger.isOn = !caseAChanger.isOn; // une case par clic
        else CliquerSuivant(); // tout est bon -> on valide
    }

    // l'endroit où la souris doit aller pour sa prochaine action (même ordre que ActionSouris)
    public Transform ElementVise()
    {
        if (bossCaptcha.captchaRobot.activeInHierarchy == true) return popup.TrouverBouton(this, "CliquerRobot");

        Toggle caseAChanger = CaseAChanger();
        if (caseAChanger != null) return InteractionCases.CarreDeLaCase(caseAChanger);
        return popup.TrouverBouton(this, "CliquerSuivant"); // seul le bouton "Suivant" de la grille affichée est trouvé
    }

    // la case a changer dans la grille qui est affichée (null si tout est bon)
    Toggle CaseAChanger()
    {
        if (bossCaptcha.captchaCar.activeInHierarchy == true) return InteractionCases.CaseAChanger(casesV, badCasesV);
        if (bossCaptcha.captchaDog.activeInHierarchy == true) return InteractionCases.CaseAChanger(casesC, badCasesC);
        if (bossCaptcha.captchaGame.activeInHierarchy == true) return InteractionCases.CaseAChanger(casesG, badCasesG);
        return null;
    }
}
