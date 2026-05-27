using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    private string[] board = new string[9];
    private bool isXTurn = true;

    [SerializeField] private Cell[] cells;
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private GameObject _gameCanvas;
    [SerializeField] private Text _endPanelText;

    public void MakeMove(Cell cell)
    {
        string symbol = isXTurn ? "X" : "O";

        board[cell.CellIndex] = symbol;

        cell.SetSymbol(symbol);

        CheckWin();

        isXTurn = !isXTurn;

        BotMove();
    }

    private void BotMove()
    {
        List<int> freeCells = new List<int>();

        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == null)
            {
                freeCells.Add(i);
            }
        }

        int randomIndex = freeCells[Random.Range(0, freeCells.Count)];

        board[randomIndex] = "O";

        cells[randomIndex].SetSymbol("O");

        CheckWin();

        isXTurn = true;
    }

    private void CheckWin()
    {
        int[,] wins =
        {
            {0,1,2},
            {3,4,5},
            {6,7,8},

            {0,3,6},
            {1,4,7},
            {2,5,8},

            {0,4,8},
            {2,4,6}
        };

        for (int i = 0; i < wins.GetLength(0); i++)
        {
            string a = board[wins[i, 0]];
            string b = board[wins[i, 1]];
            string c = board[wins[i, 2]];

            if (a != null && a == b && b == c)
            {
                _gameCanvas.SetActive(false);
                _endPanelText.text = a + " WIN!";
                _endPanel.SetActive(true);
                break;
            }
            if (IsBoardFull())
            {
                _gameCanvas.SetActive(false);
                _endPanelText.text = "Draw";
                _endPanel.SetActive(true);
            }
        }
    }

    private bool IsBoardFull()
    {
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == null)
                return false;
        }

        return true;
    }

    public void RegisterCell(Cell cell, int index)
    {
        cells[index] = cell;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
}
