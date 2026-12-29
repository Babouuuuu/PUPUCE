using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossBugPhase1 : MonoBehaviour
{
    public Popup popup;
    public List<GameObject> interactionsSpawned;
    public Image fenetre;
    public Button bouton;
    public Slider slider;
    public Button boutonMaintenir;
    public GameObject cases;
    public Button boutonFuyant;
    public Button boutonSpam;
    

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

    void SpawnCases()
    {
        GameObject newCases = Instantiate(cases.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newCases.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newCases.GetComponent<InteractionCasesBug>().popup = popup;
        interactionsSpawned.Add(newCases);
    }

    void SpawnFuyant()
    {
        GameObject newFuyant = Instantiate(boutonFuyant.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newFuyant.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newFuyant.GetComponent<BoutonFuyant>().zone = fenetre.rectTransform;
        newFuyant.GetComponent<Button>().onClick.AddListener(popup.Interaction);
        interactionsSpawned.Add(newFuyant);
    }

    void SpawnSpam()
    {
        GameObject newSpam = Instantiate(boutonSpam.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newSpam.transform.localPosition = ZoneDeSpawn(-250, 15, -180, 180);
        newSpam.GetComponent<InteractionSpamBug>().popup = popup;
        interactionsSpawned.Add(newSpam);
    }

    Vector3 ZoneDeSpawn(float minx, float maxx, float miny, float maxy)
    {
        return new Vector3(Random.Range(minx, maxx), Random.Range(miny, maxy), 0);
    }

    void ChooseRandom()
    {
        int random = Random.Range(1, 7);

        if (random == 1) SpawnSlider();
        else if (random == 2) SpawnMaintenir();
        else if (random == 3) SpawnNormal();
        else if (random == 4) SpawnCases();
        else if (random == 5) SpawnFuyant();
        else if (random == 6) SpawnSpam();
    }
}
