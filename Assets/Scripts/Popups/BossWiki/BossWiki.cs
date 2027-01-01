using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// le boss Wikipedia : il faut trouver UNE page en passant de lien en lien (les mots bleus)
// dès qu'on arrive sur la bonne page c'est gagné, pas besoin de valider
public class BossWiki : MonoBehaviour
{
    public Popup popup;
    [Tooltip("Toutes les pages (désactivées dans le prefab)")]
    public PageWiki[] pages;

    [Header("Difficulté")]
    [Tooltip("Le nombre de liens entre la première page et la page a trouver, par le chemin le plus court")]
    public int distanceDeDepart = 2;
    [Tooltip("Au bout de ce nombre de clics sans trouver, le bon lien est surligné pour aider")]
    public int clicsAvantAide = 5;
    public Color couleurAide = new Color(1f, 0.8f, 0f, 0.3f);

    [Header("L'accueil, avant de cliquer sur Commencer")]
    public GameObject accueil;
    public Image imageATrouver;
    public Text nomATrouver;

    [Header("En haut de la fenêtre, toujours affiché pendant la recherche")]
    public GameObject rappel;
    public Text nomDuRappel;

    PageWiki pageATrouver;
    PageWiki pageDeDepart;
    PageWiki pageOuverte; // null tant qu'on n'a pas cliqué sur "Commencer"
    int clics;
    bool trouvee;

    void Start()
    {
        // on tire la page a trouver, puis une page de départ a la bonne distance
        pageATrouver = pages[Random.Range(0, pages.Length)];
        CalculerDistances();
        pageDeDepart = ChoisirPageDeDepart();

        imageATrouver.sprite = pageATrouver.image.sprite;
        nomATrouver.text = pageATrouver.nom;
        nomDuRappel.text = pageATrouver.nom;
        rappel.SetActive(false);
    }

    // compte combien de liens il faut suivre depuis chaque page pour arriver a la page a trouver
    void CalculerDistances()
    {
        foreach (PageWiki page in pages) page.distance = 999; // 999 = on ne sait pas encore
        pageATrouver.distance = 0;

        // si une page a un lien vers une page a 2 clics, alors elle est a 3 clics
        // on recommence jusqu'a ce que plus rien ne change
        bool change = true;
        while (change)
        {
            change = false;
            foreach (PageWiki page in pages)
            {
                foreach (LienWiki lien in page.liens)
                {
                    if (lien.page.distance + 1 < page.distance)
                    {
                        page.distance = lien.page.distance + 1;
                        change = true;
                    }
                }
            }
        }
    }

    PageWiki ChoisirPageDeDepart()
    {
        List<PageWiki> possibles = new List<PageWiki>();
        foreach (PageWiki page in pages)
        {
            if (page.distance == distanceDeDepart) possibles.Add(page);
        }

        // aucune page a cette distance -> n'importe laquelle, sauf celle qu'on cherche
        if (possibles.Count == 0)
        {
            foreach (PageWiki page in pages)
            {
                if (page != pageATrouver) possibles.Add(page);
            }
        }
        return possibles[Random.Range(0, possibles.Count)];
    }

    // branchée sur le OnClick du bouton "Commencer"
    public void Commencer()
    {
        accueil.SetActive(false);
        rappel.SetActive(true);
        OuvrirPage(pageDeDepart);
    }

    // appelée par les liens (voir LienWiki)
    public void OuvrirPage(PageWiki page)
    {
        if (trouvee) return; // c'est déjà gagné, la fenêtre va se fermer

        if (pageOuverte != null)
        {
            pageOuverte.gameObject.SetActive(false);
            clics++;
        }
        pageOuverte = page;
        pageOuverte.gameObject.SetActive(true);

        if (pageOuverte == pageATrouver)
        {
            trouvee = true;
            nomDuRappel.text = "Trouvé !";
            Sons.Jouer("Reussite");
            Invoke("Gagner", 0.5f); // une demi seconde pour voir qu'on a trouvé
        }
        else if (clics >= clicsAvantAide)
        {
            LienUtile().Surligner(couleurAide);
        }
    }

    void Gagner()
    {
        popup.Interaction();
    }

    // le lien de la page ouverte qui rapproche de la page a trouver
    LienWiki LienUtile()
    {
        LienWiki meilleur = pageOuverte.liens[0];
        foreach (LienWiki lien in pageOuverte.liens)
        {
            if (lien.page.distance < meilleur.page.distance) meilleur = lien;
        }
        return meilleur;
    }

    // appelée par une souris autonome ou le logo DVD (via Popup.Action) : ils ne font qu'UN clic a la fois
    public void ActionSouris()
    {
        if (trouvee) return;
        if (pageOuverte == null) Commencer();
        else LienUtile().Cliquer();
    }

    // l'endroit où la souris doit aller pour son prochain clic
    public Transform ElementVise()
    {
        if (pageOuverte == null) return popup.TrouverBouton(this, "Commencer");
        if (trouvee) return transform;
        return LienUtile().transform;
    }
}
