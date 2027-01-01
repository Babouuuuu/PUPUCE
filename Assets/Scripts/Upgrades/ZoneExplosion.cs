using UnityEngine;

// le rond rouge pour montrer la zone touchée par une explosion de la ZipBombe
public class ZoneExplosion : MonoBehaviour
{
    [Tooltip("En secondes")]
    public float duree = 0.7f;

    SpriteRenderer sprite;
    Color couleur;
    float temps;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        couleur = sprite.color;
    }

    void Update()
    {
        temps += Time.deltaTime;
        if (temps >= duree)
        {
            Destroy(gameObject);
            return;
        }

        // de plus en plus transparent
        sprite.color = new Color(couleur.r, couleur.g, couleur.b, couleur.a * (1f - temps / duree));
    }
}
