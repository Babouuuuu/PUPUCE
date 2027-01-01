using UnityEngine;

public class BossBugDestroy : MonoBehaviour
{
    public GameObject prefabBossNextPhase;

    void OnDestroy()
    {
        // la scène est en train de se fermer (retour au menu, rejouer...) -> on ne fait plus rien apparaître, il n'y a plus de caméra
        if (gameObject.scene.isLoaded == false) return;

        if (prefabBossNextPhase != null)
        {
            SpawnerPopups.instance.FaireApparaitre(prefabBossNextPhase, PositionHorsEcran());
        }
        else
        {
            return;
        }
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
