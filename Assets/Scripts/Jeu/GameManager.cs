using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    public Vector2 tailleDuMonde = new Vector2(35f, 21f);

    [Header("Vies")] public int viesMax = 4;

    [Header("Progression (la barre dans la barre des tâches)")]
    [Tooltip("XP à gagner pour remplir la barre et finir le niveau")]
    public int xpPourFinir = 150;

    [Tooltip("Paliers d'upgrade : 0 = barre vide, 1 = barre pleine. Dans l'ordre croissant !")]
    public float[] paliers = { 0.05f, 0.15f, 0.30f, 0.45f, 0.60f, 0.75f, 0.9f }; // Par defaut

    // un niveau = un SpawnerPopups (ses popups, ses boss, son rythme) et l'XP a gagner pour le finir
    [System.Serializable]
    public class Niveau
    {
        public string nom;
        [Tooltip("L'objet de la scène avec les popups et les boss de ce niveau. A laisser désactivé : le GameManager active seulement celui du niveau joué")]
        public SpawnerPopups spawner;
        [Tooltip("Remplace 'Xp Pour Finir'")]
        public int xpPourFinir = 300;
        [Tooltip("La couleur du fond d'écran : blanc = l'image normale, plus c'est foncé plus le fond est sombre")]
        [ColorUsage(false)] public Color couleurDuFond = Color.white; // false -> pas de transparence a régler ici
    }

    [Header("Niveaux")]
    [Tooltip("Vide = pas de niveaux, on utilise le SpawnerPopups de la scène (Scene Test)")]
    public Niveau[] niveaux = new Niveau[0];
    [Tooltip("Le niveau joué quand on lance la scène directement dans Unity (1, 2, 3...). Quand on passe par le menu, c'est lui qui choisit")]
    public int numeroNiveau = 1;
    public static int niveauChoisi = 0; // rempli par le menu, 0 = on n'est pas passé par le menu

    [Header("Objets de la scène")] public Joueur joueur;
    public EcranUpgrade ecranUpgrade;
    public GameObject ecranGameOver;
    public Text texteGameOver;
    public GameObject ecranVictoire;
    public Image cursor;
    public SpriteRenderer fondEcran;
    public float tempInvincibilité = 3f;
    
    public bool isInvincible = false;
    float finClignotement;
    // ces variables sont lues par les autres scripts (HUD...) mais n'ont pas besoin d'apparaître dans l'Inspector
    [HideInInspector] public int vies;
    [HideInInspector] public int xp;
    [HideInInspector] public float tempsEcoule;
    [HideInInspector] public int popupsFermees;
    [HideInInspector] public int clics; // les clics gauches du joueur (pas ceux des upgrades), affichés a la fin du niveau
    [HideInInspector] public bool partieFinie;
    [HideInInspector] public bool malusAccepte; // true dès qu'on accepte un malus dans cette partie (pour un achievement)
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
    [Tooltip("Un boss ne disparaît pas quand il nous touche -> il recule plus loin que les autres, sinon il revient tout de suite")]
    public float distanceReculBoss = 10f;
    public float dureeRecul = 0.3f;

    // appelé tout seul par Unity a chaque lancement du jeu (ou du mode Play) -> on oublie le niveau choisi la fois d'avant
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void OublierNiveauChoisi()
    {
        niveauChoisi = 0;
    }

    void Awake()
    {
        instance = this;
        vies = viesMax;
        Time.timeScale = 1f; // au cas où on relance la partie depuis un écran en pause
        dossier = joueur.imageJoueur;
        if (niveaux.Length > 0) PreparerNiveau();
    }

    // allume les popups et les boss du niveau joué, et éteint ceux des autres niveaux
    void PreparerNiveau()
    {
        if (niveauChoisi > 0) numeroNiveau = niveauChoisi;
        numeroNiveau = Mathf.Clamp(numeroNiveau, 1, niveaux.Length);

        for (int i = 0; i < niveaux.Length; i++)
        {
            niveaux[i].spawner.gameObject.SetActive(i == numeroNiveau - 1); // le niveau 1 est la case 0 de la liste
        }
        xpPourFinir = niveaux[numeroNiveau - 1].xpPourFinir;

        // on garde la transparence déjà réglée sur le fond d'écran (a = alpha), on change seulement sa couleur
        Color couleur = niveaux[numeroNiveau - 1].couleurDuFond;
        couleur.a = fondEcran.color.a;
        fondEcran.color = couleur;
    }

    void Update()
    {
        // Time.deltaTime vaut 0 quand le jeu est en pause (Time.timeScale = 0) -> le chrono s'arrête tout seul
        tempsEcoule += Time.deltaTime;

        if (!partieFinie && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) clics++;

        // on donne au shader d'écran le temps réel : le CRT reste vivant même quand le jeu est en pause
        Shader.SetGlobalFloat("_TempsEcran", Time.unscaledTime);
        // pas de lag pendant les pauses sinon on ne pourrait plus lire l'écran d'upgrade
        Shader.SetGlobalFloat("_LagHorizontal", Time.timeScale > 0f ? lagHorizontal : 0f);
        
        // refresh la couleur du dossier
        bool clignote = Time.time < finClignotement && (int)(Time.time * 10) % 2 == 0; // (int) sert a sassurer que la valeur du calcul va sortir en entier
        dossier.color = clignote ? Color.red : Color.white; // pour select la couleur entre rouge et blanc celon ci il clignote

        // fin du niveau : la barre est pleine ET tous les boss sont battus (timeScale = 0 -> on attend que l'écran d'upgrade soit fermé)
        if (!partieFinie && Time.timeScale > 0f && Progression() >= 1f && SpawnerPopups.instance.TousLesBossBattus()) Victoire();
    }

    // en quittant la scène ou le mode Play, le lag ne doit pas rester à l'écran
    void OnDestroy()
    {
        Shader.SetGlobalFloat("_LagHorizontal", 0f);
    }

    // la vitesse d'une popup, plus rapide si on a pris le malus Vitesse
    public float AvecMalusVitesse(float vitesse)
    {
        if (vitesseActif) return vitesse * vitesseMultiplier;
        return vitesse;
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

        OuvrirUpgradeSiBesoin(); // la victoire se vérifie dans Update, parce qu'il faut aussi avoir battu les boss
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
        Sons.Jouer("ViePerdue");
        StartCoroutine(OndeDeChoc());
        StartCoroutine(BecomeTemporarilyInvincible());
    }

    


