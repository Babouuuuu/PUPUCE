using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Upgrade "Flèche Redo" -> elle se fixe a côté du curseur et refait tous les clics du joueur
public class FlecheRedo : MonoBehaviour
{
    // toutes les flèches de la partie, pour savoir laquelle on est
    public static List<FlecheRedo> list = new List<FlecheRedo>();

    [Tooltip("La place de la 1ère flèche, de la 2ème, de la 3ème et de la 4ème, en pixels depuis le milieu du curseur (il y a 10 pixels entre les deux dessins)")]
    public Vector2[] places;

    [Tooltip("Ce que chaque flèche ajoute à la vitesse des boutons à maintenir (0.5 = +50% par flèche)")]
    public float bonusMaintien = 0.5f;

    Image image;
    Button boutonAppuye; // le bouton sur lequel la flèche est en train d'appuyer
    bool bloquee;
    float finBlocage;

    void OnEnable() { list.Add(this); }
    void OnDisable() { list.Remove(this); }

    // la vitesse des boutons à maintenir : 1 = normale, et chaque flèche ajoute son bonus (celles bloquées par le Malware ne comptent pas)
    public static float VitesseMaintien()
    {
        float vitesse = 1f;
        foreach (FlecheRedo fleche in list)
        {
            if (!fleche.bloquee) vitesse += fleche.bonusMaintien;
        }
        return vitesse;
    }

    void Start()
    {
        image = GetComponent<Image>();

        // enfant du curseur -> elle le suit toute seule on n'a plus qu'a la mettre a sa place
        RectTransform rect = (RectTransform)transform;
        rect.SetParent(GameManager.instance.cursor.transform, false);
        rect.anchoredPosition3D = places[list.IndexOf(this)];
    }

    // le vrai clic du joueur passe toujours en premier
    void LateUpdate()
    {
        if (bloquee && Time.time >= finBlocage) Debloquer();

        if (Mouse.current == null) return; // pas de souris branchée
        if (Mouse.current.leftButton.wasPressedThisFrame) Appuyer();
        if (Mouse.current.leftButton.wasReleasedThisFrame) Relacher();
    }

    // on appuie sur le bouton
    void Appuyer()
    {
        if (bloquee) return;

        boutonAppuye = BoutonSousLaFleche();
        if (boutonAppuye != null) ExecuteEvents.Execute(boutonAppuye.gameObject, PositionDuClic(), ExecuteEvents.pointerDownHandler);
    }

    // ...et le clic compte seulement si on relâche sur le même bouton
    void Relacher()
    {
        if (boutonAppuye == null) return; // elle n'appuie sur rien ou la popup a été fermée entre temps

        ExecuteEvents.Execute(boutonAppuye.gameObject, PositionDuClic(), ExecuteEvents.pointerUpHandler);
        if (BoutonSousLaFleche() == boutonAppuye)
        {
            ExecuteEvents.Execute(boutonAppuye.gameObject, PositionDuClic(), ExecuteEvents.pointerClickHandler);
            Sons.Jouer("ClicSouris");

            // malus Malware
            if (GameManager.instance.malwareActif) Bloquer();
        }
        boutonAppuye = null;
    }

    // le bouton qui est juste sous la flèche null s'il n'y en a pas
    Button BoutonSousLaFleche()
    {
        if (Time.timeScale == 0f) return null; // écran d'upgrade ou de fin -> elle choisirait a la place du joueur

        // RaycastAll remplit la liste avec tout ce qui est sous ce point, le premier c'est celui de devant
        List<RaycastResult> touches = new List<RaycastResult>();
        EventSystem.current.RaycastAll(PositionDuClic(), touches);
        if (touches.Count == 0) return null;

        GameObject objet = touches[0].gameObject;
        if (objet.GetComponentInParent<BoutonMenu>() != null) return null; // elle ne doit pas quitter la partie

        Popup popup = objet.GetComponentInParent<Popup>();
        if (popup != null)
        {
            if (popup.interactionsRestantes <= 0) return null; // le clic du joueur vient de la fermer
            if (popup.GetComponentInChildren<Toggle>() != null) return null;
        }
        return objet.GetComponentInParent<Button>();
    }

    // un clic gauche au milieu de la flèche, en pixels de l'écran
    PointerEventData PositionDuClic()
    {
        PointerEventData clic = new PointerEventData(EventSystem.current);
        clic.position = RectTransformUtility.WorldToScreenPoint(Camera.main, transform.position);
        return clic;
    }

    void Bloquer()
    {
        bloquee = true;
        finBlocage = Time.time + GameManager.instance.tempsImmobilitéUpgrade;
        image.color = Color.gray;
    }

    void Debloquer()
    {
        bloquee = false;
        image.color = Color.white;
    }
}
