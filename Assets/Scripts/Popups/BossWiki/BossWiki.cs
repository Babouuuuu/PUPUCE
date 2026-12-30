using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BossWiki : MonoBehaviour
{
    [System.Serializable]
    public class ImagesRecherche
    {
        public string nom;
        public Image imageSurWiki;
    }

    [System.Serializable]
    public class ImageGrise
    {
        public Text nomImage;
        public Text debutNomImage;
        public Image imageApparu;
        public Toggle toggleGrise;
    }

    public ImagesRecherche[] imagesRecherches;
    public ImageGrise[] imageGrises;

    List<ImagesRecherche> imagesTirees;

    public List<GameObject> fenetres = new List<GameObject>();
    
    void Start()
    {
        imagesTirees = TirerAuHasard(imagesRecherches, imageGrises.Length);
        AfficherCartes(imageGrises, imagesTirees);
    }

    List<ImagesRecherche> TirerAuHasard(ImagesRecherche[] liste, int nombre)
    {
        // on garde seulement ceux qui n'ont pas atteint leur limite
        List<ImagesRecherche> disponibles = new List<ImagesRecherche>();
        foreach (ImagesRecherche type in liste)
        {
            disponibles.Add(type);
        }

        // tirage sans remise : ce qui est tiré sort de la liste donc impossible de l'avoir 2 fois
        List<ImagesRecherche> tirage = new List<ImagesRecherche>();
        while (tirage.Count < nombre && disponibles.Count > 0)
        {
            int numero = Random.Range(0, disponibles.Count);
            tirage.Add(disponibles[numero]);
            //if (disponibles[numero + 3] != null) disponibles.RemoveAt(numero + 3);
            //if (disponibles[numero - 3] != null) disponibles.RemoveAt(numero - 3);
            //if (disponibles[numero + 2] != null) disponibles.RemoveAt(numero + 2);
            //if (disponibles[numero - 2] != null) disponibles.RemoveAt(numero - 2);
            //if (disponibles[numero + 1] != null) disponibles.RemoveAt(numero + 1);
            //if (disponibles[numero - 1] != null) disponibles.RemoveAt(numero - 1);
            disponibles.RemoveAt(numero);
        }
        return tirage;
    }

    void AfficherCartes(ImageGrise[] cartes, List<ImagesRecherche> tirage)
    {
        for (int i = 0; i < cartes.Length; i++)
        {
            cartes[i].imageApparu.sprite = tirage[i].imageSurWiki.sprite;
            cartes[i].imageApparu.gameObject.SetActive(false);
            cartes[i].nomImage.text = tirage[i].nom;
            cartes[i].debutNomImage.text = tirage[i].nom;
            tirage[i].imageSurWiki.gameObject.GetComponent<Button>().enabled = true;
            ImageWiki imageWiki = tirage[i].imageSurWiki.gameObject.GetComponent<ImageWiki>();
            imageWiki.imageApparu = cartes[i].imageApparu.gameObject;
            imageWiki.toggleGrise = cartes[i].toggleGrise;
        }
    }

    public void CommencerWiki()
    {
        int numero = Random.Range(0, fenetres.Count);
        fenetres[numero].SetActive(true);
    }
}
