using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossBugPhase3Popup : MonoBehaviour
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
    public float vitesse1 = 1.5f;
    public float vitesse2 = 2f;
    public BossBugPhase3 bossBugPhase3;
    

    void Start()
    {
        SpawnInteractions();
    }

    void SpawnInteractions()
    {
        if (popup.vitesse >= vitesse1) 
        {
            popup.interactionsNecessaires = 1;
            popup.interactionsRestantes = 1;
        }

        while (interactionsSpawned.Count < popup.interactionsNecessaires)
        {
            ChooseRandom();
        }
    }

    void SpawnSlider()
    {
        GameObject newSlider = Instantiate(slider.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newSlider.gameObject.SetActive(true);
        newSlider.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
        newSlider.GetComponent<InteractionSliderBug>().popup = popup;
        interactionsSpawned.Add(newSlider);
    }

    void SpawnMaintenir()
    {
        GameObject newMaintenir = Instantiate(boutonMaintenir.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newMaintenir.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
        newMaintenir.GetComponent<InteractionMaintenirBug>().popup = popup;
        interactionsSpawned.Add(newMaintenir);
    }

    void SpawnNormal()
    {
        GameObject newBouton = Instantiate(bouton.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newBouton.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
        newBouton.GetComponent<Button>().onClick.AddListener(popup.Interaction);
        interactionsSpawned.Add(newBouton);
    }

    void SpawnCases()
    {
        GameObject newCases = Instantiate(cases.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newCases.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
        newCases.GetComponent<InteractionCasesBug>().popup = popup;
        interactionsSpawned.Add(newCases);
    }

    void SpawnFuyant()
    {
        GameObject newFuyant = Instantiate(boutonFuyant.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newFuyant.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
        newFuyant.GetComponent<BoutonFuyant>().zone = fenetre.rectTransform;
        newFuyant.GetComponent<Button>().onClick.AddListener(popup.Interaction);
        interactionsSpawned.Add(newFuyant);
    }

    void SpawnSpam()
    {
        GameObject newSpam = Instantiate(boutonSpam.gameObject, fenetre.transform.position, Quaternion.identity, fenetre.transform);
        newSpam.transform.localPosition = ZoneDeSpawn(-175, 7.5f, -90, 90);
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

        if (popup.vitesse >= vitesse1 && popup.vitesse <= vitesse2) random = Random.Range(2, 4);
        else if (popup.vitesse >= vitesse2) random = 1;

        if (random == 1) SpawnNormal();
        else if (random == 2) SpawnSlider();
        else if (random == 3) SpawnSpam();
        else if (random == 4) SpawnCases();
        else if (random == 5) SpawnFuyant();
        else if (random == 6) SpawnMaintenir();
    }

    void OnDestroy()
    {
        // la scène est en train de se fermer (retour au menu, rejouer...) -> on ne fait plus rien apparaître, il n'y a plus de caméra
        if (gameObject.scene.isLoaded == false) return;

        if(bossBugPhase3 == null) return;
        bossBugPhase3.SpawnPhase3();
    }
}
