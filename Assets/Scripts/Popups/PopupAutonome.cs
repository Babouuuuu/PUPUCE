using UnityEngine;

// une popup autonome -> elle ne suit pas le joueur elle traverse l'écran toute seule en rebondissant sur les bords (comme le logo DVD)
// ce script choisit seulement la direction, c'est Popup qui la fait avancer -> la tornade, Clippy et les malus marchent aussi sur elle
public class PopupAutonome : MonoBehaviour
{
    [Tooltip("Elle part vers le joueur, à plus ou moins cet angle (en degrés)")]
    public float angleAuHasard = 35f;

    [HideInInspector] public Vector2 direction; // lue par Popup

    void Start()
    {
        Vector2 versLeJoueur = GameManager.instance.joueur.transform.position - transform.position;
        float angle = Random.Range(-angleAuHasard, angleAuHasard);
        direction = Quaternion.Euler(0f, 0f, angle) * versLeJoueur.normalized;
    }

    void Update()
    {
        // les bords de l'écran (la caméra suit le joueur)
        Camera cam = Camera.main;
        float limiteX = cam.orthographicSize * cam.aspect;
        float limiteY = cam.orthographicSize;
        Vector2 position = transform.position - cam.transform.position;

        // Rebond : si on dépasse un bord en allant vers lui, on repart dans l'autre sens
        if ((position.x > limiteX && direction.x > 0f) || (position.x < -limiteX && direction.x < 0f))
        {
            direction.x = -direction.x;
        }
        if ((position.y > limiteY && direction.y > 0f) || (position.y < -limiteY && direction.y < 0f))
        {
            direction.y = -direction.y;
        }
    }
}
