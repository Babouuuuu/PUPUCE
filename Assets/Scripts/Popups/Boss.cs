using System.Collections.Generic;
using UnityEngine;

// a mettre sur chaque boss et sur toutes ces phases
public class Boss : MonoBehaviour
{
    //la liste des boss actuellement en vie même principe que Popup.list
    public static List<Boss> list = new List<Boss>();

    void Awake() {list.Add(this);}

    void OnDestroy() {list.Remove(this);}
}
