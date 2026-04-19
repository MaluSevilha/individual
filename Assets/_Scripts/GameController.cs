using UnityEngine;

public static class GameController
{
    public enum StateType
    {
        Playing,
        Won,
        Lost
    }

    private static int collectableCount;
    private static float timeElapsed;
    private static int score;
    private static int lives;
    private static StateType state;

    public static StateType State { 
        get { return state; } 
    }

    public static float TimeElapsed {
        get { return timeElapsed; }
    }
    
    public static bool gameOver {
        get { return state != StateType.Playing; }
    }

    public static int Score {
        get { return score; }
    }

    public static int Lives {
        get { return lives; }
    }

    public static void Init()
    {
        collectableCount = 10;
        score = 0;
        lives = 3;
        timeElapsed = 0f;
        state = StateType.Playing;
    }

    public static void UpdateTime(float delta)
    {
        if (!gameOver)
            timeElapsed += delta;
    }

    public static void Collect()
    {
        if (gameOver) 
            return;

        score++;
        collectableCount--;

        if (collectableCount <= 0)
            state = StateType.Won;
    }

    public static void TakeHit()
    {
        if (gameOver) 
            return;
        
        lives--;

        if (lives <= 0)
            state = StateType.Lost;
    }
}
