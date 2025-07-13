using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    [SerializeField] TMPro.TMP_Text scoreboard;
    int score;
    bool scoreIsUpdated=false;
    const int MAX_SCORE = 999999;

    public static ScoreKeeper Singleton;

    private void OnEnable()
    {
        Singleton = this;
        score = PlayerPrefs.GetInt("Score", 0);
        scoreboard.text = score.ToString();
    }

    public static void IncrementScore(int score)
    {
        Singleton.score += score;
        Singleton.score = Mathf.Min(Singleton.score, MAX_SCORE);
        Singleton.scoreboard.text = Singleton.score.ToString();
        Singleton.scoreIsUpdated = true;
    }

    public bool SpendPoints(int score)
    {
        if( Singleton.score - score < 0 )
        {
            return false;
        }

        Singleton.score -= score;
        Singleton.scoreboard.text = Singleton.score.ToString();
        Singleton.scoreIsUpdated = true;
        return true;
    }

    private void LateUpdate()
    {
        if( scoreIsUpdated )
        {
            PlayerPrefs.SetInt("Score", score);
            PlayerPrefs.Save();
        }
    }
}
