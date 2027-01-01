using UnityEngine;

// souris qui autonomes
public class SourisAutonome : MonoBehaviour
{
    [Tooltip("secondes pour aller d'une popup a la suivante")]
    public float delaiEntreDeuxPopups = 2f;
    [Tooltip("Où est le bout du doigt par rapport au centre du sprite : c'est lui qui doit arriver sur la case / le bouton")]
    public Vector2 boutDuDoigt = new Vector2(-0.06f, 0.25f);

    Popup cible;
    float heureDuClic; // le moment où la souris arrive sur sa cible et clique
    bool resteAppuyee; // pour les boutons a maintenir et les sliders, la souris reste sur la popup
    float finAppui;    // le moment où elle relâche
    SpriteRenderer sprite;
    bool bloquee;
    float finBlocage;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (bloquee && Time.time >= finBlocage) Debloquer();
    }

    void Update()
    {
        if (bloquee) return;
        if (Time.deltaTime <= 0f) return; // jeu en pause donc logique elle bouge pas

        // pas de cible -> on en cherche une nouvelle
        if (cible == null)
        {
            // la popup a été fermée pendant qu'on appuyait dessus -> l'interaction est finie
            if (resteAppuyee)
            {
                Relacher();
                return;
            }

            cible = TrouverUnePopup();
            if (cible == null) return; // aucune popup à l'écran donc on ne fait rien
        
            cible.cibleeParUneSouris = true; // pour eviter que dautre souris ne prenne la même cible
            heureDuClic = Time.time + delaiEntreDeuxPopups; // le trajet commence maintenant
        }

        // l'endroit exact ou la souris va agir
        // il est recalculé a chaque frame car la popup avance et la poignée du slider bouge
        Vector3 element = CentreDe(cible.ElementVise());

        // la souris reste appuyée -> elle suit l'élément (la poignée du slider glisse, le bouton suit la popup) jusqu'a la fin de l'appui
        if (resteAppuyee)
        {
            transform.position = PositionPourViser(element);
            if (Time.time >= finAppui) Relacher();
            return;
        }

        // rotation du sprite pour que le doigt soit tourné vers l'élément
        Vector2 versLElement = element - transform.position;
        if (versLElement.magnitude > 0.5f) transform.up = versLElement;

        // c'est le bout du doigt qui doit arriver sur l'élément
        Vector3 destination = PositionPourViser(element);
        Vector2 versLaCible = destination - transform.position;

        // la max c pour eviter de se retrouver avec une vitesse négative si la souris est en retard -> sinon vitesse négative
        float tempsRestant = Mathf.Max(heureDuClic - Time.time, Time.deltaTime);
        // la c litéralement vitesse = ditance / temps (pour arriver pile a l'heure du clic)
        float vitesse = versLaCible.magnitude / tempsRestant;
        transform.position = Vector2.MoveTowards(transform.position, destination, vitesse * Time.deltaTime);

        // la quand le temps est fini on click -> UNE seule interaction (cocher une case, un bouton, maintenir...)
        if (Time.time >= heureDuClic)
        {
            float dureeAppui = cible.Action();
            Sons.Jouer("ClicSouris");

            if (dureeAppui > 0f)
            {
                // bouton a maintenir ou slider
                resteAppuyee = true;
                finAppui = Time.time + dureeAppui;
            }
            else
            {
                Relacher();
            }
        }
    }

    // le milieu de l'élément dans le monde
    // (transform.position donne le pivot, et sur nos boutons il est dans le coin en haut a gauche -> la souris visait le coin)
    Vector3 CentreDe(Transform element)
    {
        RectTransform rect = element.GetComponent<RectTransform>();
        if (rect == null) return element.position; // pas un élément d'interface -> on garde sa position

        // rect.center = le milieu du rectangle, compté depuis le pivot -> TransformPoint le place dans le monde
        return rect.TransformPoint(rect.rect.center);
    }

    // la position que doit avoir la souris pour que le bout de son doigt soit pile sur l'élément
    Vector3 PositionPourViser(Vector3 element)
    {
        // TransformPoint donne la position du bout du doigt dans le monde (en tenant compte de la rotation de la main)
        Vector3 duCentreAuDoigt = transform.TransformPoint(boutDuDoigt) - transform.position;
        Vector3 position = element - duCentreAuDoigt;
        position.z = transform.position.z; // on ne change pas la profondeur de la souris, seulement x et y
        return position;
    }

    // fin de l'interaction -> on libère la popup, la prochaine cible sera cherchée a la frame suivante
    // (si c'est encore la plus proche la souris y retournera pour l'interaction d'après)
    void Relacher()
    {
        resteAppuyee = false;
        if (cible != null) cible.cibleeParUneSouris = false;
        cible = null;

        // malus Malware
        if (GameManager.instance.malwareActif == true)
        {
            Bloquer();
            Debug.Log("Bloquer");
        }
    }

    Popup TrouverUnePopup()
    {
        Popup laPlusProche = null;
        float distanceMin = Mathf.Infinity;

        // la on parcours toutes les popup pour recup la plus proche qui est pas deja visée par une souris
        foreach (Popup popup in Popup.list)
        {
            // continue sert a skip cette popup de la boucle directement si celle ci est déja ciblé par une souris
            if (popup.cibleeParUneSouris) continue;

            float distance = Vector2.Distance(transform.position, popup.transform.position);
            if (distance < distanceMin)
            {
                distanceMin = distance;
                laPlusProche = popup;
            }
        }
        return laPlusProche;
    }

    void Bloquer()
    {
        bloquee = true;
        finBlocage = Time.time + GameManager.instance.tempsImmobilitéUpgrade;
        sprite.color = Color.gray;
    }

    void Debloquer()
    {
        bloquee = false;
        sprite.color = Color.white;
    }

    
}
