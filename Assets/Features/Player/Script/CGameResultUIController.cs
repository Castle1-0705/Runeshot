using UnityEngine;

public class CGameResultUIController : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _clearPanel;
    #endregion

    #region 내부 변수
    private CGameManager _gameManager;
    #endregion

    private void OnEnable()
    {
        BindGameManager();
    }

    private void Start()
    {
        BindGameManager();
    }

    private void OnDisable()
    {
        UnbindGameManager();
    }

    private void OnDestroy()
    {
        UnbindGameManager();
    }

    private void BindGameManager()
    {
        UnbindGameManager();
        _gameManager = CGameManager.Instance;
        if (_gameManager == null)
        {
            UpdatePanels(EGameState.Playing);
            return;
        }

        _gameManager.OnStateChanged += UpdatePanels;
        UpdatePanels(_gameManager.CurrentState);
    }

    private void UnbindGameManager()
    {
        if (_gameManager != null)
        {
            _gameManager.OnStateChanged -= UpdatePanels;
        }
        _gameManager = null;
    }

    private void UpdatePanels(EGameState state)
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(state == EGameState.GameOver);
        }
        if (_clearPanel != null)
        {
            _clearPanel.SetActive(state == EGameState.Clear);
        }
    }

    public void ReturnToMainMenu()
    {
        if (_gameManager == null)
        {
            BindGameManager();
        }
        if (_gameManager != null)
        {
            _gameManager.ReturnToMainMenu();
        }
    }
}
