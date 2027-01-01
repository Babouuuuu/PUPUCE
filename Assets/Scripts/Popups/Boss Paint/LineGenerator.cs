using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// le dessin du boss Paint : on colorie directement les pixels d'une image, comme dans le vrai Paint
public class LineGenerator : MonoBehaviour
{
    // une couleur de la palette
    [System.Serializable]
    public class Couleur
    {
        public Toggle bouton;
        public Color couleur = Color.red;
        [HideInInspector] public bool utilisee; // true quand le joueur a dessiné avec
    }

    public Couleur[] couleurs;
    [Tooltip("La feuille blanche sur laquelle on dessine")]
    public Image feuille;
    [Tooltip("Le nombre de pixels de la feuille en largeur et en hauteur")]
    public int taille = 100;
    [Tooltip("En pixels de la feuille")]
    public int rayonPinceau = 3;

    Texture2D dessin;
    bool dessinait; // true si on dessinait déja a la frame d'avant -> on relie les deux points
    Vector2 dernierPoint;

    void Start()
    {
        // une image toute blanche, rien que pour cette fenêtre
        dessin = new Texture2D(taille, taille);
        dessin.filterMode = FilterMode.Point; // de gros pixels bien nets
        for (int x = 0; x < taille; x++)
        {
            for (int y = 0; y < taille; y++) dessin.SetPixel(x, y, Color.white);
        }
        dessin.Apply(); // les SetPixel ne se voient qu'après un Apply

        feuille.sprite = Sprite.Create(dessin, new Rect(0, 0, taille, taille), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        if (PeutDessiner() == false)
        {
            dessinait = false;
            return;
        }

        Vector2 point = PointSurLaFeuille();
        if (dessinait == false) dernierPoint = point; // début d'un trait

        Couleur choisie = CouleurChoisie();
        if (choisie != null)
        {
            Tracer(dernierPoint, point, choisie.couleur);
            choisie.utilisee = true;
        }

        dernierPoint = point;
        dessinait = true;
    }

    // on regarde si la souris est dans le rectangle de la feuille, sans passer par les colliders :
    // avec eux on ne pouvait plus dessiner quand le boss était bloqué par Clippy ou BlueScreenGuy
    bool PeutDessiner()
    {
        if (Time.timeScale == 0f) return false; // écran d'upgrade ouvert
        if (Mouse.current == null || Mouse.current.leftButton.isPressed == false) return false;
        return RectTransformUtility.RectangleContainsScreenPoint(feuille.rectTransform, Mouse.current.position.ReadValue(), Camera.main);
    }

    // la position de la souris en pixels de la feuille : (0,0) = en bas a gauche
    Vector2 PointSurLaFeuille()
    {
        RectTransform zone = feuille.rectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(zone, Mouse.current.position.ReadValue(), Camera.main, out Vector2 position);
        float x = (position.x - zone.rect.xMin) / zone.rect.width; // entre 0 et 1
        float y = (position.y - zone.rect.yMin) / zone.rect.height;
        return new Vector2(x, y) * taille;
    }

    Couleur CouleurChoisie()
    {
        foreach (Couleur couleur in couleurs)
        {
            if (couleur.bouton.isOn) return couleur;
        }
        return null;
    }

    // un trait = plein de ronds collés les uns aux autres, comme ça il n'y a pas de trou même si la souris va vite
    void Tracer(Vector2 debut, Vector2 fin, Color couleur)
    {
        int nombreDeRonds = Mathf.CeilToInt(Vector2.Distance(debut, fin)) + 1;
        for (int i = 1; i <= nombreDeRonds; i++)
        {
            Rond(Vector2.Lerp(debut, fin, (float)i / nombreDeRonds), couleur);
        }
        dessin.Apply();
    }

    void Rond(Vector2 centre, Color couleur)
    {
        int centreX = Mathf.RoundToInt(centre.x);
        int centreY = Mathf.RoundToInt(centre.y);
        for (int x = -rayonPinceau; x <= rayonPinceau; x++)
        {
            for (int y = -rayonPinceau; y <= rayonPinceau; y++)
            {
                if (x * x + y * y > rayonPinceau * rayonPinceau) continue; // dans le carré mais pas dans le rond
                if (centreX + x < 0 || centreX + x >= taille || centreY + y < 0 || centreY + y >= taille) continue; // hors de la feuille
                dessin.SetPixel(centreX + x, centreY + y, couleur);
            }
        }
    }

    // true quand le joueur a utilisé toutes les couleurs (voir InterractionPaint)
    public bool ToutesLesCouleursUtilisees()
    {
        foreach (Couleur couleur in couleurs)
        {
            if (couleur.utilisee == false) return false;
        }
        return true;
    }
}
