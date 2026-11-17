using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public abstract class Window : MonoBehaviour
{
    private const float HiddenAlpha = 0f;
    private const float VisibleAlpha = 1f;

    private CanvasGroup _canvasGroup;

    protected virtual void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Show()
    {
        SetVisibility(true);
    }

    public void Hide()
    {
        SetVisibility(false);
    }

    private void SetVisibility(bool isVisible)
    {
        _canvasGroup.alpha = isVisible ? VisibleAlpha : HiddenAlpha;
        _canvasGroup.interactable = isVisible;
        _canvasGroup.blocksRaycasts = isVisible;
    }
}