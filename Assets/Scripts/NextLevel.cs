using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public Transform player;
    public Transform nextlevelLoc;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.instance.OnLevelPassed += nextLevel;
    }

    public void nextLevel()
    {
        player.position = nextlevelLoc.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
