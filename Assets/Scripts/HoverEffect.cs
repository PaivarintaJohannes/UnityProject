using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] float _hoverScaleIncrease = 1.1f;
    [SerializeField] float _clickScaleIncrease = 1.3f;
    [SerializeField] float _scaleSpeed = 15f;

    Vector3 _originalScale;
    Vector3 _targetScale;
    Selectable _selectable;

    void Awake()
    {
        _originalScale = transform.localScale;
        _targetScale = _originalScale;
        _selectable = GetComponent<Selectable>();
    }

    void Update()
    {
        // Reset scale if the button or its parent CanvasGroup is no longer interactable
        if (_selectable != null && !_selectable.IsInteractable())
        {
            _targetScale = _originalScale;
        }

        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * _scaleSpeed);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_selectable != null && !_selectable.IsInteractable()) return;
        transform.localScale = _originalScale * _clickScaleIncrease;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_selectable != null && !_selectable.IsInteractable()) return;
        _targetScale = _originalScale * _hoverScaleIncrease;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _targetScale = _originalScale;
    }
}
