using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class Achievementmanager : MonoBehaviour
// L'humble list des achievements, avec un integer de test afin de voir si sa marche ou pas <3
{
    public static Achievementmanager Instance; // NEW
    private static List<UIachievement> registeredSlots = new List<UIachievement>(); // NEW
    public static List<Achievement> achievements;

    public int integer;
    public float floating_point;
    // les boss déjà battus depuis le lancement du jeu (rempli par Boss.cs)
    private static HashSet<string> bossVaincus = new HashSet<string>();
    // les autres exploits déjà réussis depuis le lancement du jeu (UpgradeMax, SansMalus, Credits)
    private static HashSet<string> reussites = new HashSet<string>();

 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeAchievements();
        RefreshSlots();
    }

 
    private void OnEnable()
    {
        Achievement.OnUnlocked += HandleUnlocked;
    }

    private void OnDisable()
    {
        Achievement.OnUnlocked -= HandleUnlocked;
    }

    private void HandleUnlocked(Achievement a)
    {
        RefreshSlots();
    }

   
    public static void Register(UIachievement slot)
    {
        registeredSlots.Add(slot);
        slot.Refresh(AchievementUnlocked(slot.achievementName));
    }

    public static void Unregister(UIachievement slot)
    {
        registeredSlots.Remove(slot);
    }

   
    public static void RefreshSlots()
    {
        foreach (var slot in registeredSlots)
        {
            if (slot == null) continue;
            slot.Refresh(AchievementUnlocked(slot.achievementName));
        }
    }

//Une booléenne qui est dans l'inspectueur, et qui accept un string pour le nom de l'achievement
    public static bool AchievementUnlocked(string achievementName) // FIX: now static
    {
        bool result = false;
//Si t'a pas l'achievement...T'a pas l'achievement.
        if (achievements == null)
           // en gros pour les singe qui comprénne pas, "return" c "ah je quitte cette fonction", c'est une manniére de stop le script quand il a un résultat, genre "si sex=false, return." Sa permet aussi de faire en sorte qu'une méthode rapporte quelque chose (si tu veut pas tu met void)
            return false;
//En gros sa met les achievement de la liste en array, sa leur demande "existe tu?" si c'est oui, "est tu accomplis?" 
        Achievement[] achievementsArray = achievements.ToArray();
        Achievement a = Array.Find(achievementsArray, ach => achievementName == ach.titre);
//Fuyez pauvre fous!
        if (a == null)
            return false;

        result = a.achieved;

        return result;
    }
    

    // appelée par Boss.cs quand un boss est battu
    public static void BossVaincu(string nom)
    {
        bossVaincus.Add(nom);
        if (Instance != null) Instance.CheckAchievementCompletion();
    }

    // appelée par les autres scripts (EcranUpgrade, GameManager, EcranCredits) quand le joueur réussit un exploit
    public static void Reussir(string nom)
    {
        reussites.Add(nom);
        if (Instance != null) Instance.CheckAchievementCompletion();
    }

    private void InitializeAchievements()
    {
        if (achievements != null)
            return;
// Dieux dit alor, "mon fils, tu listera les achievement ici et pas en bordelle dans mon script"
        achievements = new List<Achievement>(); 
        // Des exemmples test du script que j'ai piqué
        achievements.Add(new Achievement("Step By Step", "Set your integer to 110 or above.", (object o) => integer >= 110)); // FIX: 100 -> 110
        achievements.Add(new Achievement("Not So Precise", "Set your floating point to 230.5 or above.", (object o) => floating_point >= 230.5));
        // Les boss : le nom entre parenthèses est celui réglé sur le script Boss du prefab
        achievements.Add(new Achievement("Norton en serait fier", "Vaincre le boss Bug", (object o) => bossVaincus.Contains("Bug")));
        achievements.Add(new Achievement("Mégattack", "Vaincre le boss Game Ad", (object o) => bossVaincus.Contains("GameAd")));
        achievements.Add(new Achievement("Jouez au con", "Vaincre le boss You Are an Idiot", (object o) => bossVaincus.Contains("Idiot")));
        achievements.Add(new Achievement("Bot check", "Vaincre le boss Captcha", (object o) => bossVaincus.Contains("Captcha")));
        achievements.Add(new Achievement("La bête est vaincue", "Vaincre le boss Wikipédia", (object o) => bossVaincus.Contains("Wiki")));
        achievements.Add(new Achievement("TTP", "Vaincre le boss Paint", (object o) => bossVaincus.Contains("Paint")));
        // Les exploits. NiveauDebloque passe a 4 quand on gagne le niveau 3 (voir Victoire dans GameManager)
        achievements.Add(new Achievement("Roi du crash", "Battre les trois niveaux", (object o) => PlayerPrefs.GetInt("NiveauDebloque", 1) > 3));
        achievements.Add(new Achievement("Coup de bol", "Maxer une amélioration en un niveau.", (object o) => reussites.Contains("UpgradeMax")));
        achievements.Add(new Achievement("Tryhardeur", "Gagner un niveau sans jamais accepter de debuff", (object o) => reussites.Contains("SansMalus")));
        achievements.Add(new Achievement("Génies du jeuvidéogaming", "Regarder l'entièreté des crédits. Oui, absolument tout.", (object o) => reussites.Contains("Credits")));
    }
//Chaque update sa recheck si ta complete un achievement (pas opti mais bon)
    private void Update()
    {
        CheckAchievementCompletion();
        
        
    }
    //Les conditions d'achievement c'est a L'ARRIERE du bus


 

    private void CheckAchievementCompletion()
    {
        if (achievements == null)
            return;

        foreach (var achievement in achievements)
        {
            achievement.UpdateCompletion();
        }
    }
}

public class Achievement
{
    public static event Action<Achievement> OnUnlocked; // NEW

    public string titre;
    public string description;
    public Predicate<object> prérequis;
    public bool achieved;

    // Un predicate c'est une liste de questions en gros (jsuis pas sur d'avoir pigé)
    public Achievement(string titre, string description, Predicate<object> prérequis)
    {
        this.titre = titre;
        this.description = description;
        this.prérequis = prérequis;
        //Quand on boot, sa load les achievement unlocked
        achieved = PlayerPrefs.GetInt("Achievement_" + titre, 0) == 1;
    }



    public void UpdateCompletion()
    {
        if (achieved)
            return;

        if (Prerequisvalidé())
        {
            Debug.Log($"{titre}: {description}");
            achieved = true;
            //Quand tu unlock un achievement sa le save
            PlayerPrefs.SetInt("Achievement_" + titre, 1);
            PlayerPrefs.Save();
            OnUnlocked?.Invoke(this); 
        }
    }

    public bool Prerequisvalidé()
    {
        return prérequis.Invoke(null);
    }
    
 
    
}