using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int totalScore = 0;

    private void OnEnable()
    {
        GameEvent.OnEnemyKilled += HandleEnemyKilled;
    }

    private void OnDisable()
    {
        GameEvent.OnEnemyKilled -= HandleEnemyKilled;
    }

    private void HandleEnemyKilled(string enemyName, int rewardScore)
    {
        totalScore += rewardScore;
        Debug.Log($"<color=green>[Skor] {enemyName} öldü! Kazanılan Skor: {rewardScore} | Toplam Skor: {totalScore}</color>");
    }
}
