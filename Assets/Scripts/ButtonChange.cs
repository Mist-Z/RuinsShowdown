using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonChange : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private Vector2 initialSize; // ≥ı º¥Û–°
    private Text childText;
    private int _initialSize;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        childText = transform.GetChild(0).GetComponent<Text>();
        initialSize = rectTransform.sizeDelta;
        _initialSize = childText.fontSize;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        rectTransform.sizeDelta = new Vector2(initialSize.x * 1.2f, initialSize.y * 1.2f);
        childText.fontSize = (int)(_initialSize * 1.2f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.sizeDelta = initialSize;
        childText.fontSize = _initialSize;
    }
}
