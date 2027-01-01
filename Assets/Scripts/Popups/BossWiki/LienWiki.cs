using UnityEngine;
using UnityEngine.UI;

// un lien dans une page du boss Wikipedia : c'est un bouton transparent posé sur un mot bleu de la description
// (le mot est écrit en bleu dans le texte avec <color=#005CFF>le mot</color>)
public class LienWiki : MonoBehaviour
{
    public BossWiki wiki;
    [Tooltip("La page qui s'ouvre quand on clique")]
    public PageWiki page;
    public Button bouton;

    // branchée sur le OnClick du bouton
    public void Cliquer()
    {
        wiki.OuvrirPage(page);
    }

    // pour aider le joueur : le lien reste coloré même sans passer la souris dessus
    public void Surligner(Color couleur)
    {
        ColorBlock couleurs = bouton.colors;
        couleurs.normalColor = couleur;
        bouton.colors = couleurs;
    }
}
