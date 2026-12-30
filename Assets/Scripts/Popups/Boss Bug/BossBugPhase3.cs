using UnityEngine;

public class BossBugPhase3 : MonoBehaviour
{
    public GameObject prefabBossPopup;
    public GameObject bossPopup;
    public float vitesseAjoutée = 0.10f;
    float vitessePlusAjout;
    public float vitesseMax = 2.5f;
    bool final = false;

    void Start()
    {
        vitessePlusAjout = vitesseAjoutée;
    }
    // Update is called once per frame
    public void SpawnPhase3()
    {        
        if (final == true)
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("spawnphase3");

        GameObject newPopup = Instantiate(prefabBossPopup, PositionHorsEcran(), Quaternion.identity);
        newPopup.GetComponent<Popup>().vitesse += vitesseAjoutée;
        vitesseAjoutée += vitessePlusAjout;
        newPopup.GetComponent<BossBugPhase3Popup>().bossBugPhase3 = this;
        if (newPopup.GetComponent<Popup>().vitesse >= vitesseMax) final = true;
        bossPopup = newPopup;
    }

    Vector2 PositionHorsEcran()
    {
        Camera cam = Camera.main;
        Vector2 centre = cam.transform.position;
        float demiHauteur = cam.orthographicSize;
        float demiLargeur = cam.orthographicSize * cam.aspect;

        // On choisit un côté au hasard
        int cote = Random.Range(0, 4);
        if (cote == 0) return centre + new Vector2(Random.Range(-demiLargeur, demiLargeur), demiHauteur); // haut
        if (cote == 1) return centre + new Vector2(Random.Range(-demiLargeur, demiLargeur), -demiHauteur); // bas
        if (cote == 2) return centre + new Vector2(-demiLargeur, Random.Range(-demiHauteur, demiHauteur)); // gauche
        return centre + new Vector2(demiLargeur, Random.Range(-demiHauteur, demiHauteur)); // droite
    }
}
