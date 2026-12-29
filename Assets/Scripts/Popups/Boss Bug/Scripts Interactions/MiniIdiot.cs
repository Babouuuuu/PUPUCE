using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniIdiot : MonoBehaviour
{
    public List<GameObject> gameObjects = new List<GameObject>();
    public Button boutonFini;
    public Text textPopup;
    int idiotLeft;

    void Start()
    {
        idiotLeft = gameObjects.Count;
    }

    void Update()
    {
        if (idiotLeft <= 0)
        {
            textPopup.text = "◝(ᵔᗜᵔ)◜";
            boutonFini.gameObject.SetActive(true);
        }
    }

    public void IdiotKill()
    {
        idiotLeft--;
    }
}
