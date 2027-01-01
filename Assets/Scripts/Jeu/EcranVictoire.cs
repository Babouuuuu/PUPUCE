using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// La fin d'un niveau
// le GameManager active juste cet objet quand le niveau est fini et tout le reste se passe ici
// le jeu est en pause (Time.timeScale = 0) -> on utilise donc le temps "unscaled" partout
public class EcranVictoire : MonoBehaviour
{
    [Header("La fenêtre")]
    public GameObject fenetre;
    [Tooltip("L'image sombre derrière la fenêtre")]
    public Image fond;
    public Text texteStats;

    [Header("Le glitch")]
    [Tooltip("Secondes entre la victoire et la fenêtre")]
    public float duree = 3f;
    [Tooltip("Le nombre de popups qui envahissent l'écran pendant le glitch")]
    public int nombreDePopups = 45;
    [Tooltip("La force du glitch juste avant la fenêtre")]
    [Range(0f, 1f)] public float glitchMax = 1f;
    [Tooltip("La force des petits à-coups une fois la fenêtre affichée")]
    [Range(0f, 1f)] public float glitchFenetre = 0.25f;

    void Start()
    {
        StartCoroutine(DetruireLePC());
    }

    IEnumerator DetruireLePC()
    {
        Color couleurDuFond = fond.color;
        fond.color = Color.clear; // invisible, mais il empêche quand même de cliquer sur les popups derrière
        fenetre.SetActive(false);
        Sons.Jouer("Glitch");

        float debut = Time.unscaledTime;
        int popupsApparues = 0;
        while (Time.unscaledTime < debut + duree)
        {
            float avancement = (Time.unscaledTime - debut) / duree; // de 0 à 1
            avancement *= avancement; // au carré : ça commence doucement et ça s'emballe à la fin

            Shader.SetGlobalFloat("_Glitch", Mathf.Lerp(0.1f, glitchMax, avancement)); // dessiné par Assets/Effets/EffetCRT.shader

            while (popupsApparues < nombreDePopups * avancement)
            {
                SpawnerPopups.instance.FaireApparaitreALEcran();
                popupsApparues++;
            }
            yield return null; // on attend l'image suivante
        }

        fond.color = couleurDuFond;
        texteStats.text = "Virus activés : " + GameManager.instance.popupsFermees + "     Clics : " + GameManager.instance.clics + "     Temps : " + GameManager.instance.TempsFormate();
        fenetre.SetActive(true);
        Sons.Jouer("Victoire");

        // l'écran continue de bugger, mais par petits à-coups pour qu'on puisse lire la fenêtre
        while (true)
        {
            Shader.SetGlobalFloat("_Glitch", 0f);
            yield return new WaitForSecondsRealtime(Random.Range(0.8f, 2f));
            Shader.SetGlobalFloat("_Glitch", glitchFenetre);
            yield return new WaitForSecondsRealtime(0.2f);
        }
    }

    // en quittant la scène (rejouer, menu...) ou le mode Play, le glitch ne doit pas rester à l'écran
    void OnDestroy()
    {
        Shader.SetGlobalFloat("_Glitch", 0f);
    }
}
