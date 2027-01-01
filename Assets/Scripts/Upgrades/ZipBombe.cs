using UnityEngine;

public class ZipBombe : MonoBehaviour
{
    public float speed = 3f;
    Rigidbody2D rb;
    SpriteRenderer sprite;
    Vector2 direction;

    public GameObject prefabExplosion;
    public float dureeExplosion = 0.4f;

    Popup cible;

    public bool estLanceur = true;    
    public float cooldown = 3f;       
    public float distanceImpact = 0.3f; 
    float timer;
    [Tooltip("Toutes les fenêtres touchées par ce rond prennent une interaction (c'est le rond rouge qu'on voit)")]
    public float rayonExplosion = 3f;
    [Tooltip("Le rond rouge transparent qui montre la zone")]
    public GameObject prefabZone;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

       
        sprite.enabled = !estLanceur;

        if (!estLanceur) ChoisirCible();
    }

    private void Update()
    {
        
        if (estLanceur)
        {
            transform.position = GameManager.instance.joueur.transform.position;

            timer += Time.deltaTime;
            if (timer >= cooldown)
            {
                timer = 0f;
                ZipBombe zip = Instantiate(this, transform.position, Quaternion.identity);
                zip.estLanceur = false; 
            }
            return;
        }

        // pas de cible (ou elle a été détruite entre temps) : on en cherche une autre
        if (cible == null)
        {
            ChoisirCible();
            if (cible == null) { Destroy(gameObject); return; } // aucune popup dispo
        }

        // direction vers la cible
        direction = (cible.transform.position - transform.position).normalized;

        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (Vector2.Distance(transform.position, cible.transform.position) <= distanceImpact)
        {
            Exploser();
        }
    }

    
    void FixedUpdate()
    {
        if (estLanceur) return;
        rb.linearVelocity = direction * speed;
    }
    
    void ChoisirCible()
    {
        cible = TrouverUnePopup();
        if (cible != null) cible.cibleeParZipBombe = true; // on la marque pour qu'une autre zip bomb ne la prenne pas
    }

   
    void Exploser()
    {
        Vector3 position = cible.transform.position;
        Sons.Jouer("Explosion");

        //dégât de zone
        foreach (Popup popup in new System.Collections.Generic.List<Popup>(Popup.list))
        {
            if (popup == null) continue; // sécurité : popup déjà détruite

            if (DistanceDeLaFenetre(popup, position) <= rayonExplosion)
            {
                popup.Action(); // une seule interaction par explosion, comme les souris et le logo DVD
            }
        }
        
        if (prefabExplosion != null)
        {
            GameObject explosion = Instantiate(prefabExplosion, position, Quaternion.identity);
            Destroy(explosion, dureeExplosion);
        }

        // le rond rouge : son image fait 1 unité de large -> on l'agrandit au diamètre de l'explosion
        GameObject zone = Instantiate(prefabZone, position, Quaternion.identity);
        zone.transform.localScale = Vector3.one * rayonExplosion * 2f;

        Destroy(gameObject);
    }


    // la distance entre l'explosion et le bord de la fenêtre (0 si l'explosion est dedans)
    // on ne prend pas le centre de la popup, sinon le rond rouge recouvrirait des fenêtres qui ne sont pas touchées
    float DistanceDeLaFenetre(Popup popup, Vector2 position)
    {
        Rect rect = popup.fenetre.rect;
        Vector2 point = popup.fenetre.InverseTransformPoint(position); // la position de l'explosion, vue depuis la fenêtre
        point.x = Mathf.Clamp(point.x, rect.xMin, rect.xMax);
        point.y = Mathf.Clamp(point.y, rect.yMin, rect.yMax);
        return Vector2.Distance(position, popup.fenetre.TransformPoint(point));
    }

    void OnDestroy()
    {
        if (cible != null) cible.cibleeParZipBombe = false;
    }

    Popup TrouverUnePopup()
    {
        Vector3 joueur = GameManager.instance.joueur.transform.position;
        Popup laPlusProche = null;
        float distanceMin = Mathf.Infinity;

        // la on parcours toutes les popup pour recup la plus proche qui est pas deja visée par un clippy
        foreach (Popup popup in Popup.list)
        {
            if (popup == null) continue; 

            
            if (popup.cibleeParZipBombe) continue;

            float distance = Vector3.Distance(joueur, popup.transform.position);
            if (distance < distanceMin)
            {
                distanceMin = distance;
                laPlusProche = popup;
            }
        }
        return laPlusProche;
    }
}
