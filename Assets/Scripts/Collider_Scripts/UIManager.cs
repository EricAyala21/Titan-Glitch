using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    private bool isPaused = false;

    public GameObject pauseMenu;
    public GameObject winMenu;
    public GameObject loseMenu;
    public GameObject settingsMenu;
    public GameManager gameManager;
    [SerializeField] private GameObject anomalyMenu;

    public bool IsAnomalyMenuOpen => anomalyMenu.activeInHierarchy;

    public bool IsPauseMenuOpen => pauseMenu.activeInHierarchy;

    public bool IsMenuOpen => IsAnomalyMenuOpen || IsPauseMenuOpen;

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged += HandleStateChanged;
        }
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnStateChanged -= HandleStateChanged;
        }
    }

    void Start()
    {
        isPaused = false;

        pauseMenu.SetActive(false);
        winMenu.SetActive(false);
        loseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        HandleStateChanged(gameManager.CurrentState);
    }

    void Update()
    {
        // Prevent pausing when the game is over.
        if (gameManager.CurrentState ==
                GameManager.GameState.Victory ||
            gameManager.CurrentState ==
                GameManager.GameState.Failure)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Escape backs out of the anomaly menu before it can pause.
            if (IsAnomalyMenuOpen)
            {
                CloseAnomalyMenu();
                return;
            }

            TogglePause();
            settingsMenu.SetActive(false);
        }
    }

    public void OpenAnomalyMenu()
    {
        if (IsMenuOpen)
            return;

        if (gameManager != null)
        {
            if (gameManager.CurrentState != GameManager.GameState.Exploring)
                return;

            // SubmitAnomalyAnswer only accepts answers in this state.
            gameManager.ChangeState(GameManager.GameState.ChoosingAnomaly);
        }

        anomalyMenu.SetActive(true);

        UpdateCursorState();
    }
    public void CloseAnomalyMenu()
    {
        anomalyMenu.SetActive(false);

        if (gameManager != null &&
            gameManager.CurrentState == GameManager.GameState.ChoosingAnomaly)
        {
            gameManager.ChangeState(GameManager.GameState.Exploring);
        }

        UpdateCursorState();
    }

    public void ToggleAnomalyMenu()
    {
        if (IsAnomalyMenuOpen)
        {
            CloseAnomalyMenu();
        }
        else
        {
            OpenAnomalyMenu();
        }
    }

    private void UpdateCursorState()
    {
        Cursor.lockState = IsMenuOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = IsMenuOpen;
    }

    private void HandleStateChanged(
        GameManager.GameState newState)
    {
        // Show the report menu for both the Anomaly door and the control pad.
        if (anomalyMenu != null)
        {
            anomalyMenu.SetActive(
                newState == GameManager.GameState.ChoosingAnomaly
            );

            if (newState == GameManager.GameState.ChoosingAnomaly)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        // Activate the appropriate end-game menu.
        winMenu.SetActive(
            newState == GameManager.GameState.Victory
        );

        loseMenu.SetActive(
            newState == GameManager.GameState.Failure
        );

        if (newState == GameManager.GameState.Victory ||
            newState == GameManager.GameState.Failure)
        {
            isPaused = false;
            pauseMenu.SetActive(false);

            // Freeze gameplay.
            Time.timeScale = 0f;

            // Allow interaction with UI buttons.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void TogglePause()
    {
        if (gameManager.CurrentState ==
                GameManager.GameState.Victory ||
            gameManager.CurrentState ==
                GameManager.GameState.Failure)
        {
            return;
        }

        isPaused = !isPaused;

        if (isPaused)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;

            gameManager.ChangeState(
                GameManager.GameState.Paused
            );

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            pauseMenu.SetActive(false);

            gameManager.ChangeState(
                GameManager.GameState.Exploring
            );

            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void RetryButton()
    {
        gameManager.RetryLevel();
    }

    public void settingsToggle()
    {
        pauseMenu.SetActive(false);

        settingsMenu.SetActive(true);


    }
    
    public void backButton()
    {
        settingsMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void PlayAgainButton()
    {
        gameManager.StartNewGame();
    }

    public void MainMenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main-Menu");
    }

    public void QuitButton()
    {
        Time.timeScale = 1f;
        Debug.Log("Quit!");
        Application.Quit();
    }

    private void SubmitAnswer(AnomalyManager.AnomalyCategory selectedCategory)
    {
        if (gameManager != null)
            gameManager.SubmitAnomalyAnswer(selectedCategory);
    }

    // Assign these no-argument methods to each Button's On Click() event.
    public void SelectWrongFloorNumber()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.WrongFloorNumber);
    }

    public void SelectWrongObjectOrder()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.WrongObjectOrder);
    }

    public void SelectWrongSizeOrShape()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.WrongSizeOrShape);
    }

    public void SelectSpookyElements()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.SpookyElements);
    }

    public void SelectChase()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.Chase);
    }

    public void SelectNone()
    {
        SubmitAnswer(AnomalyManager.AnomalyCategory.None);
    }
}
