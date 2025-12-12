using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public enum DifficultyLevel
{
    Easy,       // Простой
    Medium,     // Нормальный
    Hard        // Сложный
}

public class GameManager : MonoBehaviour
{
    [Header("Настройки сложности")]
    public DifficultyLevel currentDifficulty = DifficultyLevel.Easy;

    [System.Serializable]
    public class DifficultySettings
    {
        public DifficultyLevel level;
        public string levelName;
        public int pairsCount;           // Количество пар
        public int gridColumns;          // Количество столбцов
        public float cardAspectRatio = 1.63f; // Соотношение сторон карточки
    }

    public DifficultySettings[] difficultySettings = new DifficultySettings[]
    {
        new DifficultySettings { level = DifficultyLevel.Easy, levelName = "Простой", pairsCount = 6, gridColumns = 4 },
        new DifficultySettings { level = DifficultyLevel.Medium, levelName = "Нормальный", pairsCount = 10, gridColumns = 5 },
        new DifficultySettings { level = DifficultyLevel.Hard, levelName = "Сложный", pairsCount = 15, gridColumns = 6 }
    };

    [Header("Префабы и спрайты")]
    public GameObject cardPrefab;
    public GridLayoutGroup cardGrid;
    public RectTransform cardContainer;
    public Sprite[] cardSprites;

    [Header("UI элементы - Меню")]
    public GameObject menuPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;

    [Header("UI элементы - Игра")]
    public GameObject gamePanel;
    public TMP_Text movesText;
    public TMP_Text pairsText;
    public TMP_Text difficultyText;
    public TMP_Text timerText;
    public Button restartButton;
    public Button backToMenuButton;

    [Header("UI элементы - Победа")]
    public GameObject winPanel;
    public TMP_Text winMovesText;
    public TMP_Text winTimeText;
    //public Button mainMenuButton;

    // Игровые переменные
    private List<CardController> cards = new List<CardController>();
    private CardController firstCard;
    private CardController secondCard;
    private bool canFlip = true;
    private bool isGameActive = false;

    private int movesCount = 0;
    private int foundPairs = 0;
    private int totalPairs = 0;

    private float gameTime = 0f;

    void Start()
    {
        // Настраиваем кнопки меню
        easyButton.onClick.AddListener(() => StartGame(DifficultyLevel.Easy));
        mediumButton.onClick.AddListener(() => StartGame(DifficultyLevel.Medium));
        hardButton.onClick.AddListener(() => StartGame(DifficultyLevel.Hard));

        // Настраиваем кнопки игры
        restartButton.onClick.AddListener(RestartGame);
        backToMenuButton.onClick.AddListener(BackToMenu);

        // Настраиваем кнопки экрана победы
        //mainMenuButton.onClick.AddListener(BackToMenu);

        // Показываем меню при старте
        ShowMenu();
    }

    void Update()
    {
        if (isGameActive)
        {
            gameTime += Time.deltaTime;
            UpdateTimer();
        }
    }

    void ShowMenu()
    {
        isGameActive = false;
        menuPanel.SetActive(true);
        gamePanel.SetActive(false);
        winPanel.SetActive(false);

        ClearGameBoard();
    }

    void StartGame(DifficultyLevel difficulty)
    {
        currentDifficulty = difficulty;

        // Сбрасываем игровые переменные
        movesCount = 0;
        foundPairs = 0;
        gameTime = 0f;
        firstCard = null;
        secondCard = null;
        canFlip = true;
        isGameActive = true;

        // Скрываем меню, показываем игровой UI
        menuPanel.SetActive(false);
        gamePanel.SetActive(true);
        winPanel.SetActive(false);

        // Создаем игровое поле
        CreateGameBoard();
        UpdateUI();
    }

    void CreateGameBoard()
    {
        // Очищаем предыдущее поле
        ClearGameBoard();

        // Получаем настройки для выбранной сложности
        DifficultySettings settings = GetDifficultySettings(currentDifficulty);
        totalPairs = settings.pairsCount;

        // Настраиваем сетку
        SetupGridLayout(settings);

        // Создаем карточки
        GenerateCards(settings.pairsCount);

        // Обновляем текст сложности
        UpdateDifficultyText();
    }

    DifficultySettings GetDifficultySettings(DifficultyLevel level)
    {
        foreach (DifficultySettings settings in difficultySettings)
        {
            if (settings.level == level)
                return settings;
        }
        return difficultySettings[0]; // Возвращаем легкий по умолчанию
    }

    void SetupGridLayout(DifficultySettings settings)
    {
        if (cardGrid == null || cardContainer == null) return;

        // Устанавливаем количество столбцов
        cardGrid.constraintCount = settings.gridColumns;

        // Рассчитываем размер карточек
        CalculateCardSize(settings);
    }

