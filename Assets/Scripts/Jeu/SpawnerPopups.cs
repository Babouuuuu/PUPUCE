using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

// gère l'apparition des popups, leurs fréquences type etc
public class SpawnerPopups : MonoBehaviour
{
    public static SpawnerPopups instance;

    // [System.Serializable] permet de voir et remplir cette petite classe dans l'Inspector
    [System.Serializable]
    public class TypeDePopup
    {
        public GameObject prefab;
        [Tooltip("La popup peut apparaître à partir de ce moment (en secondes)")]
        public float apparaitApres = 0f;
        [Range(0, 100)] public int chanceApparaitre = 100;
    }

    [System.Serializable]
    public class TypeBoss
    {
        public GameObject prefab;
        [Tooltip("Le boss spawn a partir de ce stade de progression (0-1)")]
        public float progression = 0f;
    }
    
    [System.Serializable]
    public class TypeUpgrade
    {
        public GameObject prefab;
        [Tooltip("Le boss spawn a partir de ce stade de progression (0-1)")]
        public float progression = 0f;
    }

    [Header("Popups normales")]
    [Tooltip("On peut en mettre une plusieurs fois dans la liste pour qu'elle apparaisse plus souvent")]
    public TypeDePopup[] popups;
    [Tooltip("Délai entre deux popups au début de la partie (secondes)")]
    public float delaiAuDebut = 1.2f;
    [Tooltip("Délai le plus court, atteint au bout de 'tempsPourDelaiMinimum' secondes")]
    public float delaiMinimum = 0.2f;
    [Tooltip("Le temps avant lequel on attend la fréquence max de spawn")]
    public float tempsPourDelaiMinimum = 300f;
    [Tooltip("On va éviter de bruler les pauvres petit pc de RUBIKA")]
    public int maxPopupsEnMemeTemps = 100;
    [Tooltip("On tire plusieurs endroits au hasard et on garde celui qui a le moins de popups autour")]
    public int endroitsAEssayer = 5;
    [Tooltip("Les popups comptées autour d'un endroit sont celles plus proches que ça")]
    public float rayonDeComptage = 7f;
    [Tooltip("La distance entre le bord de l'écran et le milieu de la popup qui apparaît. 1.5 = une popup normale est entièrement cachée, 0 = on en voit la moitié")]
    public float margeHorsEcran = 1.5f;

    [Header("Boss")]
    [Tooltip("La liste des boss avec le moment de progression a laquel ils spawn. Le dernier à 1 = il arrive quand la barre est pleine, c'est le boss de fin")]
    public TypeBoss[] boss;
    [Tooltip("Délai entre deux popups normales une fois la barre pleine (secondes) : moins de popups, pour laisser la place au boss de fin")]
    public float delaiBossDeFin = 1.5f;

    float prochainePopup = 1f;
    int numeroBoss = 0;
    //int numeroUpgrade = 0;
    int ordreAffichage = 10000; // chaque nouvelle popup s'affiche derrière les précédentes ducoup on laisse de la marge
    int ordreInvasion = 10001; // a la fin du niveau c'est l'inverse, elles s'empilent devant

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        GameManager jeu = GameManager.instance;

        float temps = GameManager.instance.tempsEcoule;

        if (temps >= prochainePopup && Popup.list.Count < maxPopupsEnMemeTemps)
        {
            FaireApparaitre(ChoisirPopupAuHasard(temps), PositionHorsEcran());

            // Le délai diminue petit à petit de delaiAuDebut vers delaiMinimum
            float avancement = temps / tempsPourDelaiMinimum; // 0 au début, 1 (ou plus) ensuite
            prochainePopup = temps + Mathf.Lerp(delaiAuDebut, delaiMinimum, avancement);

            // barre pleine = il ne reste que le boss de fin a battre -> on calme les popups normales sinon on ne le voit plus
            if (jeu.Progression() >= 1f) prochainePopup = temps + delaiBossDeFin;
        }


