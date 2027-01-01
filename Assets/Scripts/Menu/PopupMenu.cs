using System.Collections.Generic;
using UnityEngine;

//les popup du menu jouable (Niveau 1, Options, Crédits, Quitter...) : elle avance vers le joueur comme celles du jeu
public class PopupMenu : MonoBehaviour
{
    // la liste des popups du menu affichées comme Popup.list
    public static List<PopupMenu> list = new List<PopupMenu>();

    public enum TypeDePopup { Niveau, Options, Quitter, Credits }

    [Header("Ce que fait la popup")]
    public TypeDePopup type;
    [Tooltip("Seulement pour un niveau : son numéro. La popup n'apparaît que si ce niveau est débloqué")]
    public int numeroNiveau = 1;
    [Tooltip("Seulement pour un niveau : le nom de la scène a lancer (elle doit être dans les Build Profiles). Vide = niveau pas encore prêt, la popup reste cachée")]
    public string nomScene;

    [Header("Paramètres")]
    public float vitesse = 0.8f;
    public MenuJouable menu;

    Rigidbody2D rb;
    Vector2 positionDeDepart;

    void OnEnable() { list.Add(this); }
    void OnDisable() { list.Remove(this); }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        positionDeDepart = transform.position;

        if (type == TypeDePopup.Niveau && EstDebloque() == false) gameObject.SetActive(false);
    }

    // le niveau 1 est toujours débloqué, les autres le sont en gagnant le niveau d'avant (voir Victoire dans GameManager)
    bool EstDebloque()
    {
        return numeroNiveau <= PlayerPrefs.GetInt("NiveauDebloque", 1) && nomScene != "";
    }

    void FixedUpdate()
    {
        // peutBouger est a false pendant le tuto et les options -> les popups attendent aussi
        if (menu.joueur.peutBouger == false)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // avance vers le joueur
        Vector2 versLeJoueur = menu.joueur.transform.position - transform.position;
        rb.linearVelocity = versLeJoueur.normalized * vitesse;
    }

    // pour le l'activation au contact
    void OnTriggerEnter2D(Collider2D autre)
    {
        if (autre.GetComponent<Joueur>() != null) Activer();
    }

    public void Activer()
    {
        if (menu.joueur.peutBouger == false) return; // tuto, options ou crédits déjà ouverts

        if (type == TypeDePopup.Niveau) menu.LancerNiveau(nomScene, numeroNiveau);
        else if (type == TypeDePopup.Options) menu.OuvrirOptions();
        else if (type == TypeDePopup.Quitter) menu.Quitter();
        else if (type == TypeDePopup.Credits) menu.OuvrirCredits();
    }

    // pour re tp a sa place
    public void RetourAuDepart()
    {
        rb.position = positionDeDepart;
    }
}
