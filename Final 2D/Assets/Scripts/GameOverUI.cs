using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to the Text Components for the
    //      various points texts.
    [SerializeField] private TMP_Text _finalCommonPointsText;
    [SerializeField] private TMP_Text _finalUncommonPointsText;
    [SerializeField] private TMP_Text _finalRarePointsText;
    [SerializeField] private TMP_Text _finalScoreText;

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints)
    {
        gameObject.SetActive(true);

        // Update the points text with the final scores.
        _finalCommonPointsText.text = "common: " + commonPoints;
        _finalUncommonPointsText.text = "uncommon: " + uncommonPoints;
        _finalRarePointsText.text = "rare: " + rarePoints;

        _finalScoreText.text = _itemString + finalPoints;
    }
    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}
