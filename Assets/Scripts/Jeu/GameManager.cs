using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Le chef d'orchestre de la partie, le délégué de la classe, que dis-je le Thomas Desaunay du GD
// Il compte les vies, l'XP et le temps, ouvre les écrans d'upgrade, de défaite et de victoire
// Il est l'alpha et l'oméga le premier et le dernier le commencement et la fin 
// Amen
public class GameManager : MonoBehaviour
{
    public static GameManager
        instance; // on la declare en static pour que tout les scipt puisse le récuperer facilement, il est UNIQUE
    // en gros public -> access ouvert, static -> ne dépend pas de la classe (singleton donc unique), GameManager -> on donne la ref de la classe, instance -> le nom de la variable

    [Header("Monde")] [Tooltip("Largeur et hauteur du monde (en unités). La caméra en voit environ 19 x 11.")]
    public Vector2 tailleDuMonde = new Vector2(50f, 30f);

    [Header("Vies")] public int viesMax = 4;

    [Header("Progression (la barre dans la barre des tâches)")]
    [Tooltip("XP à gagner pour remplir la barre et finir le niveau")]
    public int xpPourFinir = 150;

    [Tooltip("Paliers d'upgrade : 0 = barre vide, 1 = barre pleine. Dans l'ordre croissant !")]
    public float[] paliers = { 0.05f, 0.15f, 0.30f, 0.45f, 0.60f, 0.75f, 0.9f }; // Par defaut

    [Header("Objets de la scène")] public Joueur joueur;
    public EcranUpgrade ecranUpgrade;
    public GameObject ecranGameOver;
    public Text texteGameOver;
    public GameObject ecranVictoire;
    public Image cursor;
    public float tempInvincibilité = 3f;
    
    public bool isInvincible = false;
    float finClignotement;
    // ces variables sont lues par les autres scripts (HUD...) mais n'ont pas besoin d'apparaître dans l'Inspector
    [HideInInspector] public int vies;
    [HideInInspector] public int xp;
    [HideInInspector] public float tempsEcoule;
    [HideInInspector] public int popupsFermees;
    [HideInInspector] public bool partieFinie;
    [HideInInspector] public Image dossier;
    [HideInInspector]
    public int
        upgradesEnAttente; // paliers franchis dont on n'a pas encore choisi l'upgrade (un malus en ajoute un aussi)

    [HideInInspector] public float lagHorizontal; // la force du malus de lag à l'écran (0 = pas de lag)
    [HideInInspector] public float tempsImmobilitéJoueur; // le temps d'immobilité pour le malus Immobile
    [HideInInspector] public float tempsImmobilitéUpgrade; // le temps d'immobilité pour le malus Malware
    [HideInInspector] public float vitesseMultiplier; // la vitesse multiplié à la vitesse du popup pour le malus Vitesse
    [HideInInspector] public bool immobileActif; // pour voir si le malus Immobile est activé
    [HideInInspector] public bool malwareActif; // pour voir si le malus Malware est activé
    [HideInInspector] public bool vitesseActif; // pour voir si le malus Vitesse est activé
    



    int prochainPalier = 0; // numéro du prochain palier à atteindre
    
    [Header("Onde de choc")] /// Jolis header pour que mein Fuhrer ne pete pas les plombs
    public float rayonOnde = 8f;
    public float dureeOnde = 0.25f;
    public float distanceRecul = 5f;
    public float dureeRecul = 0.3f;

    void Awake()
    {
        instance = this;
        vies = viesMax;
        Time.timeScale = 1f; // au cas où on relance la partie depuis un écran en pause
        dossier = joueur.imageJoueur;
    }

    void Update()
    {
        // Time.deltaTime vaut 0 quand le jeu est en pause (Time.timeScale = 0) -> le chrono s'arrête tout seul
        tempsEcoule += Time.deltaTime;

        // on donne au shader d'écran le temps réel : le CRT reste vivant même quand le jeu est en pause
        Shader.SetGlobalFloat("_TempsEcran", Time.unscaledTime);
        // pas de lag pendant les pauses sinon on ne pourrait plus lire l'écran d'upgrade
        Shader.SetGlobalFloat("_LagHorizontal", Time.timeScale > 0f ? lagHorizontal : 0f);
        
        // refresh la couleur du dossier
        bool clignote = Time.time < finClignotement && (int)(Time.time * 10) % 2 == 0; // (int) sert a sassurer que la valeur du calcul va sortir en entier
        dossier.color = clignote ? Color.red : Color.white; // pour select la couleur entre rouge et blanc celon ci il clignote
    }

    // en quittant la scène ou le mode Play, le lag ne doit pas rester à l'écran
    void OnDestroy()
    {
        Shader.SetGlobalFloat("_LagHorizontal", 0f);
    }

