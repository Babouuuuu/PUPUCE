using UnityEngine;

public class LogoDVD : MonoBehaviour
{
    public float vitesse = 3f;
    Rigidbody2D rb;
    SpriteRenderer sprite;
    Vector2 direction;
    public bool bloquee;
    public float finBlocage;
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        
        // trouve une direction au hasard (en diagonal)
        // btw le ? c comme un if/else
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.value < 0.5f ? -1f : 1f;
        direction = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        if (bloquee && Time.time >= finBlocage) Debloquer();
    }

    void Update()
    {
        if (bloquee) return;
        // on calcul les bord max
        // comme la camera est fixé au joueur il faut en tenir compte
        Camera cam = Camera.main;
        Vector2 centre = cam.transform.position;
        float limiteX = cam.orthographicSize * cam.aspect;
        float limiteY = cam.orthographicSize;
        Vector2 monde = GameManager.instance.tailleDuMonde / 2f; // le monde est centré en 0,0
        Vector2 taille = sprite.bounds.extents; // la moitié du logo, pour que ce soit son bord qui touche et pas son milieu

        // les bords de l'écran, ou ceux du monde quand l'écran dépasse -> le logo reste là où le joueur peut aller
        float gauche = Mathf.Max(centre.x - limiteX, -monde.x) + taille.x;
        float droite = Mathf.Min(centre.x + limiteX, monde.x) - taille.x;
        float bas = Mathf.Max(centre.y - limiteY, -monde.y) + taille.y;
        float haut = Mathf.Min(centre.y + limiteY, monde.y) - taille.y;
        Vector2 position = transform.position;

        // Rebond : si on dépasse un bord en allant vers lui, on repart dans l'autre sens
        if ((position.x > droite && direction.x > 0f) || (position.x < gauche && direction.x < 0f))
        {
            direction.x = -direction.x;
            Sons.Jouer("Rebond");
        }
        if ((position.y > haut && direction.y > 0f) || (position.y < bas && direction.y < 0f))
        {
            direction.y = -direction.y;
            Sons.Jouer("Rebond");
        }

        rb.linearVelocity = direction * vitesse;
    }

    // Appelé automatiquement quand le logo (collider "Is Trigger") touche un autre collider
    // comme les souris, le logo ne fait qu'UNE interaction par contact (cocher une case, un bouton...) au lieu de fermer la popup
    // (pour un bouton a maintenir ou un slider, l'appui continue tout seul jusqu'au bout même si le logo est reparti)
    void OnTriggerEnter2D(Collider2D autre)
    {
        Popup popup = autre.GetComponent<Popup>();
        if (popup != null) popup.Action();

        if (GameManager.instance.malwareActif == true && autre.CompareTag("Player") == false && autre.CompareTag("Upgrades") == false && autre.CompareTag("Cursor") == false && bloquee == false)
        {
            Bloquer();
            Debug.Log("Bloquer");
        }
    }

    void Bloquer()
    {
        bloquee = true;
        finBlocage = Time.time + GameManager.instance.tempsImmobilitéUpgrade;
        rb.bodyType = RigidbodyType2D.Static;
        sprite.color = Color.gray;
    }

    void Debloquer()
    {
        bloquee = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        sprite.color = Color.white;
    }
}
