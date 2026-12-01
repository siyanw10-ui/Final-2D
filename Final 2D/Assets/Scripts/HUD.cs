using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;


    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            ChecklistItemUI ChecklistItem = Instantiate(
                _checklistItemPrefab,
                _checklistParent
            );
            ChecklistItem.SetItem(item);
            _checklistItems.Add(ChecklistItem);
        }
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
{
    foreach (ChecklistItemUI checklistItem in _checklistItems)
    {
        if (checklistItem._requiredItem == item)
        {
            checklistItem.FoundItem();
        }
    }
}

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = "Common: " + commonPoints;
        _uncommonPointsText.text = "Uncommon: " + uncommonPoints;
        _rarePointsText.text = "Rare: " + rarePoints;
    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = Mathf.CeilToInt(
            Mathf.Max(0, timeLeft)
        ).ToString();
    }
}