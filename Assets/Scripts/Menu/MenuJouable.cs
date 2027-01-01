using UnityEngine;
using UnityEngine.SceneManagement;

// le menu principal ou on peut se déplacer
public class MenuJouable : MonoBehaviour
{
    [Header("Objets de la scène")]
    public Joueur joueur;
    public MainMenuManager manager;
    [Tooltip("La popup du tuto, posée sur le joueur : on ferme les popups avec la souris")]
    public GameObject popupSouris;
    public GameObject panneauOptions;
    public GameObject panneauCredits;

    // static -> pour le garder en mémoire
    static bool tutoDejaVu;

    // appelé tout seul par Unity a chaque lancement du jeu (ou du mode Play) -> le tuto sera montré une fois
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void RemettreTuto()
    {
        tutoDejaVu = false;
    }

    void Start()
    {
        popupSouris.SetActive(false);
        panneauOptions.SetActive(false);
        panneauCredits.SetActive(false);

        if (tutoDejaVu == false)
        {
            joueur.peutBouger = false; // bloque aussi les popups du menu
            popupSouris.SetActive(true);
        }
    }

    // branchée sur le bouton de la popup du tuto pour libérer la bête
    public void FermerPopupSouris()
    {
        popupSouris.SetActive(false);
        tutoDejaVu = true;
        joueur.peutBouger = true;
    }

    // les méthodes en dessous sont appelées par les popups du menu
    public void LancerNiveau(string nomScene, int numeroNiveau)
    {
        GameManager.niveauChoisi = numeroNiveau;
        SceneManager.LoadScene(nomScene);
    }

    public void OuvrirOptions()
    {
        joueur.peutBouger = false; // plus rien ne bouge pendant qu'on est dans les options
        panneauOptions.SetActive(true);
    }

    // branchée sur le bouton "Oui gérard !!!" du panneau d'options
    public void FermerOptions()
    {
        panneauOptions.SetActive(false);
        ToutRemettreEnPlace();
    }

    public void OuvrirCredits()
    {
        joueur.peutBouger = false;
        panneauCredits.SetActive(true);
        Musique.LancerCredits();
    }

    // lier au bouton "Fermer" du panneau des crédits
    public void FermerCredits()
    {
        panneauCredits.SetActive(false);
        Musique.LancerMusiqueDeFond();
        ToutRemettreEnPlace();
    }

    // re tp toutes les popup a leur place
    void ToutRemettreEnPlace()
    {
        joueur.GetComponent<Rigidbody2D>().position = Vector2.zero;
        foreach (PopupMenu popup in PopupMenu.list) popup.RetourAuDepart();

        joueur.peutBouger = true;
    }

    public void Quitter()
    {
        manager.Quitter();
    }
}
