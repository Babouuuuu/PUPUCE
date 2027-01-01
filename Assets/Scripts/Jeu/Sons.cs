using UnityEngine;
using UnityEngine.InputSystem;

// tous les petits sons du jeu, façon Windows XP appeller depuis n'importe quel script par Sons.Jouer("Erreur")
// pour en ajouter 1 il faut ajouter une ligne dans la liste du prefab Assets/Prefabs/Sons.prefab
public class Sons : MonoBehaviour
{
    public static Sons instance;

    [System.Serializable]
    public class Son
    {
        public string nom;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("Secondes avant de pouvoir le rejouer, sinon 10 popups fermées en même temps font 10 fois plus de bruit")]
        public float delaiMinimum = 0.05f;
        [HideInInspector] public float prochaineFois;
    }

    public AudioSource source;
    public Son[] sons;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // le clic de la souris, partout dans le jeu
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Jouer("Clic");
    }

    public static void Jouer(string nom)
    {
        if (instance == null) return; // l'objet Sons n'est pas dans cette scène

        foreach (Son son in instance.sons)
        {
            if (son.nom != nom) continue;

            // unscaledTime : les sons marchent aussi quand le jeu est en pause
            if (Time.unscaledTime < son.prochaineFois) return;
            son.prochaineFois = Time.unscaledTime + son.delaiMinimum;
            instance.source.PlayOneShot(son.clip, son.volume);
            return;
        }
        Debug.LogWarning("Son introuvable : " + nom);
    }
}
