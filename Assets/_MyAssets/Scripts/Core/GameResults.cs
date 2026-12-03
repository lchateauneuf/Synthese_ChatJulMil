using UnityEngine;

public static class GameResults
{
    private static int _finalScore;

    public static int FinalScore => _finalScore;

    public static void Record(int finalScore)
    {
        _finalScore = finalScore;
    }

}
