using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _commonPoints;
    [SerializeField] private TMP_Text _uncommonPoints;
    [SerializeField] private TMP_Text _rarePoints;
    [SerializeField] private TMP_Text _finalPoints;

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _commonPoints.text = "Common: " + commonPoints;
        _uncommonPoints.text = "Uncommon: " + (uncommonPoints * 2);
        _rarePoints.text = "Rare: " + (rarePoints * 3);
        _finalPoints.text = _itemString + finalPoints;
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
