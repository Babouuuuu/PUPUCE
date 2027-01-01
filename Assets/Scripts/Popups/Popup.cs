using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ba c les popup quoi... jsp quoi dire de plus en gros c la classe mère, 
// toutes les popup se base dessus donc c ici quon va coder tout les comportements commun a toutes les popup
public class Popup : MonoBehaviour
{
    // la liste de toutes les popups actuellement en vie (utilisée par les souris et Clippy pour trouver une cible)
    public static List<Popup> list = new List<Popup>(); //on défini donc une list qui ne contiendra que des objets popup et qui est unique au jeu

    [Header("Paramètres")]
    public float vitesse = 0.8f;
    public int interactionsNecessaires = 1; // pour plus tard les popup avec plusieurs interactions
    public int xp = 1; // la progression quelle donne

    [Header("Visuels")]
    public RectTransform fenetre;
    [Tooltip("Le fond de la popup -> elle s'assombrit quand Clippy le petit filou bloque la popup")]
    public Image fond;
    public Text titre;

    // utilisés par les souris et Clippy pour ne pas viser tous la même popup (en gros on les definie a True quand deja cibler par le type)
    public bool cibleeParUneSouris;
    public bool cibleeParClippy;
    public bool cibleeParZipBombe;
    [HideInInspector] public bool bloquee;

    [HideInInspector] public int interactionsRestantes;
    [HideInInspector] public bool interactionSpeciale; // pour les popup qui ont un comportement spécial (genre le logo DVD ou les souris)
    [HideInInspector] public string titreDeBase;
    Color couleurDuFond;
    Rigidbody2D rb;
    PopupAutonome autonome; //seulement sur les popups qui se déplacent toutes seules
    float finBlocage;
    float finTremblement;
    Vector2 attraction; // ce que la tornade ajoute au déplacement de la popup

    // OnEnable / OnDisable -> appelés quand l'objet apparaît / disparaît pour les ajouter ou les virer de la list
    void OnEnable() { list.Add(this); }
    void OnDisable() { list.Remove(this); }

    void Start()
    {
        // au start on initialise les variables des components et parametres
        rb = GetComponent<Rigidbody2D>();
        autonome = GetComponent<PopupAutonome>();
        interactionsRestantes = interactionsNecessaires;
        titreDeBase = titre.text;
        couleurDuFond = fond.color;
        MettreAJourTitre();
    }

    void FixedUpdate()
    {
        if (bloquee) return; // si la popup a le statut bloquee alors elle skip le deplacement

        // avance vers le joueur  sauf si c une popups autonomes
        Vector2 direction = GameManager.instance.joueur.transform.position - transform.position;
        if (autonome != null) direction = autonome.direction;
        // le malus Vitesse est appliqué ici et pas dans le Start pour que les popups déja a l'écran accélèrent aussi
        rb.linearVelocity = direction.normalized * GameManager.instance.AvecMalusVitesse(vitesse) + attraction;
        attraction = Vector2.zero; // la tornade la redonne à chaque pas de physique tant que la popup est dans son rayon
    }

    void Update()
    {
        if (bloquee && Time.time >= finBlocage) Debloquer(); // on update le statut de blocage

        // tremblement de la fenêtre (on bouge seulement l'image, pas la popup)
        // 0.04 = la taille du tremblement dans le monde. On divise par l'échelle du parent car elle change d'une popup a l'autre :
        // 0.01 pour une popup normale, mais 1 pour les boss Paint et Wikipedia (sans ça leur fenêtre sautait a l'autre bout de l'écran)
        if (Time.unscaledTime < finTremblement) fenetre.anchoredPosition = Random.insideUnitCircle * 0.04f / fenetre.parent.lossyScale.x;
        else fenetre.anchoredPosition = Vector2.zero;
    }

    // pour les click des souris autonomes et les contacts du logo DVD : comme un vrai joueur, ils ne font qu'UNE interaction a la fois
    // elle renvoie le temps pendant lequel la souris doit rester appuyée sur la popup (0 = un simple clic)
    public float Action()
    {
        // popup a cases : la souris coche une seule case (ou clique sur "Suivant" si tout est bon)
        InteractionCases cases = GetComponentInChildren<InteractionCases>();
        if (cases != null)
        {
            cases.ActionSouris();
            return 0f;
        }

        // boss Captcha : pareil, une étape a la fois (robot, une case, "Suivant")
        InteractionCasesBoss captcha = GetComponentInChildren<InteractionCasesBoss>();
        if (captcha != null)
        {
            captcha.ActionSouris();
            return 0f;
        }

        // boss Wikipedia : un clic = un lien vers la bonne page
        BossWiki wiki = GetComponentInChildren<BossWiki>();
        if (wiki != null)
        {
            wiki.ActionSouris();
            return 0f;
        }

        // boss Paint : on ne sait pas dessiner -> on clique juste sur "Finish" (ça ne valide que si le joueur a mis toutes les couleurs)
        InterractionPaint paint = GetComponentInChildren<InterractionPaint>();
        if (paint != null)
        {
            paint.CliquerFinish();
            return 0f;
        }

        // bouton a maintenir : la souris reste appuyée le temps qu'il faut
        InteractionMaintenir maintenir = GetComponentInChildren<InteractionMaintenir>();
        if (maintenir != null)
        {
            maintenir.AppuyerParUneSouris();
            return maintenir.duree;
        }

        // slider : la souris le fait glisser jusqu'au bout petit a petit
        InteractionSlider slider = GetComponentInChildren<InteractionSlider>();
        if (slider != null)
        {
            slider.GlisserParUneSouris();
            return slider.dureeGlissementSouris;
        }

        // bouton fuyant : tant qu'il peut encore s'enfuir, la souris le rate
        BoutonFuyant boutonFuyant = GetComponentInChildren<BoutonFuyant>();
        if (boutonFuyant != null && boutonFuyant.Fuir()) return 0f;

        // sinon c'est une popup a bouton -> un clic = une interaction (WinRAR (5) demandera donc 5 clics)
        Interaction();
        return 0f;
    }

