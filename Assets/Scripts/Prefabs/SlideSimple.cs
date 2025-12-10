using UnityEngine;
using DG.Tweening;

public class SlideSimple : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private Ease easeType = Ease.OutBack;

    private Vector3 targetPosition;
    private Vector3 hiddenPosition;
    private bool isVisible = false;
    private Sequence slideSequence;

    void Awake()
    {
        // Сохраняем текущую позицию как целевую
        targetPosition = transform.position;

        // Рассчитываем скрытую позицию (ниже экрана)
        CalculateHiddenPosition();

        // Сразу скрываем элемент
        transform.position = hiddenPosition;
    }

    void OnDisable()
    {
        slideSequence?.Kill();
    }

    private void CalculateHiddenPosition()
    {
        // Получаем высоту Canvas
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            float canvasHeight = canvas.GetComponent<RectTransform>().rect.height;
            hiddenPosition = targetPosition - new Vector3(0, canvasHeight + 200, 0);
        }
        else
        {
            // Fallback: просто смещаем вниз
            hiddenPosition = targetPosition - new Vector3(0, 1000, 0);
        }
    }

    public void ToggleSlide()
    {
        if (isVisible)
        {
            SlideOut();
        }
        else
        {
            SlideIn();
        }
    }

    public void SlideIn()
    {
        if (slideSequence != null && slideSequence.IsActive())
            slideSequence.Kill();

        slideSequence = DOTween.Sequence();
        slideSequence.Append(transform.DOMove(targetPosition, slideDuration)
            .SetEase(easeType));

        isVisible = true;
        Debug.Log("Sliding IN");
    }

    public void SlideOut()
    {
        if (slideSequence != null && slideSequence.IsActive())
            slideSequence.Kill();

        slideSequence = DOTween.Sequence();
        slideSequence.Append(transform.DOMove(hiddenPosition, slideDuration)
            .SetEase(easeType));

        isVisible = false;
        Debug.Log("Sliding OUT");
    }
}