// ta perdu gros noob
    void GameOver()
    {
        partieFinie = true;
        Time.timeScale = 0f;
        texteGameOver.text = "*  Temps de survie : " + TempsFormate() + "\n*  Popups fermées : " + popupsFermees + "\n*  Clics : " + clics;
        ecranGameOver.SetActive(true);
        Sons.Jouer("GameOver");
    }

    // gg mon bg de gd
    void Victoire()
    {
        partieFinie = true;
        Time.timeScale = 0f;
        ecranVictoire.SetActive(true);

        // on débloque le niveau suivant : sa popup apparaîtra dans le menu (voir PopupMenu)
        if (numeroNiveau >= PlayerPrefs.GetInt("NiveauDebloque", 1))
        {
            PlayerPrefs.SetInt("NiveauDebloque", numeroNiveau + 1);
            PlayerPrefs.Save();
        }

        if (malusAccepte == false) Achievementmanager.Reussir("SansMalus");
    }

    // Une position au hasard autour du joueur, pour les upgrades qui apparaissent toutes seules (tornade, téléporteur...)
    // elle est toujours à l'écran ET dans le monde, là où le joueur peut aller
    // zoneExclusion : jamais dans ce carré autour du joueur (moitié du côté) / marge : la distance à garder avec les bords
    public Vector2 PositionAutourDuJoueur(float zoneExclusion, float marge)
    {
        Camera cam = Camera.main;
        Vector2 centre = joueur.transform.position; // la caméra suit le joueur avec un peu de retard, mais elle finit toujours centrée sur lui
        float limiteX = cam.orthographicSize * cam.aspect - marge;
        float limiteY = cam.orthographicSize - marge;

        // les bords de l'écran, ou ceux du monde quand l'écran dépasse (le monde est centré en 0,0)
        float gauche = Mathf.Max(centre.x - limiteX, -tailleDuMonde.x / 2f + marge);
        float droite = Mathf.Min(centre.x + limiteX, tailleDuMonde.x / 2f - marge);
        float bas = Mathf.Max(centre.y - limiteY, -tailleDuMonde.y / 2f + marge);
        float haut = Mathf.Min(centre.y + limiteY, tailleDuMonde.y / 2f - marge);

        // si le carré est plus haut que l'écran, on garde quand même une petite bande en haut et en bas
        float exclusionY = Mathf.Min(zoneExclusion, limiteY - 0.1f);

        // un point au hasard de chaque côté du joueur, seulement s'il y a la place (contre un mur il n'y en a pas)
        List<Vector2> positions = new List<Vector2>();
        if (haut > centre.y + exclusionY) positions.Add(new Vector2(Random.Range(gauche, droite), Random.Range(centre.y + exclusionY, haut)));
        if (bas < centre.y - exclusionY) positions.Add(new Vector2(Random.Range(gauche, droite), Random.Range(bas, centre.y - exclusionY)));
        if (gauche < centre.x - zoneExclusion) positions.Add(new Vector2(Random.Range(gauche, centre.x - zoneExclusion), Random.Range(bas, haut)));
        if (droite > centre.x + zoneExclusion) positions.Add(new Vector2(Random.Range(centre.x + zoneExclusion, droite), Random.Range(bas, haut)));

        if (positions.Count == 0) return centre; // aucune place nulle part (monde minuscule) -> sur le joueur
        return positions[Random.Range(0, positions.Count)];
    }

    // branché sur les boutons "Redémarrer" et "Rejouer" : recharge la scène
    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // branché sur le bouton "Menu" de l'écran de victoire : le niveau suivant vient d'y apparaître
    public void RetourMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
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
    // l'onde de choc sans perdre de vie, pour les upgrades (voir Teleporteur)
    public void LancerOndeDeChoc()
    {
        StartCoroutine(OndeDeChoc());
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
        float distance = distanceRecul;
        if (cible.GetComponentInParent<Boss>() != null) distance = distanceReculBoss;

        float t = 0f, avant = 0f;
        while (t < 1f && cible != null)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / dureeRecul);
            float apres = 1f - (1f - t) * (1f - t); // rapide puis freine
            cible.position += (Vector3)(direction * distance * (apres - avant));
            avant = apres;
            yield return null;
        }
    }
}
