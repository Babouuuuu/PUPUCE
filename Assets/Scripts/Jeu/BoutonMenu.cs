using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// le bouton "Menu" de la barre des tâches : il faut rester appuyé dessus pour revenir au menu principal
// (comme ça on ne quitte pas la partie par erreur en cliquant a côté des coeurs)
// même principe que InteractionMaintenir : Unity appelle OnPointerDown / OnPointerUp quand on appuie / relâche le clic sur cet objet
public class BoutonMenu : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("Secondes a rester appuyé pour revenir au menu")]
    public float duree = 1f;
    [Tooltip("Image en mode Filled qui se remplit pendant l'appui (pas obligatoire)")]
    public Image jauge;
    [Tooltip("Le nom de la scène du menu (elle doit être dans les Build Profiles)")]
    public string sceneMenu = "MainMenu";

    bool appuye;
    float tempsAppuye;

    public void OnPointerDown(PointerEventData eventData)
    {
        appuye = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        appuye = false;
    }

    void Update()
    {
        // unscaledDeltaTime : le bouton marche aussi quand le jeu est en pause (Time.timeScale = 0, ex : écran de game over)
        if (appuye) tempsAppuye += Time.unscaledDeltaTime;
        else tempsAppuye = 0f; // si on lâche on recommence de 0

        if (jauge != null) jauge.fillAmount = tempsAppuye / duree;

        // on est resté appuyé assez longtemps -> retour au menu
        if (tempsAppuye >= duree)
        {
            appuye = false;
            Time.timeScale = 1f; // on enlève la pause, sinon le menu ne pourrait pas relancer la partie (son Invoke attendrait pour toujours)
            SceneManager.LoadScene(sceneMenu);
        }
    }
}
