
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;

public class PunchCardDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Level Settings")]
    public string levelSceneName = "Shift01";

    [Header("Drag Settings")]
    public float dragThreshold = 150f;
    public float maxDragDistance = 300f;

    [Header("Animation")]
    public float returnSpeed = 10f;
    public float dropSpeed = 800f;

    private RectTransform rectTransform;
    private RectTransform parentRect;

    private Vector2 originalPosition;
    private Vector2 pointerStartPosition;

    private bool isStartingLevel = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = rectTransform.parent as RectTransform;

        originalPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isStartingLevel) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out pointerStartPosition
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isStartingLevel) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 currentPointerPosition))
        {
            Vector2 difference = currentPointerPosition - pointerStartPosition;

            // Only allow downward movement.
            float newY = Mathf.Clamp(
                originalPosition.y + difference.y,
                originalPosition.y - maxDragDistance,
                originalPosition.y
            );

            rectTransform.anchoredPosition = new Vector2(
                originalPosition.x,
                newY
            );
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isStartingLevel) return;

        float distanceDragged =
            originalPosition.y - rectTransform.anchoredPosition.y;

        if (distanceDragged >= dragThreshold)
        {
            isStartingLevel = true;
            StartCoroutine(DropAndLoadLevel());
        }
        else
        {
            StartCoroutine(ReturnCard());
        }
    }

    IEnumerator ReturnCard()
    {
        while (Vector2.Distance(
            rectTransform.anchoredPosition,
            originalPosition) > 1f)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(
                rectTransform.anchoredPosition,
                originalPosition,
                Time.deltaTime * returnSpeed
            );

            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
    }

    IEnumerator DropAndLoadLevel()
    {
        Vector2 targetPosition = originalPosition -
            new Vector2(0, maxDragDistance);

        while (Vector2.Distance(
            rectTransform.anchoredPosition,
            targetPosition) > 1f)
        {
            rectTransform.anchoredPosition = Vector2.MoveTowards(
                rectTransform.anchoredPosition,
                targetPosition,
                dropSpeed * Time.deltaTime
            );

            yield return null;
        }

        SceneManager.LoadScene(levelSceneName);
    }
}
