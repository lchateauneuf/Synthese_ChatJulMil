using UnityEngine;


/// <summary>
/// Une ligne du tableau des meilleurs scores, contenant le nom du joueur et son score.
/// </summary>
public struct HighScoreEntry
{
    private string _playerName;
    public string PlayerName => _playerName;

    private int _score;
    public int Score => _score;


    public HighScoreEntry(string p_playerName, int p_score)
    {
        _playerName = p_playerName;
        _score = p_score;
    }
}
