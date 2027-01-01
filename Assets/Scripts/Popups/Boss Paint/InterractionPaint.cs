using UnityEngine;

public class InterractionPaint : MonoBehaviour
{
    public LineGenerator lineGenerator;

    public Popup popup;

    public GameObject artPaintPrefab;

    public int mpieceChance = 20;

    // branchée sur le OnClick du bouton "Finish"
    public void CliquerFinish()
    {
        if (lineGenerator.ToutesLesCouleursUtilisees())
        {
            if (artPaintPrefab != null)
            {
                MasterpieceArt.chefDoeuvre = lineGenerator.feuille.sprite; // le dessin du joueur sera mis en vente

                var spawner = SpawnerPopups.instance;
                int newArray = spawner.popups.Length;
                System.Array.Resize(ref spawner.popups, newArray + 1);
                spawner.popups[newArray] = new SpawnerPopups.TypeDePopup{ prefab = artPaintPrefab, apparaitApres = 0f, chanceApparaitre = mpieceChance };
            }

            popup.Interaction();
            Debug.Log("Bravo, vous avez trouvé toutes les couleurs !");
        }
        else
        {
            popup.Trembler();
            Debug.Log("Il vous manque encore des couleurs à trouver.");
        }
    }
}
