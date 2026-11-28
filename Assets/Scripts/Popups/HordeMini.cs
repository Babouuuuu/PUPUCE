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
        foreach (MiniPopups spawn in liste)
        {
            Vector2 joueur = GameManager.instance.joueur.transform.position;
            Vector2 positionMini = joueur + new Vector2(spawn.positionX, spawn.positionY);
            spawnerPopups.FaireApparaitre(spawn.prefab, positionMini);
        }
    }

}