        // on fait spawn les boss
        if (numeroBoss < boss.Count() && jeu.Progression() >= boss[numeroBoss].progression)
        {
            FaireApparaitre(boss[numeroBoss].prefab, PositionHorsEcran());
            numeroBoss++;
            Sons.Jouer("Boss");
        }
    }

    // true quand tous les boss du niveau sont apparus et qu'il n'en reste plus un seul en vie (le GameManager s'en sert pour finir le niveau)
    public bool TousLesBossBattus()
    {
        return numeroBoss >= boss.Length && Boss.list.Count == 0;
    }

    public void FaireApparaitre(GameObject prefab, Vector2 position)
    {
        if (prefab == null) return;

        GameObject nouvelle = Instantiate(prefab, position, Quaternion.identity);
        nouvelle.GetComponentInChildren<Canvas>().sortingOrder = ordreAffichage;
        ordreAffichage--;
    }

    // pour l'invasion de la fin du niveau (voir EcranVictoire) : une popup du niveau n'importe où à l'écran devant toutes les autres
    public void FaireApparaitreALEcran()
    {
        GameObject prefab = ChoisirPopupAuHasard(GameManager.instance.tempsEcoule);
        if (prefab == null) return;

        Vector2 position = Camera.main.ViewportToWorldPoint(new Vector2(Random.value, Random.value)); // (0,0) = en bas à gauche de l'écran, (1,1) = en haut à droite
        GameObject nouvelle = Instantiate(prefab, position, Quaternion.identity);
        Canvas canvas = nouvelle.GetComponentInChildren<Canvas>();
        if (canvas != null) canvas.sortingOrder = ordreInvasion; // une horde n'a pas de Canvas, elle fait apparaître ses popups elle-même
        ordreInvasion++;
    }

    // punition quand on clique sur le mauvais bouton : une popup surgit à côté (du côté opposé au joueur)
    public void FaireApparaitrePres(Vector2 position)
    {
        Vector2 joueur = GameManager.instance.joueur.transform.position;
        Vector2 aLOppose = (position - joueur).normalized;
        FaireApparaitre(ChoisirPopupAuHasard(GameManager.instance.tempsEcoule), position + aLOppose * 1.5f);
    }

    GameObject ChoisirPopupAuHasard(float temps)
    {
        // on garde seulement les popups déjà débloquées
        List<GameObject> disponibles = new List<GameObject>();
        int randomRange = Random.Range(1, 100);
        foreach (TypeDePopup type in popups)
        {
            if (temps >= type.apparaitApres && randomRange <= type.chanceApparaitre) disponibles.Add(type.prefab);
        }
        if (disponibles.Count == 0) return null;

        // ...puis on en tire une au hasard
        return disponibles[Random.Range(0, disponibles.Count)];
    }

    // un point au bord de l'écran, plutôt du côté où il y a le moins de popups -> on ne peut pas fuir à l'infini vers le vide
    Vector2 PositionHorsEcran()
    {
        Vector2 meilleure = PositionAuHasardHorsEcran();
        for (int i = 1; i < endroitsAEssayer; i++)
        {
            Vector2 essai = PositionAuHasardHorsEcran();
            if (PopupsAutourDe(essai) < PopupsAutourDe(meilleure)) meilleure = essai;
        }
        return meilleure;
    }

    int PopupsAutourDe(Vector2 position)
    {
        int nombre = 0;
        foreach (Popup popup in Popup.list)
        {
            if (Vector2.Distance(position, popup.transform.position) < rayonDeComptage) nombre++;
        }
        return nombre;
    }

    // donne un point juste en dehors de ce que voit la caméra (la caméra suit le joueur)
    Vector2 PositionAuHasardHorsEcran()
    {
        Camera cam = Camera.main;
        Vector2 centre = cam.transform.position;
        float demiHauteur = cam.orthographicSize;
        float demiLargeur = cam.orthographicSize * cam.aspect;
        float hautOuBas = demiHauteur + margeHorsEcran; // un peu plus loin que le bord, pour ne pas voir la popup apparaître
        float gaucheOuDroite = demiLargeur + margeHorsEcran;

        // On choisit un côté au hasard
        int cote = Random.Range(0, 4);
        if (cote == 0) return centre + new Vector2(Random.Range(-demiLargeur, demiLargeur), hautOuBas); // haut
        if (cote == 1) return centre + new Vector2(Random.Range(-demiLargeur, demiLargeur), -hautOuBas); // bas
        if (cote == 2) return centre + new Vector2(-gaucheOuDroite, Random.Range(-demiHauteur, demiHauteur)); // gauche
        return centre + new Vector2(gaucheOuDroite, Random.Range(-demiHauteur, demiHauteur)); // droite
    }
}
