using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Teleporteur : MonoBehaviour
{
    [Header("Téléportation")]
    [Tooltip("Secondes entre deux téléportations")]
    public float delaiTeleportation = 5f;
    [Tooltip("La tornade n'apparaît jamais dans ce carré autour du joueur (moitié du côté). À garder plus petit que la moitié de la hauteur de l'écran moins la marge, sinon les zones haut et bas n'existent plus")]
    public float zoneExclusion = 3f;
    [Tooltip("La distance à garder avec les bords de l'écran et du monde")]
    public float margeEcran = 1.5f;

    public float delaiApparition = 5f;

    float prochaineTeleportation;

    float reapparition;

    float heurePremier;

    public GameObject blueClic;
    public GameObject buttonTeleport;

    void Start()
    {
        TeleporterU();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= prochaineTeleportation) TeleporterU();
        if (Time.time >= reapparition) Apparaitre();

        if (!DoubleClic())
        {
            blueClic.SetActive(false);
        }
    }

    public void Clic()
    {
        Debug.Log("Clic");
        blueClic.SetActive(true);

        if (DoubleClic())
        {
            TeleporterP();
            Debug.Log("teleporterP");
            TeleporterU();
            blueClic.SetActive(false);
            buttonTeleport.SetActive(false);
        }
        else
        {
            heurePremier = Time.unscaledTime;
            Debug.Log("heurePremier");
        }
    }

    bool DoubleClic()
    {
        return Time.unscaledTime < heurePremier + 0.4f;
    }

    void TeleporterU()
    {
        prochaineTeleportation = Time.time + delaiTeleportation;
        transform.position = GameManager.instance.PositionAutourDuJoueur(zoneExclusion, margeEcran); // à l'écran mais jamais hors du monde
    }

    void TeleporterP()
    {
        GameManager.instance.joueur.transform.position = gameObject.transform.position;
        Sons.Jouer("Teleportation");
        GameManager.instance.LancerOndeDeChoc(); // on repousse les popups autour de l'arrivée, sinon on peut tomber sur une autre nuée
    }

    void Apparaitre()
    {
        buttonTeleport.SetActive(true);
        reapparition = Time.time + delaiApparition;
    }
}
