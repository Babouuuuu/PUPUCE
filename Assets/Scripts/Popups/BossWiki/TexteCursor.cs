using UnityEngine;

public class TexteCursor : MonoBehaviour
{
    public GameObject texteApparaissant;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cursor"))
        {
            texteApparaissant.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Cursor"))
        {
            texteApparaissant.SetActive(false);
        }
    }
}