    void CalculateCardSize(DifficultySettings settings)
    {
        if (cardGrid == null || cardContainer == null) return;

        // Получаем размер контейнера
        float containerWidth = cardContainer.rect.width;
        float containerHeight = cardContainer.rect.height;

        // Рассчитываем количество строк и столбцов
        int columns = settings.gridColumns;
        int totalCards = settings.pairsCount * 2;
        int rows = Mathf.CeilToInt((float)totalCards / columns);

        // Учитываем отступы
        float spacingX = cardGrid.spacing.x;
        float spacingY = cardGrid.spacing.y;

        // Рассчитываем доступное пространство
        float availableWidth = containerWidth - ((columns - 1) * spacingX);
        float availableHeight = containerHeight - ((rows - 1) * spacingY);

        // Рассчитываем максимальные размеры
        float maxCardWidth = availableWidth / columns;
        float maxCardHeight = availableHeight / rows;

        // Подбираем размер с учетом соотношения сторон
        float cardWidth, cardHeight;

        if (maxCardWidth < maxCardHeight / settings.cardAspectRatio)
        {
            // Ограничено по ширине
            cardWidth = maxCardWidth;
            cardHeight = cardWidth * settings.cardAspectRatio;
        }
        else
        {
            // Ограничено по высоте
            cardHeight = maxCardHeight;
            cardWidth = cardHeight / settings.cardAspectRatio;
        }

        // Устанавливаем размер с небольшим запасом
        cardGrid.cellSize = new Vector2(cardWidth * 0.95f, cardHeight * 0.95f);
    }

    void GenerateCards(int pairsCount)
    {
        // Создаем список ID карточек
        List<int> cardIds = new List<int>();
        for (int i = 0; i < pairsCount; i++)
        {
            cardIds.Add(i);
            cardIds.Add(i);
        }

        // Перемешиваем карточки
        ShuffleList(cardIds);

        // Создаем карточки
        for (int i = 0; i < cardIds.Count; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, cardGrid.transform);
            CardController card = cardObj.GetComponent<CardController>();

            if (card != null)
            {
                // Выбираем спрайт для карточки
                int spriteIndex = cardIds[i] % cardSprites.Length;
                Sprite cardSprite = cardSprites[spriteIndex];

                // Настраиваем карточку
                card.Initialize(cardIds[i], cardSprite, this);

                cards.Add(card);
            }
        }
    }

    void ShuffleList<T>(List<T> list)
    {
        // Алгоритм Фишера-Йетса для перемешивания
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void ClearGameBoard()
    {
        // Удаляем все карточки
        foreach (CardController card in cards)
        {
            if (card != null && card.gameObject != null)
            {
                Destroy(card.gameObject);
            }
        }
        cards.Clear();
    }

    // Вызывается когда карточка перевернута
    public void OnCardFlipped(CardController card)
    {
        if (!canFlip || !isGameActive) return;

        Debug.Log($"card {card.CardId} flipped!");

        if (firstCard == null)
        {
            firstCard = card;
        }
        else if (secondCard == null)
        {
            secondCard = card;
            movesCount++;
            StartCoroutine(CheckMatch());
        }

        UpdateUI();
    }

    IEnumerator CheckMatch()
    {
        canFlip = false;

        // Небольшая задержка перед проверкой
        yield return new WaitForSeconds(0.4f);

        if (firstCard.CardId == secondCard.CardId)
        {
            // Пара найдена
            firstCard.SetMatched();
            secondCard.SetMatched();

            foundPairs++;

            // Проверяем завершение игры
            if (foundPairs >= totalPairs)
            {
                GameComplete();
            }
        }
        else
        {
            // Не совпало - переворачиваем обратно
            yield return firstCard.FlipBack();
            yield return secondCard.FlipBack();
        }

        // Сбрасываем выбранные карточки
        firstCard.IsSelected = false;
        secondCard.IsSelected= false;
        firstCard = null;
        secondCard = null;
        canFlip = true;
    }

    void GameComplete()
    {
        isGameActive = false;
        // Показываем экран победы
        ShowWinScreen();
    }

    void ShowWinScreen()
    {
        winPanel.SetActive(true);

        int minutes = Mathf.FloorToInt(gameTime / 60);
        int seconds = Mathf.FloorToInt(gameTime % 60);

        winMovesText.text = $"Ходов: {movesCount}";
        winTimeText.text = $"Время: {minutes:00}:{seconds:00}";
    }

    void UpdateUI()
    {
        if (movesText != null)
            movesText.text = $"Ходы: {movesCount}";

        if (pairsText != null)
            pairsText.text = $"Пары: {foundPairs}/{totalPairs}";
    }

    void UpdateTimer()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60);
            int seconds = Mathf.FloorToInt(gameTime % 60);
            timerText.text = $"Время: {minutes:00}:{seconds:00}";
        }
    }

    void UpdateDifficultyText()
    {
        if (difficultyText != null)
        {
            DifficultySettings settings = GetDifficultySettings(currentDifficulty);
            difficultyText.text = $"{settings.levelName}";
        }
    }

    void RestartGame()
    {
        StartGame(currentDifficulty);
    }

    void BackToMenu()
    {
        ShowMenu();
    }

    public bool CanFlipCard()
    {
        return canFlip && isGameActive && (firstCard == null || secondCard == null) && cards.Count(c => c.IsSelected) <= 1;
    }
}