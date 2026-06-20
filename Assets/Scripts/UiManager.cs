using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[ExecuteAlways]
public class UiManager : MonoBehaviour
{
    
    [SerializeField] TextMeshProUGUI speedText;
    [SerializeField] TextMeshProUGUI distanceText;

     [SerializeField] TextMeshProUGUI scoreText;
     [SerializeField] TextMeshProUGUI coinText;
     [SerializeField] TextMeshProUGUI livesText;

     [SerializeField] TextMeshProUGUI totalScoreText;
     [SerializeField] TextMeshProUGUI totalCoinText;
     [SerializeField] TextMeshProUGUI totalLivesText;
     [SerializeField] TextMeshProUGUI totalDistanceText;
    [SerializeField] TextMeshProUGUI maximumSpeedText;


    [SerializeField] CarController carController;
    [SerializeField] Transform carTransform;
    [SerializeField] GameObject gameOverPanel;

    [SerializeField] GameObject speedIcon;
    [SerializeField] GameObject distanceIcon;
    [SerializeField] GameObject scoreIcon;
    [SerializeField] GameObject coinIcon;
    [SerializeField] GameObject livesIcon;

    [SerializeField] private int coinScoreBonus = 100;
    [SerializeField] private int startingLives = 3;

    private float speed= 0f;
    private float distance= 0f;    
    private float score = 0f;
    private int coins = 0;
    private int lives = 3;
       private float maximumSpeed = 0f;

    void OnEnable()
    {
        FixCanvasScaling();
        EnsureHudStatsLayout();
        EnsureGameOverStatsRows();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverPanel.SetActive(false);
        SetHudPanelsVisible(true);
        lives = startingLives;
        LivesUI();
        CoinUI();
        RefreshGameOverStats();
        Time.timeScale=1f;
    }

    // Update is called once per frame
    void Update()
    {
        if (carTransform == null || carController == null)
        {
            return;
        }

        DistanceUI();
        SpeedUI();
        ScoreUI();
        CoinUI();
        LivesUI();
        MaximumSpeed();
  
       
    }
    void DistanceUI()
    {
        distance = carTransform.position.z / 1000f;
        distanceText.text = distance.ToString("0.00") + " km";
    }

    void SpeedUI()
    {
        speed = carController.CarSpeed();
        speedText.text = speed.ToString("0") + " Km/h";
    }

    void ScoreUI()
    {
        score = carTransform.position.z * 6f + coins * coinScoreBonus;
        scoreText.text = score.ToString("0");
    }

    void LivesUI()
    {
        if (livesText != null)
        {
            livesText.text = lives.ToString();
        }
    }

    public bool LoseLife()
    {
        if (lives <= 0)
        {
            return false;
        }

        lives--;
        LivesUI();
        return lives > 0;
    }

    public int GetLives()
    {
        return lives;
    }

    public int GetMaxLives()
    {
        return startingLives;
    }

    public bool IsAtMaxLives()
    {
        return lives >= startingLives;
    }

    public bool AddLife(int amount = 1)
    {
        if (lives >= startingLives)
        {
            return false;
        }

        lives = Mathf.Min(lives + amount, startingLives);
        LivesUI();
        RefreshGameOverStats();
        return true;
    }

    void CoinUI()
    {
        if (coinText != null)
        {
            coinText.text = coins.ToString();
        }
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        CoinUI();
    }
    public void gameOver()
    {
      Time.timeScale=0f;
      gameOverPanel.SetActive(true);
      ShowGameOverPanelAtFullSize();

      speedIcon.SetActive(false);
      distanceIcon.SetActive(false);
      scoreIcon.SetActive(true);
      if (coinIcon != null)
      {
          coinIcon.SetActive(true);
      }
      if (livesIcon != null)
      {
          livesIcon.SetActive(true);
      }

      if (scoreText != null)
      {
          scoreText.text = score.ToString("0");
      }

      CoinUI();
      LivesUI();
      EnsureGameOverStatsRows();
      LayoutGameOverStatsPanel(gameOverPanel != null ? gameOverPanel.transform.Find("Panel") : null);
      RefreshGameOverStats();
    }

