using JetBrains.Annotations;
using UnityEngine;

public static class GameResults
{
    private static int _finalScore;

    public static int FinalScore => _finalScore; // rend public la lecture du final score

    private static int _finalWave;
    public static int FinalWave => _finalWave; // rend public la lecture du final wave

    public static void Record(int finalScore, int finalWave) // rend public la modification de final score et final wave
    {
        _finalScore = finalScore;
        _finalWave = finalWave;
    }

}
