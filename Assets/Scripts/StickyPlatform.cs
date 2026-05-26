using System.Collections;
using UnityEngine;

public class StickyPlatform : MonoBehaviour
{
    // Referens till spelarens collider (kan hittas automatiskt)
    private Collider2D playerCol;
    private Collider2D platformCol;

    private void Start()
    {
        platformCol = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerCol = collision.collider;

            // Kontrollera att spelaren landar uppifrån
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    collision.transform.SetParent(transform);
                    break;
                }
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Om spelaren trycker nedåt -> fall igenom
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                StartCoroutine(DisableCollisionTemporarily());
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    private IEnumerator DisableCollisionTemporarily()
    {
        if (playerCol != null && platformCol != null)
        {
            // Frikoppla spelaren innan den faller
            playerCol.transform.SetParent(null);

            // Tillfälligt ignorera kollisionen
            Physics2D.IgnoreCollision(playerCol, platformCol, true);
            yield return new WaitForSeconds(0.3f);
            Physics2D.IgnoreCollision(playerCol, platformCol, false);
        }
    }
}