    // l'élément sur lequel la prochaine Action va agir (la case, le bouton, la poignée du slider...)
    // la souris va dessus au lieu du milieu de la fenêtre -> il faut garder le même ordre que dans Action
    public Transform ElementVise()
    {
        InteractionCases cases = GetComponentInChildren<InteractionCases>();
        if (cases != null) return cases.ElementVise();

        InteractionCasesBoss captcha = GetComponentInChildren<InteractionCasesBoss>();
        if (captcha != null) return captcha.ElementVise();

        BossWiki wiki = GetComponentInChildren<BossWiki>();
        if (wiki != null) return wiki.ElementVise();

        InterractionPaint paint = GetComponentInChildren<InterractionPaint>();
        if (paint != null) return TrouverBouton(paint, "CliquerFinish");

        // le script est directement sur le bouton a maintenir
        InteractionMaintenir maintenir = GetComponentInChildren<InteractionMaintenir>();
        if (maintenir != null) return maintenir.transform;

        // la poignée du slider : elle avance pendant que la souris glisse, donc la souris la suit
        InteractionSlider slider = GetComponentInChildren<InteractionSlider>();
        if (slider != null && slider.slider.handleRect != null) return slider.slider.handleRect;

        // popup a bouton (le bouton fuyant compris) -> le bouton qui ferme la popup
        return TrouverBouton(this, "Interaction");
    }

    // cherche dans la popup le bouton dont le OnClick (réglé dans l'Inspector) appelle cette méthode de ce script
    // ex : TrouverBouton(this, "Interaction") -> le bouton qui ferme la popup (et pas le faux bouton qui la fait trembler)
    // GetComponentsInChildren ne renvoie que les objets actifs -> on trouve seulement un bouton affiché
    public Transform TrouverBouton(Object script, string nomMethode)
    {
        foreach (Button bouton in GetComponentsInChildren<Button>())
        {
            // un OnClick peut appeler plusieurs méthodes, on les regarde toutes
            for (int i = 0; i < bouton.onClick.GetPersistentEventCount(); i++)
            {
                if (bouton.onClick.GetPersistentTarget(i) == script && bouton.onClick.GetPersistentMethodName(i) == nomMethode)
                {
                    return bouton.transform;
                }
            }
        }
        return transform; // pas trouvé -> on vise le milieu de la fenêtre comme avant
    }

    // branchée sur les boutons (OnClick) dans l'Inspector et appelée par les scripts d'interaction (les souris et le logo DVD passent par Action)
    public void Interaction()
    {
        if (interactionsRestantes <= 0) return; // déjà fermée -> précaution parce que on sais jamais
    
        interactionsRestantes--;
        interactionSpeciale = true; // pour les popup qui ont un comportement spécial
        if (interactionsRestantes <= 0)
        {
            GameManager.instance.PopupFermee(xp); //on envoi l'xp pour la progression
            Sons.Jouer("PopupFermee");
            Destroy(gameObject); // et on supprime la popup
        }
        else
        {
            MettreAJourTitre();
            Sons.Jouer("Interaction");
        }
    }

    // mauvaise action (faux bouton, cases encore cochées ou dautres truc quon verra plus tard) -> la fenêtre tremble
    public void Trembler()
    {
        Sons.Jouer("Erreur");
        finTremblement = Time.unscaledTime + 0.3f; // comme le clignotement et le reste on fonctionne en définissant le temps de fin de leffet pour mieux supporter les pauses et eviter la casse
    }

    // pour faire spawn une autre popup a partir de celle ci (pour des ennemis qui sont chiant ou jsp quoi)
    public void Reproduction()
    {
        Trembler();
        SpawnerPopups.instance.FaireApparaitrePres(transform.position);
    }

    // appelé par Clippy -> Une popup "Static" ne bouge plus et bloque les autres comme un mur
    public void Bloquer(float duree)
    {
        if (bloquee == false) Sons.Jouer("Blocage"); // BlueScreenGuy rappelle Bloquer en continu, on ne joue le son qu'au début
        bloquee = true;
        finBlocage = Time.time + duree;
        rb.bodyType = RigidbodyType2D.Static;
        fond.color = Color.gray; // fenêtre assombrie, comme une fenêtre inactive
    }

    // appelé pour mettre fin au bloquage
    void Debloquer()
    {
        bloquee = false;
        cibleeParClippy = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        fond.color = couleurDuFond;
    }

    // appelé par la tornade -> la popup est attirée en plus de son déplacement normal
    public void Attirer(Vector2 force)
    {
        if (bloquee) return; // une popup bloquée par Clippy ne bouge plus
        attraction += force;
    }

    // fonction pour supprimer la popup
    public void Detruire()
    {
        interactionsRestantes = 0;
        Destroy(gameObject);
    }

    // bon je vais pas expliquer celle la 
    void MettreAJourTitre()
    {
        // pour les popups a plusieurs interactions -> on affiche combien il en reste ex: "WinRAR (3)"
        if (interactionsNecessaires > 1) titre.text = titreDeBase + " (" + interactionsRestantes + ")";
    }
}
