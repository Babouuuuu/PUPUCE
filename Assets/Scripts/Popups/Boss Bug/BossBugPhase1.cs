using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossBugPhase1 : MonoBehaviour
{
    public Popup popup;
    public List<GameObject> interactionsSpawned;
    public Image fenetre;
    public Slider slider;
    public Button boutonMaintenir;
    public Button bouton;

    void Start()
    {
        SpawnInteractions();
    }

    void SpawnInteractions()
    {
        while (interactionsSpawned.Count < popup.interactionsNecessaires)
        {
            ChooseRandom();
        }
    }

    void SpawnSlider()
    {
        GameObject newSlider = Instantiate(slider.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newSlider.gameObject.SetActive(true);
        newSlider.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newSlider.GetComponent<InteractionSliderBug>().popup = popup;
        interactionsSpawned.Add(newSlider);
    }

    void SpawnMaintenir()
    {
        GameObject newMaintenir = Instantiate(boutonMaintenir.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newMaintenir.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newMaintenir.GetComponent<InteractionMaintenirBug>().popup = popup;
        interactionsSpawned.Add(newMaintenir);
    }

    void SpawnNormal()
    {
        GameObject newBouton = Instantiate(bouton.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newBouton.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newBouton.GetComponent<Button>().onClick.AddListener(popup.Interaction);
        interactionsSpawned.Add(newBouton);
    }

    Vector3 ZoneDeSpawn(float minx, float maxx, float miny, float maxy)
    {
        return new Vector3(Random.Range(minx, maxx), Random.Range(miny, maxy), 0);
    }

    void ChooseRandom()
    {
        int random = Random.Range(1, 4);

        if (random == 1) SpawnSlider();
        else if (random == 2) SpawnMaintenir();
        else if (random == 3) SpawnNormal();
    }
}
