using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class BossBugPhase2 : MonoBehaviour
{
    public List<Popup> bossPopups = new List<Popup>();
    public int popupsAlive;
    public GameObject wiki;
    public List<GameObject> captchas = new List<GameObject>();
    public GameObject idiot;
    public GameObject gameAd;
    public Sprite spriteGameAd;
    public GameObject paint;
    bool isWikiOn;
    bool isCaptchaOn;
    bool isIdiotOn;
    bool isGameAdOn;
    bool isPaintOn;

    void Start()
    {
        transform.position = GameManager.instance.joueur.transform.position;
        popupsAlive = bossPopups.Count;
        SpawnInteractions();
    }

    void SpawnInteractions()
    {
        foreach (Popup popups in bossPopups)
        {
            ChooseRandom(popups);
        }
    }

    void SpawnWiki(Popup popup)
    {
        if (isWikiOn)
        {
            ChooseRandom(popup);
            return;
        } 
        GameObject newWiki = Instantiate(wiki, popup.fenetre.transform.position, Quaternion.identity, popup.fenetre.transform);
        newWiki.GetComponent<InteractionCases>().popup = popup;
        popup.titre.text = "( ◺˰◿ )";
        isWikiOn = true;
    }

    void SpawnCaptcha(Popup popup)
    {
        if (isCaptchaOn)
        {
            ChooseRandom(popup);
            return;
        } 
        popup.interactionsRestantes = 2;
        int numero = Random.Range(0, captchas.Count);
        GameObject captchaSpawn = captchas[numero];
        GameObject newCaptcha = Instantiate(captchaSpawn, popup.fenetre.transform.position, Quaternion.identity, popup.fenetre.transform);
        newCaptcha.GetComponent<InteractionCasesBoss>().popup = popup;
        newCaptcha.GetComponent<BossCaptcha>().popupCaptcha = popup;
        popup.titre.text = "( •̀ ᴖ •́ )";
        isCaptchaOn = true;
    }

    void SpawnIdiot(Popup popup)
    {
        if (isIdiotOn)
        {
            ChooseRandom(popup);
            return;
        } 
        popup.titre.text = "☺☻☺ ૮(◞ ‸ ◟)ა ☺☻☺";
        GameObject newIdiot = Instantiate(idiot, popup.fenetre.transform.position, Quaternion.identity, popup.fenetre.transform);
        newIdiot.GetComponent<MiniIdiot>().textPopup = popup.titre;
        newIdiot.GetComponent<MiniIdiot>().boutonFini.onClick.AddListener(popup.Interaction);
        isIdiotOn = true;
    }

    void SpawnGameAd(Popup popup)
    {
        if (isGameAdOn)
        {
            ChooseRandom(popup);
            return;
        } 
        popup.fond.sprite = spriteGameAd;
        popup.interactionsRestantes = 7;
        GameObject newGameAd = Instantiate(gameAd, popup.fenetre.transform.position, Quaternion.identity, popup.fenetre.transform);
        newGameAd.GetComponent<PopupGameAd>().popup = popup;
        newGameAd.GetComponentInChildren<Button>().onClick.AddListener(popup.Interaction);
        popup.titre.text = "(  •̀⤙•́  )";
        isGameAdOn = true;
    }

    void SpawnPaint(Popup popup)
    {
        if (isPaintOn)
        {
            ChooseRandom(popup);
            return;
        } 
        GameObject newPaint = Instantiate(paint, popup.fenetre.transform.position, Quaternion.identity, popup.fenetre.transform);
        newPaint.GetComponent<InterractionPaint>().popup = popup;
        newPaint.GetComponentInChildren<Button>().onClick.AddListener(popup.Interaction);
        newPaint.GetComponent<LayerOrderColor>().canvas = popup.GetComponentInChildren<Canvas>();
        popup.titre.text = "(ᗒ□ᗕ)";
        isPaintOn = true;
    }

    void ChooseRandom(Popup popup)
    {
        if (isWikiOn && isCaptchaOn && isIdiotOn && isGameAdOn && isPaintOn)
        {
            isWikiOn = false;
            isCaptchaOn = false;
            isIdiotOn = false;
            isGameAdOn = false;
            isPaintOn = false;
        }

        int random = Random.Range(1, 6);

        if (random == 1) SpawnWiki(popup);
        else if (random == 2) SpawnCaptcha(popup);
        else if (random == 3) SpawnIdiot(popup);
        else if (random == 4) SpawnGameAd(popup);
        else if (random == 5) SpawnPaint(popup);
    }

    void FixedUpdate()
    {
        if (popupsAlive <= 0)
        {
            Destroy(gameObject);
        }
    }
}
