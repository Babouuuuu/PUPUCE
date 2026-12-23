using UnityEngine;

public class TexteCursor : MonoBehaviour
{
    public GameObject texteApparaissant;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cursor"))
        {
            texteApparaissant.SetActive(true);
            Debug.Log("Le joueur est entré dans la zone texte.");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cursor"))
        {
            texteApparaissant.SetActive(false);
            Debug.Log("Le joueur est sorti dans la zone texte.");
        }
    }
}
