using UnityEngine;
public class GORDO : MonoBehaviour
{
    private Transform portalSalida; 
        

     void OnTriggerEnter2d(Collider2D other)
    {
        if (other.CompareTag("player")) ;
        {
             other.transform.position = portalSalida.position;
        }  
    }

}

        
    

