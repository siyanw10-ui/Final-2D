using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;

    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _finalPointsText;

    private string _itemString = "Final score: ";

    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
{
    gameObject.SetActive(true);

    _commonPointsText.text = commonPoints.ToString();
    _uncommonPointsText.text = uncommonPoints.ToString();
    _rarePointsText.text = rarePoints.ToString();
    _finalPointsText.text = _itemString + finalPoints;
}

    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}