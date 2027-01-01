using System.Collections.Generic;
using UnityEngine;

public class HordeMini : MonoBehaviour
{
    public SpawnerPopups spawnerPopups;
    List<MiniPopups> miniASpawner = new List<MiniPopups>();

    [System.Serializable]
    public class MiniPopups
    {
        public GameObject prefab;
        public float positionX;
        public float positionY;
    }

    [Header("La liste des miniPopups et leur position de spawn par rapport au joueur")]
    public MiniPopups[] miniPopups;
    [Tooltip("Coché : toute la horde arrive en paquet d'un seul côté tiré au hasard (donner les positions pour le côté droit)")]
    public bool coteAuHasard;

    void Awake()
    {
        spawnerPopups = FindAnyObjectByType<SpawnerPopups>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (spawnerPopups == null) 
        {
            return;
        }
        else if (spawnerPopups != null)
        {
            PickPopups(miniPopups);
            FaireApparaitreMini(miniASpawner);
            Destroy(gameObject);
        }
    }

    void PickPopups(MiniPopups[] liste)
    {
        foreach (MiniPopups miniPopups in liste)
        {
            miniASpawner.Add(miniPopups);
        }
    }

    void FaireApparaitreMini(List<MiniPopups> liste)
    {
        // un quart de tour au hasard : droite, haut, gauche ou bas
        float angle = 0f;
        if (coteAuHasard) angle = 90f * Random.Range(0, 4);

        foreach (MiniPopups spawn in liste)
        {
            Vector2 joueur = GameManager.instance.joueur.transform.position;
            Vector2 decalage = Quaternion.Euler(0f, 0f, angle) * new Vector2(spawn.positionX, spawn.positionY);
            Vector2 positionMini = joueur + decalage;
            spawnerPopups.FaireApparaitre(spawn.prefab, positionMini);
        }
    }

}