    void FixCanvasScaling()
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas canvas in canvases)
        {
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                continue;
            }

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            RectTransform rectTransform = canvas.transform as RectTransform;
            if (scaler == null || rectTransform == null)
            {
                continue;
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            if (rectTransform.localScale.sqrMagnitude < 0.001f)
            {
                rectTransform.localScale = Vector3.one;
            }
        }
    }

    void ShowGameOverPanelAtFullSize()
    {
        if (gameOverPanel == null)
        {
            return;
        }

        Animator animator = gameOverPanel.GetComponent<Animator>();
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.Play("GameOverPanel Animation", 0, 1f);
            animator.Update(0f);
        }

        Transform yourScore = gameOverPanel.transform.Find("YourScoreText");
        Transform totalScore = gameOverPanel.transform.Find("TotalScoreText");
        Transform panel = gameOverPanel.transform.Find("Panel");

        if (yourScore != null)
        {
            yourScore.localScale = Vector3.one;
        }

        if (totalScore != null)
        {
            totalScore.localScale = Vector3.one;
        }

        if (panel is RectTransform panelRect)
        {
            Vector2 position = panelRect.anchoredPosition;
            panelRect.anchoredPosition = new Vector2(position.x, -100f);
        }
    }

    void RefreshGameOverStats()
    {
      if (totalScoreText != null)
      {
          totalScoreText.text = score.ToString("0");
      }

      if (totalCoinText != null)
      {
          totalCoinText.text = coins.ToString();
      }

      if (totalLivesText != null)
      {
          totalLivesText.text = lives.ToString();
      }

      if (totalDistanceText != null)
      {
          totalDistanceText.text = distance.ToString("0.00") + " km";
      }

      if (maximumSpeedText != null)
      {
          maximumSpeedText.text = maximumSpeed.ToString("0") + " km/h";
      }
    }

    void EnsureHudStatsLayout()
    {
        if (scoreIcon == null || scoreText == null)
        {
            return;
        }

        ConfigureHudStatPanel(scoreIcon, scoreText, "SCORE", "0", new Vector2(150f, -30f));
        BindHudStatPanel(ref coinIcon, ref coinText, "Coins", "COINS", "0", new Vector2(150f, -88f));
        BindHudStatPanel(ref livesIcon, ref livesText, "Lives", "LIVES", startingLives.ToString(), new Vector2(150f, -146f));

        if (!Application.isPlaying)
        {
            SetHudPanelsVisible(true);
        }
    }

    void SetHudPanelsVisible(bool visible)
    {
        if (speedIcon != null)
        {
            speedIcon.SetActive(visible);
        }

        if (distanceIcon != null)
        {
            distanceIcon.SetActive(visible);
        }

        if (scoreIcon != null)
        {
            scoreIcon.SetActive(visible);
        }

        if (coinIcon != null)
        {
            coinIcon.SetActive(visible);
        }

        if (livesIcon != null)
        {
            livesIcon.SetActive(visible);
        }
    }

    void BindHudStatPanel(
        ref GameObject panel,
        ref TextMeshProUGUI valueText,
        string objectName,
        string label,
        string defaultValue,
        Vector2 position)
    {
        if (panel == null)
        {
            Transform parent = scoreIcon.transform.parent;
            if (parent != null)
            {
                Transform existing = parent.Find(objectName);
                if (existing != null)
                {
                    panel = existing.gameObject;
                    valueText = existing.Find("ScoreText")?.GetComponent<TextMeshProUGUI>();
                }
            }
        }

        if (panel == null)
        {
            panel = CreateStatPanel(objectName, label, defaultValue, position, out valueText);
            MarkSceneDirty();
            return;
        }

        ConfigureHudStatPanel(panel, valueText, label, defaultValue, position);
    }

    void ConfigureHudStatPanel(
        GameObject panel,
        TextMeshProUGUI valueText,
        string label,
        string defaultValue,
        Vector2 position)
    {
        if (panel == null)
        {
            return;
        }

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        if (panelRect != null)
        {
            panelRect.anchoredPosition = position;
            panelRect.sizeDelta = new Vector2(280f, 50f);
        }

        if (valueText != null)
        {
            ConfigureStatRow(panel.transform, label, valueText, defaultValue);
        }
    }

    void MarkSceneDirty()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(this);
            if (gameObject.scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
        }
