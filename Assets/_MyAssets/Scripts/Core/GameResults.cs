using JetBrains.Annotations;
using UnityEngine;

public static class GameResults
{
    private static int _finalScore;

    public static int FinalScore => _finalScore;

    private static int _finalWave;
    public static int FinalWave => _finalWave;

    public static void Record(int finalScore, int finalWave)
    {
        _finalScore = finalScore;
        _finalWave = finalWave;
    }

}
