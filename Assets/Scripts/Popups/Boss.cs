using System.Collections.Generic;
using UnityEngine;

// a mettre sur chaque boss et sur toutes ces phases
public class Boss : MonoBehaviour
{
    //la liste des boss actuellement en vie même principe que Popup.list
    public static List<Boss> list = new List<Boss>();

    [Tooltip("Le nom du boss pour son achievement (Bug, GameAd, Idiot, Captcha, Wiki). Vide = pas d'achievement, ex : les premières phases du boss Bug")]
    public string nom;

    void Awake() {list.Add(this);}

    void OnDestroy()
    {
        list.Remove(this);

        if (string.IsNullOrEmpty(nom)) return;
        // la scène est en train de se fermer (retour au menu, rejouer...) -> le boss n'a pas été vaincu
        if (gameObject.scene.isLoaded == false) return;

        // il reste un morceau du même boss en vie (ex : le boss Idiot en a 13) -> pas encore vaincu
        foreach (Boss boss in list)
        {
            // même root = même boss : deux boss Game Ad en même temps ne s'attendent pas
            if (boss.nom == nom && boss.transform.root == transform.root) return;
        }
        Achievementmanager.BossVaincu(nom);
    }
}
