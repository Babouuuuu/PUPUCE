using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class MainMenuManager : MonoBehaviour
 
{
    // fait le son quand le bouton est cliquer
    public AudioSource audioSource;
    public void ClickSound(AudioClip Son)
    {
        audioSource.PlayOneShot(Son);
    }
    // Permet de changer de scéne
    public void LancerPartie()
    {
        Invoke("ChargerPartie", 0.5f);
    }

    void ChargerPartie()
    {
        SceneManager.LoadSceneAsync("Jeu");
    }
    // Permet d'éteindre l'app
    public void Quitter()
    {
        Debug.Log("Le jeux devrais s'etteindre la mtn tout desuite");
        Application.Quit();
    }

    [SerializeField] private Slider slidermusic;
    [SerializeField] private Toggle casemusique;
    
    // pour le slider son
    public void Setvolumeson()
    {
        PlayerPrefs.SetFloat("Volume", slidermusic.value);
        Musique.AppliquerOptions();
    }

    /// pour la case musique
    public void Setmusique(bool cochee)
    {
        PlayerPrefs.SetInt("Musique", cochee ? 1 : 0);
        Musique.AppliquerOptions();
    }

    public TMP_Text SliderText;

    public void UpdateSliderText(float value)
    {
        
        Debug.Log("UpdateSliderText called with " + value);
        SliderText.text = value.ToString();
        SliderText.text ="Votre age favoris est: " + Mathf.RoundToInt(value*100).ToString();
    }

    public void Start()
    {
        // on remet la barre et la case comme le joueur les avait laisser
        slidermusic.value = PlayerPrefs.GetFloat("Volume", 1f);
        casemusique.isOn = PlayerPrefs.GetInt("Musique", 1) == 1;
        UpdateSliderText(slidermusic.value);
    }
}