using UnityEngine;

public class Gameover : MonoBehaviour
{
            [SerializeField] GameObject gameOverText;
    void Start()
    {
        Debug.Log("hej");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something entered goal");
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player reached goal");
            gameOverText.SetActive(true);
        }
    }
}