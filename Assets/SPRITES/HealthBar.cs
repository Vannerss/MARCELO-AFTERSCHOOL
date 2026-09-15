using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public int health = 100;

    public Animator healthBarAnimator;

    void Update()
    {
        if (health >= 66)
        {
            healthBarAnimator.Play("Health_Full ");
        }
        else if (health >= 33)
        {
            healthBarAnimator.Play("Health_Half");
        }
        else if (health > 0)
        {
            healthBarAnimator.Play("healty_Low");
            healthBarAnimator.Play("healty_Low");
        }
        else
        {
            healthBarAnimator.Play("Health_Empty");
        }    





    }


}

    


    
   
    