    // remplissage de la barre entre 0 et 1
    public float Progression()
    {
        return Mathf.Clamp01((float)xp / xpPourFinir);
    }

    // appelé par une popup quand elle est fermée
    public void PopupFermee(int xpGagnee)
    {
        if (partieFinie) return;

        popupsFermees++;
        xp += xpGagnee;

        // A-t-on franchi un (ou plusieurs) paliers ?
        while (prochainPalier < paliers.Length && Progression() >= paliers[prochainPalier])
        {
            prochainPalier++;
            upgradesEnAttente++;
        }

        if (Progression() >= 1f) Victoire();
        else OuvrirUpgradeSiBesoin();
    }

    void OuvrirUpgradeSiBesoin()
    {
        if (upgradesEnAttente > 0 && !ecranUpgrade.gameObject.activeSelf)
        {
            upgradesEnAttente--;
            Time.timeScale = 0f; // met le jeu en pause
            ecranUpgrade.Ouvrir();
        }
    }

    // appelé par l'écran d'upgrade une fois le choix fait
    public void UpgradeChoisie()
    {
        Time.timeScale = 1f;
        OuvrirUpgradeSiBesoin(); // s'il reste un palier en attente, on rouvre l'écran
    }

    // appelé par le joueur quand une popup le touche
    public void PerdreUneVie()
    {
        if (partieFinie) return;
        if (isInvincible) return;
        vies--;
        finClignotement = Time.time + tempInvincibilité; //on set le temps de fin du clignotement a temps actuel + 0.5 (en gros sa va clignoter 0.5s)
        if (vies <= 0)
        {
            GameOver();
            return;
        }
        StartCoroutine(OndeDeChoc());
        StartCoroutine(BecomeTemporarilyInvincible());
    }

    


// ta perdu gros noob
    void GameOver()
    {
        partieFinie = true;
        Time.timeScale = 0f;
        texteGameOver.text = "*  Temps de survie : " + TempsFormate() + "\n*  Popups fermées : " + popupsFermees;
        ecranGameOver.SetActive(true);
    }

    // gg mon bg de gd
    void Victoire()
    {
        partieFinie = true;
        Time.timeScale = 0f;
        ecranVictoire.SetActive(true);
    }

    // branché sur les boutons "Redémarrer" et "Rejouer" : recharge la scène
    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Le temps écoulé au format hh:mm
    public string TempsFormate()
    {
        int secondes = (int)tempsEcoule;
        return (secondes / 60).ToString("00") + ":" + (secondes % 60).ToString("00");
    }
    private IEnumerator BecomeTemporarilyInvincible()
    {
        Debug.Log("Invincible");
        isInvincible = true;

        yield return new WaitForSeconds(tempInvincibilité);

        isInvincible = false;
        Debug.Log("Pas invincible");
    }
    void MethodThatTriggersInvulnerability()
    {
        if (!isInvincible)
        {
            StartCoroutine(BecomeTemporarilyInvincible());
        }
    }
    void Knockback()
    {
        
    }
    IEnumerator OndeDeChoc()
    {
        Vector3 centre = joueur.transform.position;
        Popup[] popups = FindObjectsByType<Popup>(FindObjectsSortMode.None);
        bool[] touchees = new bool[popups.Length];
        // le cercle visible
        LineRenderer cercle = new GameObject("Onde").AddComponent<LineRenderer>();
        cercle.material = new Material(Shader.Find("Sprites/Default"));
        cercle.startColor = cercle.endColor = Color.violetRed;
        cercle.widthMultiplier = 0.2f;
        cercle.loop = true;
        cercle.positionCount = 48;
        cercle.sortingOrder = 100;
        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / dureeOnde);
            float rayon = rayonOnde * t;
            for (int i = 0; i < cercle.positionCount; i++)
            { float a = i * Mathf.PI * 2f / cercle.positionCount; 
                cercle.SetPosition(i, centre + new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * rayon);
            }

            for (int i = 0; i < popups.Length; i++)
            { if (touchees[i] || popups[i] == null) continue;
                Vector2 ecart = popups[i].transform.position - centre;
                if (ecart.magnitude > rayon) continue;
                touchees[i] = true;
                Vector2 direction = ecart.sqrMagnitude > 0.001f ? ecart.normalized : Vector2.up;
                StartCoroutine(Repousser(popups[i].transform, direction));
            }
            yield return null;
        }

        Destroy(cercle.material);
        Destroy(cercle.gameObject);
    }

    IEnumerator Repousser(Transform cible, Vector2 direction)
    {
        float t = 0f, avant = 0f;
        while (t < 1f && cible != null)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / dureeRecul);
            float apres = 1f - (1f - t) * (1f - t); // rapide puis freine
            cible.position += (Vector3)(direction * distanceRecul * (apres - avant));
            avant = apres;
            yield return null;
        }
    }
}
