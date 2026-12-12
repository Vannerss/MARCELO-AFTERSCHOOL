using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public float targetRoundTime = 30;
    public float currentRoundTime = 0;
    public bool playerIsDead = false;
    public int level = 1;


    public event Action OnLevelPassed;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if (!playerIsDead)
            currentRoundTime += Time.deltaTime;

        if (currentRoundTime >= targetRoundTime)
        {
            OnLevelPassed?.Invoke();
            level = 2;
            currentRoundTime = 0;
        }
    }
}
