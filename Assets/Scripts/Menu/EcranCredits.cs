using UnityEngine;
using UnityEngine.UI;

// un poste des crédits, et les personnes écrites en dessous
[System.Serializable]
public class PosteCredit
{
    public string titre;
    [Tooltip("Un nom par ligne. Laisser vide pour ne mettre personne a ce poste")]
    [TextArea(4, 8)] public string noms;
}

// c pour les crédit 
// pour eviter d'avoir a tout mettre a la mains en text, la c plus simple et propre
public class EcranCredits : MonoBehaviour
{
    [Header("Textes")]
    [TextArea(5, 15)] public string debut;
    public PosteCredit[] listeDesPostes;
    [TextArea(5, 15)] public string fin;

    [Header("Objets")]
    [Tooltip("Rempli tout seul avec les textes au dessus")]
    public RectTransform texte;
    [Tooltip("La partie de la fenêtre où on voit le texte, ce qui dépasse est caché")]
    public RectTransform zone;
    [Tooltip("De combien de pixels le texte est déjà monté quand on ouvre les crédits (0 = il arrive par le bas)")]
    public float depart = 0f;

    float hauteur; // de combien de pixels le texte est monté
    bool fini; // true quand les crédits ont défilé jusqu'au bout

    void Awake()
    {
        string tout = debut;
        foreach (PosteCredit poste in listeDesPostes)
        {
            tout += "\n\n<size=32><color=#C8D8FF>" + poste.titre + "</color></size>";

            string noms = poste.noms.Trim(); // enleve les lignes vides en trop
            if (noms != "") tout += "\n" + noms; // si c'est vide, il n'y a personne a ce poste : on met juste le titre
        }
        tout += "\n\n" + fin;

        texte.GetComponent<Text>().text = tout;
    }

    // appelé par Unity quand le panneau s'ouvre
    void OnEnable()
    {
        hauteur = depart;
        fini = false;
    }

    void Update()
    {
        float distance = zone.rect.height + texte.rect.height;
        if (hauteur > distance)
        {
            // tout le texte est passé -> achievement (une seule fois par ouverture)
            if (fini == false) Achievementmanager.Reussir("Credits");
            fini = true;
            return;
        }

        float vitesse = (distance - depart) / Musique.instance.musiqueDesCredits.length; // px/s
        hauteur += vitesse * Time.unscaledDeltaTime;
        texte.anchoredPosition = new Vector2(0f, hauteur);
    }
}
