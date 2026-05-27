using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private TicTacToe _tictactoe;

    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gameCanvas;

    [SerializeField] private Slider _widthSlider;
    [SerializeField] private Slider _heightSlider;
    [SerializeField] private Text _widthText;
    [SerializeField] private Text _heightText;



    private void Start()
    {
        _tictactoe = GetComponent<TicTacToe>();
    }

    private void Update()
    {
        _widthText.text = "Width: " + _widthSlider.value.ToString();
        _heightText.text = "Height: " + _heightSlider.value.ToString();
    }

    public void Play3x3TicTacToe()
    {
        _tictactoe.Width = 3;
        _tictactoe.Height  = 3;
        _menuPanel.SetActive(false);
        _tictactoe.ResetGame();
        _gameCanvas.SetActive(true);
    }

    public void Play5x5TicTacToe()
    {
        _tictactoe.Width = 5;
        _tictactoe.Height = 5;
        _menuPanel.SetActive(false);
        _tictactoe.ResetGame();
        _gameCanvas.SetActive(true);
    }

    public void Play7x7TicTacToe()
    {
        _tictactoe.Width = 7;
        _tictactoe.Height = 7;
        _menuPanel.SetActive(false);
        _tictactoe.ResetGame();
        _gameCanvas.SetActive(true);
    }

    public void PlayCustomTicTacToe()
    {
        _tictactoe.Width = (int)_widthSlider.value;
        _tictactoe.Height = (int)_heightSlider.value;

        _menuPanel.SetActive(false);

        _tictactoe.ResetGame();

        _gameCanvas.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
}
