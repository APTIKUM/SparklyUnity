using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class CardController : MonoBehaviour
{
    [Header("Ссылки на объекты")]
    public Button cardButton;
    public GameObject frontSide;
    public GameObject backSide;
    public Image itemImage;

    [Header("Настройки анимации")]
    public float flipDuration = 0.5f;
    public float clickScale = 0.95f;
    public float hoverScale = 1.05f;
    public float matchedAlpha = 0.4f;

    [Header("Настройки изображения")]
    public float itemImageScale = 0.8f;

    [Header("Данные карточки")]
    public int cardId;


    public bool IsSelected { get; set; }

    // Приватные переменные
    private bool isFlipped = false;
    private bool isAnimating = false;
    private bool isMatched = false;
    private GameManager gameManager;

    void Start()
    {
        // Настраиваем кнопку
        if (cardButton != null)
        {
            cardButton.onClick.AddListener(OnCardClicked);
            SetupHoverEffects();
        }

        // Сбрасываем карточку в начальное состояние
        ResetCard();
    }

    void SetupHoverEffects()
    {
        // Добавляем EventTrigger для эффектов наведения
        EventTrigger trigger = cardButton.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = cardButton.gameObject.AddComponent<EventTrigger>();
        }
    }

    public void Initialize(int id, Sprite itemSprite, GameManager manager)
    {
        cardId = id;
        gameManager = manager;

        if (itemImage != null && itemSprite != null)
        {
            itemImage.sprite = itemSprite;

            // Масштабируем изображение, чтобы оно вписывалось в карточку
            ScaleItemImage();
        }

        ResetCard();
    }

    void ScaleItemImage()
    {
        if (itemImage == null) return;

        // Получаем RectTransform изображения
        RectTransform imageRect = itemImage.GetComponent<RectTransform>();
        if (imageRect == null) return;

        // Устанавливаем anchor в центр
        imageRect.anchorMin = new Vector2(0.5f, 0.5f);
        imageRect.anchorMax = new Vector2(0.5f, 0.5f);
        imageRect.pivot = new Vector2(0.5f, 0.5f);

        var originalSize = imageRect.sizeDelta;

        // Или автоматически подгоняем под размер карточки:
        float cardWidth = GetComponent<RectTransform>().rect.width;

        float targetWidth = cardWidth * itemImageScale;
        float targetHeight = targetWidth / (originalSize.x / originalSize.y);
        imageRect.sizeDelta = new Vector2(targetWidth, targetHeight);
    }

    void OnCardClicked()
    {

        if (CanBeFlipped())
        {
            IsSelected = true;
            ScaleItemImage();
            StartCoroutine(FlipCardAnimation());
        }
    }

    bool CanBeFlipped()
    {
        return !isAnimating && !isMatched && !isFlipped &&
               gameManager != null && gameManager.CanFlipCard() && !IsSelected;
    }

    IEnumerator FlipCardAnimation()
    {
        isAnimating = true;

        // 1. Эффект нажатия
        yield return StartCoroutine(ScaleAnimation(transform,
            Vector3.one,
            new Vector3(clickScale, clickScale, clickScale),
            0.05f));

        // 2. Анимация переворота
        yield return StartCoroutine(FlipAnimation());

        // 3. Возврат к нормальному размеру
        yield return StartCoroutine(ScaleAnimation(transform,
            new Vector3(clickScale, clickScale, clickScale),
            Vector3.one,
            0.05f));

        isAnimating = false;

        if (gameManager != null && isFlipped)
        {
            gameManager.OnCardFlipped(this);
        }
    }

    IEnumerator FlipAnimation()
    {
        float halfDuration = flipDuration / 2f;
        bool wasFlipped = isFlipped;
        isFlipped = !isFlipped;

        // Определяем какую сторону скрываем, какую показываем
        GameObject hideSide = wasFlipped ? frontSide : backSide;
        GameObject showSide = wasFlipped ? backSide : frontSide;

        // Первая половина анимации: скрываем текущую сторону
        float elapsedTime = 0f;
        while (elapsedTime < halfDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / halfDuration;
            float scaleX = Mathf.Lerp(1f, 0f, progress);

            hideSide.transform.localScale = new Vector3(scaleX, 1f, 1f);
            yield return null;
        }

        // Переключаем видимость сторон
        hideSide.SetActive(false);
        showSide.SetActive(true);
        showSide.transform.localScale = new Vector3(0f, 1f, 1f);

        // Вторая половина анимации: показываем новую сторону
        elapsedTime = 0f;
        while (elapsedTime < halfDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / halfDuration;
            float scaleX = Mathf.Lerp(0f, 1f, progress);

            showSide.transform.localScale = new Vector3(scaleX, 1f, 1f);
            yield return null;
        }

        // Финальное состояние
        showSide.transform.localScale = Vector3.one;
    }

    // Переворот обратно (когда карты не совпали)
    public IEnumerator FlipBack()
    {
        if (!isAnimating && isFlipped)
        {
            yield return StartCoroutine(FlipAnimation());
            IsSelected = false;
        }
    }

    // Установка карточки как найденной пары
    public void SetMatched()
    {
        if (isMatched) return;

        isMatched = true;

        if (cardButton != null)
        {
            cardButton.interactable = false;
        }

        // Запускаем эффект для найденной пары
        StartCoroutine(MatchedEffect());
    }

    IEnumerator MatchedEffect()
    {
        // Небольшая задержка
        yield return new WaitForSeconds(0.2f);

        // Пульсация
        for (int i = 0; i < 2; i++)
        {
            yield return StartCoroutine(ScaleAnimation(transform,
                Vector3.one,
                new Vector3(1.1f, 1.1f, 1.1f),
                0.1f));

            yield return StartCoroutine(ScaleAnimation(transform,
                new Vector3(1.1f, 1.1f, 1.1f),
                Vector3.one,
                0.1f));
        }

        // Плавное уменьшение прозрачности
        Image[] images = frontSide.GetComponentsInChildren<Image>();
        float fadeDuration = 0.5f;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / fadeDuration;
            float alpha = Mathf.Lerp(1f, matchedAlpha, progress);

            foreach (Image img in images)
            {
                Color color = img.color;
                color.a = alpha;
                img.color = color;
            }

            yield return null;
        }
    }

    // Сброс карточки в начальное состояние
    public void ResetCard()
    {
        isFlipped = false;
        isMatched = false;
        isAnimating = false;

        if (cardButton != null)
        {
            cardButton.interactable = true;
        }

        frontSide.SetActive(false);
        backSide.SetActive(true);

        // Сбрасываем scale
        frontSide.transform.localScale = Vector3.one;
        backSide.transform.localScale = Vector3.one;
        transform.localScale = Vector3.one;

        // Сбрасываем прозрачность
        Image[] images = frontSide.GetComponentsInChildren<Image>();
        foreach (Image img in images)
        {
            Color color = img.color;
            color.a = 1f;
            img.color = color;
        }
    }

    // Вспомогательная корутина для анимации масштабирования
    IEnumerator ScaleAnimation(Transform target, Vector3 fromScale, Vector3 toScale, float duration)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / duration;
            target.localScale = Vector3.Lerp(fromScale, toScale, progress);
            yield return null;
        }

        target.localScale = toScale;
    }

    // Эффекты при наведении курсора
    void OnPointerEnter()
    {
        if (!isAnimating && !isMatched && !isFlipped)
        {
            StartCoroutine(ScaleAnimation(transform,
                Vector3.one,
                new Vector3(hoverScale, hoverScale, hoverScale),
                0.1f));
        }
    }

    void OnPointerExit()
    {
        if (!isAnimating && !isMatched)
        {
            StartCoroutine(ScaleAnimation(transform,
                transform.localScale,
                Vector3.one,
                0.1f));
        }
    }

    // Свойства для доступа извне
    public bool IsFlipped => isFlipped;
    public bool IsMatched => isMatched;
    public bool IsAnimating => isAnimating;
    public int CardId => cardId;
}