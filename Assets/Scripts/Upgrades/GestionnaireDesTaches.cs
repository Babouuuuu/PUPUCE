using System.Collections;
using UnityEngine;

//toutes les X secondes il s'ouvre sur la popup qui a le plus d'interactions restantes ET LA TUE
public class GestionnaireDesTaches : MonoBehaviour
{
    [Tooltip("Secondes entre deux fins de tâche")]
    public float delai = 8f;
    [Tooltip("Secondes pendant lesquelles on voit la fenêtre sur la popup avant qu'elle se ferme")]
    public float dureeAffichage = 0.7f;
    [Tooltip("Un boss ne se ferme pas d'un coup : il fait seulement ce nombre d'interactions")]
    public int interactionsContreUnBoss = 3;

    SpriteRenderer sprite;
    Popup cible;
    float prochaineFois; // 0 au début -> il sert dès qu'on vient de l'installer
    float heureDeLaFin;  // le moment où la popup visée se ferme

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sprite.enabled = false;
    }

    void Update()
    {
        if (Time.deltaTime <= 0f) return; // jeu en pause

        //  pas de cible (ou le joueur l'a fermer avant nous) -> on attend notre tour et on en cherche une autre
        if (cible == null)
        {
            sprite.enabled = false;
            if (Time.time < prochaineFois) return;

            cible = TrouverUnePopup();
            if (cible == null) return; // aucune popup à l'ecran

            sprite.enabled = true;
            heureDeLaFin = Time.time + dureeAffichage;
        }

        transform.position = cible.transform.position; // la fenêtre reste sur la popup qui avance

        if (Time.time >= heureDeLaFin)
        {
            FinDeTache();
            cible = null;
            sprite.enabled = false;
            prochaineFois = Time.time + delai - dureeAffichage;
            // malus Malware
            if (GameManager.instance.malwareActif) prochaineFois += GameManager.instance.tempsImmobilitéUpgrade;
        }
    }

    void FinDeTache()
    {
        if (cible.GetComponentInParent<Boss>() != null)
        {
            StartCoroutine(AgirSurUnBoss(cible));
            return;
        }

        cible.interactionsRestantes = 1; // la prochaine interaction sera donc la dernière
        cible.Interaction();
    }

    // comme si une souris autonome agissait plusieurs fois dessus avec une petite pause entre chaque, parce que certains boss affichent une nouvelle page après une interaction (le Captcha)
    IEnumerator AgirSurUnBoss(Popup boss)
    {
        for (int i = 0; i < interactionsContreUnBoss; i++)
        {
            if (boss == null) yield break; // il est battu, on arrête
            boss.Action();
            yield return new WaitForSeconds(0.2f);
        }
    }

    // la popup a l'écran avec le plus d'interactions restantes (si plusieurs en ont autant, la plus proche du joueur)
    Popup TrouverUnePopup()
    {
        Vector2 joueur = GameManager.instance.joueur.transform.position;
        Popup laPire = null;
        float distanceDeLaPire = 0f;

        foreach (Popup popup in Popup.list)
        {
            if (EstALEcran(popup) == false) continue;

            float distance = Vector2.Distance(joueur, popup.transform.position);
            bool plusLongue = laPire == null || popup.interactionsRestantes > laPire.interactionsRestantes;
            bool pareilMaisPlusProche = laPire != null && popup.interactionsRestantes == laPire.interactionsRestantes && distance < distanceDeLaPire;
            if (plusLongue || pareilMaisPlusProche)
            {
                laPire = popup;
                distanceDeLaPire = distance;
            }
        }
        return laPire;
    }

    bool EstALEcran(Popup popup)
    {
        Vector2 point = Camera.main.WorldToViewportPoint(popup.transform.position); // (0,0) = en bas à gauche de l'écran, (1,1) = en haut à droite
        return point.x > 0f && point.x < 1f && point.y > 0f && point.y < 1f;
    }
}
