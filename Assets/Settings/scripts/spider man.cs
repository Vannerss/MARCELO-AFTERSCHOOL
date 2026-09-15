using UnityEngine;

public class spiderman : MonoBehaviour
{

    void OnTriggerEnter2d(Collider2D other)
    {
        if (other.CompareTag("player")) ;
        {
            UnityEngine.SceneManagement.SceneManager
               .LoadScene(
                   UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().name);
        }
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}