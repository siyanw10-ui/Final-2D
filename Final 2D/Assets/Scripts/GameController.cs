using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private List<GameObject> _requiredItems = new List<GameObject>();

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;
    private float _timeRemaining;
    private bool _runGame;

    private void Start()
    {
        SetGameEnabled(false);
        _hud.SetRequiredItems(_requiredItems);
    }

    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            _hud.UpdateTimerText(_timeRemaining);

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    public void StartGame()
    {
        _startGameUI.gameObject.SetActive(false);
        _gameOverUI.gameObject.SetActive(false);

        SetGameEnabled(true);

        _commonPoints = 0;
        _uncommonPoints = 0;
        _rarePoints = 0;

        _hud.UpdatePointsText(
            _commonPoints,
            _uncommonPoints,
            _rarePoints
        );

        _timeRemaining = _maxTimeSeconds;
        _hud.UpdateTimerText(_timeRemaining);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    private void EndGame()
    {
        SetGameEnabled(false);

        int finalPoints = _commonPoints
                         + _uncommonPoints *2
                         + _rarePoints * 3;

        _gameOverUI.Activate(
            _commonPoints,
            _uncommonPoints,
            _rarePoints,
            finalPoints
        );
    }

    private void SetGameEnabled(bool enabled)
    {
        _player.enabled = enabled;
        _runGame = enabled;
    }

    
public void Kicked(GameObject item)
{
    _hud.KickedItem(item);

    Kickable kickable = item.GetComponent<Kickable>();

    if (kickable == null)
    {
        return;
    }

    switch (kickable.Rarity)
    {
        case ItemRarity.Common:
            _commonPoints += 1;
            break;

        case ItemRarity.Uncommon:
            _uncommonPoints += 1;
            break;

        case ItemRarity.Rare:
            _rarePoints += 1;
            break;
    }

    _hud.UpdatePointsText(
        _commonPoints,
        _uncommonPoints,
        _rarePoints
    );
}

}