using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SelectionZone : MonoBehaviour
{

    [Header("Kills")]
    public int tues = 3;

    [Header("Cooldown")]
    public float cooldown = 8f;

    [Header("Rectangle")]
    public Color couleurRectangle = new Color(0.2f, 0.5f, 1f, 0.35f); // bleu transparent normalement
    public int ordreAffichage = 20; // devant tout
    public float tempsBloquage = 2f;

    float finCooldown;
    bool enSelection;
    Vector2 depart;
    Transform rectangle;

    void Awake()
    {
        CreerRectangle();
    }

    void CreerRectangle()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        Sprite carre = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);

        GameObject go = new GameObject("RectangleSelection");
        rectangle = go.transform;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = carre;
        sr.color = couleurRectangle;
        sr.sortingOrder = ordreAffichage;
        go.SetActive(false);
    }

    void OnDestroy()
    {

        if (rectangle != null) Destroy(rectangle.gameObject);
    }

    void Update()
    {
        Mouse souris = Mouse.current;
        if (souris == null) return;
        if (Time.timeScale == 0f) return;

        if (Time.time >= finCooldown)
        {
            if (souris.rightButton.wasPressedThisFrame)
            {
                enSelection = true;
                GameManager.instance.cursor.color = Color.skyBlue;
                depart = PositionSouris();
                rectangle.gameObject.SetActive(true);               
            }
            else if (enSelection == false) GameManager.instance.cursor.color = Color.white;
        }

        if (enSelection && souris.rightButton.isPressed)
        {
            Vector2 actuel = PositionSouris();
            rectangle.position = (depart + actuel) / 2f;
            rectangle.localScale = new Vector3(Mathf.Abs(actuel.x - depart.x), Mathf.Abs(actuel.y - depart.y), 1f);
        }

        if (enSelection && souris.rightButton.wasReleasedThisFrame)
        {
            enSelection = false;
            GameManager.instance.cursor.color = Color.gray;
            rectangle.gameObject.SetActive(false);
            Tuer(depart, PositionSouris());
            finCooldown = Time.time + cooldown;
        }
    }

    Vector2 PositionSouris()
    {
        Vector2 ecran = Mouse.current.position.ReadValue();
        return Camera.main.ScreenToWorldPoint(ecran);
    }

    void Tuer(Vector2 coinA, Vector2 coinB)
    {
        Rect zone = Rect.MinMaxRect(
            Mathf.Min(coinA.x, coinB.x), Mathf.Min(coinA.y, coinB.y),
            Mathf.Max(coinA.x, coinB.x), Mathf.Max(coinA.y, coinB.y));

        int nbTues = 0;

        foreach (Popup popup in new List<Popup>(Popup.list))
        {
            if (nbTues >= tues) break;
            if (popup == null) continue;

            if (zone.Contains(popup.transform.position))
            {
                popup.Bloquer(tempsBloquage);
                nbTues++;
            }
        }
    }
}