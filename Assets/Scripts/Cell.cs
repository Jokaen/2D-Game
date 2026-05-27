using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    [SerializeField] private Text _text;

    private Button _button;
    private GameLoop _gameManager;

    public int CellIndex;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClick);
    }

    public void Init(GameLoop manager, int index)
    {
        _gameManager = manager;
        CellIndex = index;
    }

    void OnClick()
    {
        _gameManager.MakeMove(this);
    }

    public void SetSymbol(string symbol)
    {
        _text.text = symbol;

        _button.interactable = false;
    }
}