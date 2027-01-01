using System.Collections.Generic;
using UnityEngine;

public class BlueScreenGuy : MonoBehaviour
{
    // tous les BlueScreenGuy de la partie pour les répartir autour du joueur
    public static List<BlueScreenGuy> list = new List<BlueScreenGuy>();

    public float rotatingSpeed = 100f;
    public float offsetPlayerX = 3f;
    public float offsetPlayerY = 3f;
    public float dureeBlocage = 0.5f;
    [Tooltip("La distance à garder avec les bords du monde")]
    public float margeMonde = 0.5f;
    public BlueScreenMaster playerFollower;

    float angle; // sa place sur le cercle autour du joueur en degrés

    void OnEnable() { list.Add(this); }
    void OnDisable() { list.Remove(this); }

    void Start()
    {
        // quand un nouveau arrive on les répartit tous sur le cercle
        for (int i = 0; i < list.Count; i++)
        {
            list[i].angle = list[0].angle + i * 360f / list.Count;
        }
        Placer();
    }

    // Update is called once per frame
    void Update()
    {
        angle += rotatingSpeed * Time.deltaTime;
        Placer();
    }

    // le met sur son cercle autour du joueur mais sans sortir du monde : contre un mur il glisse le long du bord
    void Placer()
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = rotation; // son image tourne avec lui

        Vector2 joueurPos = playerFollower.gameObject.transform.position;
        Vector2 ecart = rotation * new Vector2(offsetPlayerX, offsetPlayerY);
        Vector2 position = joueurPos + ecart;
        Vector2 monde = GameManager.instance.tailleDuMonde / 2f; // le monde est centré en 0,0
        position.x = Mathf.Clamp(position.x, -monde.x + margeMonde, monde.x - margeMonde);
        position.y = Mathf.Clamp(position.y, -monde.y + margeMonde, monde.y - margeMonde);
        transform.position = position;
    }

    void OnTriggerStay2D(Collider2D autre)
    {
        Popup popup = autre.GetComponent<Popup>();
        if (popup != null)
        {
            popup.Bloquer(dureeBlocage);
        }
    }
}