#endif
    }

    GameObject CreateStatPanel(string panelName, string label, string defaultValue, Vector2 anchoredPosition, out TextMeshProUGUI valueText)
    {
        GameObject panel = Instantiate(scoreIcon, scoreIcon.transform.parent);
        panel.name = panelName;

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchoredPosition = anchoredPosition;

        Transform valueTransform = panel.transform.Find("ScoreText");
        valueText = valueTransform != null ? valueTransform.GetComponent<TextMeshProUGUI>() : null;
        if (valueText != null)
        {
            ConfigureStatRow(panel.transform, label, valueText, defaultValue);
        }

        return panel;
    }

    void ConfigureStatRow(Transform panelTransform, string label, TextMeshProUGUI valueText, string defaultValue)
    {
        RectTransform panelRect = panelTransform as RectTransform;
        if (panelRect != null)
        {
            panelRect.sizeDelta = new Vector2(280f, 50f);
        }

        Transform labelTransform = panelTransform.Find("IconText");
        if (labelTransform != null)
        {
            RectTransform labelRect = labelTransform.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 0f);
            labelRect.anchorMax = new Vector2(0.55f, 1f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.offsetMin = new Vector2(12f, 4f);
            labelRect.offsetMax = new Vector2(-4f, -4f);

            TextMeshProUGUI labelText = labelTransform.GetComponent<TextMeshProUGUI>();
            if (labelText != null)
            {
                labelText.text = label;
                labelText.fontSize = 32f;
                labelText.alignment = TextAlignmentOptions.MidlineLeft;
                labelText.overflowMode = TextOverflowModes.Overflow;
                labelText.textWrappingMode = TextWrappingModes.NoWrap;
            }
        }

        if (valueText == null)
        {
            return;
        }

        RectTransform valueRect = valueText.rectTransform;
        valueRect.anchorMin = new Vector2(0.55f, 0f);
        valueRect.anchorMax = new Vector2(1f, 1f);
        valueRect.pivot = new Vector2(1f, 0.5f);
        valueRect.anchoredPosition = Vector2.zero;
        valueRect.offsetMin = new Vector2(4f, 4f);
        valueRect.offsetMax = new Vector2(-12f, -4f);
        valueText.text = defaultValue;
        valueText.fontSize = 34f;
        valueText.alignment = TextAlignmentOptions.MidlineRight;
        valueText.overflowMode = TextOverflowModes.Overflow;
        valueText.textWrappingMode = TextWrappingModes.NoWrap;
    }

    void EnsureGameOverStatsRows()
    {
        if (gameOverPanel == null)
        {
            return;
        }

        Transform statsPanel = gameOverPanel.transform.Find("Panel");
        Transform distanceRow = statsPanel != null ? statsPanel.Find("TotalDistance") : null;
        if (statsPanel == null || distanceRow == null)
        {
            return;
        }

        if (totalCoinText == null)
        {
            totalCoinText = BindGameOverStatRow(statsPanel, distanceRow, "TotalCoins", "Total Coins", coins.ToString());
        }

        if (totalLivesText == null)
        {
            totalLivesText = BindGameOverStatRow(statsPanel, distanceRow, "TotalLives", "Lives Left", lives.ToString());
        }

        LayoutGameOverStatsPanel(statsPanel);
    }

    TextMeshProUGUI BindGameOverStatRow(
        Transform parent,
        Transform templateRow,
        string rowName,
        string label,
        string value)
    {
        Transform existingRow = parent.Find(rowName);
        if (existingRow != null)
        {
            return AssignGameOverRowTexts(existingRow, label, value);
        }

        TextMeshProUGUI createdText = CreateGameOverStatRow(parent, templateRow, rowName, label, value, 0f);
        MarkSceneDirty();
        return createdText;
    }

    void LayoutGameOverStatsPanel(Transform statsPanel)
    {
        const float firstRowY = -42f;
        const float rowStep = 84f;

        PositionGameOverRow(statsPanel.Find("TotalDistance"), firstRowY);
        PositionGameOverRow(statsPanel.Find("TotalCoins"), firstRowY - rowStep);
        PositionGameOverRow(statsPanel.Find("TotalLives"), firstRowY - rowStep * 2f);
        PositionGameOverRow(statsPanel.Find("MaximumSpeed"), firstRowY - rowStep * 3f);

        if (statsPanel is RectTransform panelRect)
        {
            panelRect.sizeDelta = new Vector2(panelRect.sizeDelta.x, 460f);
            panelRect.anchoredPosition = new Vector2(0f, -70f);
        }
    }

    void PositionGameOverRow(Transform row, float anchoredY)
    {
        if (row == null)
        {
            return;
        }

        RectTransform rowRect = row as RectTransform;
        if (rowRect == null)
        {
            return;
        }

        rowRect.anchorMin = new Vector2(0f, 1f);
        rowRect.anchorMax = new Vector2(1f, 1f);
        rowRect.pivot = new Vector2(0.5f, 0.5f);
        rowRect.anchoredPosition = new Vector2(0f, anchoredY);
        rowRect.sizeDelta = new Vector2(0f, 78f);
    }

    TextMeshProUGUI CreateGameOverStatRow(
        Transform parent,
        Transform templateRow,
        string rowName,
        string label,
        string value,
        float anchoredY)
    {
        Transform existingRow = parent.Find(rowName);
        if (existingRow != null)
        {
            return AssignGameOverRowTexts(existingRow, label, value);
        }

        GameObject row = Instantiate(templateRow.gameObject, parent);
        row.name = rowName;

        RectTransform rowRect = row.GetComponent<RectTransform>();
        if (rowRect != null)
        {
            rowRect.anchoredPosition = new Vector2(rowRect.anchoredPosition.x, anchoredY);
        }

        return AssignGameOverRowTexts(row.transform, label, value);
    }

    TextMeshProUGUI AssignGameOverRowTexts(Transform row, string label, string value)
    {
        TextMeshProUGUI valueText = null;

        foreach (TextMeshProUGUI tmp in row.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            float x = tmp.rectTransform.anchoredPosition.x;

            if (x < -100f)
            {
                tmp.text = label;
            }
            else if (x > 100f)
            {
                tmp.text = value;
                valueText = tmp;
            }
            else
            {
                tmp.text = "=";
            }
        }

        return valueText;
    }

    void MaximumSpeed()
    {
        float currentSpeed = carController.CarSpeed();
        if (currentSpeed > maximumSpeed)
        {
            maximumSpeed = currentSpeed;
        }

        if (maximumSpeedText != null)
        {
            maximumSpeedText.text = maximumSpeed.ToString("0") + " km/h";
        }
    }

    public void TryAgain()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
        carTransform = controller != null ? controller.transform : null;
    }
}
