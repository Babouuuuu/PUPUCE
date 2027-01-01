using System.Collections.Generic;
using UnityEngine;

// le tourbillon qui attire les popups vers son centre et fait une interaction sur celle qu'il a aspirer
public class Tornade : MonoBehaviour
{
    [Header("Attraction")]
    [Tooltip("Les popups à moins de cette distance sont attirées")]
    public float rayonAttraction = 3.5f;
    [Tooltip("La vitesse d'aspiration, à garder au dessus de la vitesse des popups sinon elles s'échappent")]
    public float forceAttraction = 3f;
    [Tooltip("Juste avant de se téléporter, elle fait une interaction sur les popups à moins de cette distance de son centre")]
    public float rayonInteraction = 1.5f;

    [Header("Téléportation")]
    [Tooltip("Secondes entre deux téléportations")]
    public float delaiTeleportation = 5f;
    [Tooltip("La tornade n'apparaît jamais dans ce carré autour du joueur (moitié du côté). À garder plus petit que la moitié de la hauteur de l'écran moins la marge, sinon les zones haut et bas n'existent plus")]
    public float zoneExclusion = 3f;
    [Tooltip("La distance à garder avec les bords de l'écran et du monde")]
    public float margeEcran = 1.5f;

    [Header("Visuel et son")]
    public float vitesseRotation = 360f;
    [Tooltip("Le bruit du vent, il tourne en boucle")]
    public AudioSource vent;

    float prochaineTeleportation;

    void Start()
    {
        Teleporter(); // elle est créée sur le joueur -> on l'éloigne tout de suite
    }

    void Update()
    {
        // Time.deltaTime vaut 0 quand le jeu est en pause donc elle s'arrête toute seule
        transform.Rotate(0f, 0f, vitesseRotation * Time.deltaTime);

        // le vent ne s'arrête pas tout seul -> on le coupe pendant les pauses
        vent.mute = Time.timeScale == 0f;

        if (Time.time >= prochaineTeleportation)
        {
            InteragirAvecLesPopups();
            Teleporter();
            Sons.Jouer("Rafale");
        }
    }

    // FixedUpdate car c'est là que les popups calculent leur déplacement
    void FixedUpdate()
    {
        foreach (Popup popup in Popup.list)
        {
            Vector2 versLeCentre = transform.position - popup.transform.position;
            if (versLeCentre.magnitude > rayonAttraction) continue; // trop loin -> on passe à la suivante

            // ClampMagnitude : la force diminue dans la dernière unité pour que les popups ne tremblent pas au centre
            popup.Attirer(Vector2.ClampMagnitude(versLeCentre, 1f) * forceAttraction);
        }
    }

    // UNE interaction par popup
    void InteragirAvecLesPopups()
    {
        // on parcourt une copie de la liste : une popup fermée en sort tout de suite, et on ne peut pas modifier une liste pendant qu'on la parcourt
        foreach (Popup popup in new List<Popup>(Popup.list))
        {
            if (popup == null) continue;
            if (Vector2.Distance(transform.position, popup.transform.position) <= rayonInteraction) popup.Action();
        }
    }

    void Teleporter()
    {
        prochaineTeleportation = Time.time + delaiTeleportation;
        transform.position = GameManager.instance.PositionAutourDuJoueur(zoneExclusion, margeEcran); // à l'écran mais jamais hors du monde
    }
}
