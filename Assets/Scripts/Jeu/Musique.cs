using UnityEngine;

// la musique 
// POUR CHANGER UNE MUSIQUE: la glisser dans le prefab Assets/Prefabs/Musique.prefab !!!!
public class Musique : MonoBehaviour
{
    public static Musique instance;

    public AudioSource source;
    public AudioClip musiqueDeFond;
    public AudioClip musiqueDesCredits;
    [Range(0f, 1f)] public float volume = 0.25f;
    [Tooltip("Plus fort que l'autre, car le fichier de la musique des crédits est enregistré beaucoup moins fort")]
    [Range(0f, 1f)] public float volumeDesCredits = 1f;
    [Tooltip("Le volume sur l'écran de victoire ou de défaite, pour bien entendre leur son")]
    [Range(0f, 1f)] public float volumeFinDePartie = 0.05f;

    void Awake()
    {
        // il y a une Musique dans chaque scene mais on garde seulement la première sinon la musique recommencerait du début a chaque niveau
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        LancerMusiqueDeFond();
    }

    void Start()
    {
        AppliquerOptions();
    }

    void Update()
    {
        // on change le volume petit a petit (unscaled : ça marche aussi quand le jeu est en pause)
        source.volume = Mathf.MoveTowards(source.volume, VolumeVoulu(), 0.5f * Time.unscaledDeltaTime);
    }

    float VolumeVoulu()
    {
        if (source.clip == musiqueDesCredits) return volumeDesCredits;
        if (GameManager.instance != null && GameManager.instance.partieFinie) return volumeFinDePartie;
        return volume;
    }

    // relit les options enregistrées par le menu (voir MainMenuManager)
    public static void AppliquerOptions()
    {
        if (instance == null) return;

        // le volume de tout le jeu : tous les sons passent par le mixeur "Main"
        float volumeDuJeu = Mathf.Max(PlayerPrefs.GetFloat("Volume", 1f), 0.0001f);
        instance.source.outputAudioMixerGroup.audioMixer.SetFloat("Volumemain", Mathf.Log10(volumeDuJeu) * 20f);

        // la case Musique : 1 = cochée, 0 = pas de musique. Les crédits gardent toujours la leur
        bool pasDeMusique = PlayerPrefs.GetInt("Musique", 1) == 0;
        instance.source.mute = pasDeMusique && instance.source.clip != instance.musiqueDesCredits;
    }

    public static void LancerMusiqueDeFond()
    {
        if (instance != null) instance.Lancer(instance.musiqueDeFond, true);
    }

    public static void LancerCredits()
    {
        if (instance != null) instance.Lancer(instance.musiqueDesCredits, false); // une seule fois
    }

    void Lancer(AudioClip musique, bool enBoucle)
    {
        source.clip = musique;
        source.loop = enBoucle;
        source.volume = VolumeVoulu(); // tout de suite, sinon le thème démarre trop fort quand on ferme les crédits
        source.Play();
        AppliquerOptions(); // la case Musique ne compte pas pour les crédits
    }
}
