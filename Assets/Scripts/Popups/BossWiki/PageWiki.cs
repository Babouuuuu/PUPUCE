using UnityEngine;
using UnityEngine.UI;

// une page du boss Wikipedia
// POUR AJOUTER UNE PAGE : en dupliquer une dans le prefab, changer ses textes, son image et ses liens (voir LienWiki),
// puis l'ajouter a la liste "Pages" du BossWiki, et mettre un lien vers elle dans une autre page
public class PageWiki : MonoBehaviour
{
    [Tooltip("Le nom affiché quand c'est la page a trouver")]
    public string nom;
    public Image image;
    public LienWiki[] liens;

    [HideInInspector] public int distance; // le nombre de clics jusqu'a la page a trouver (calculé par BossWiki)
}
