using Tutorial;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class TextColorChange : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Color normalColor, highlightedColor;
    private Text text;
    [CSharpCallLua]
    private void Start()
    {
        text = GetComponent<Text>();
        text.color = normalColor;
        
    }
    [CSharpCallLua]
    public void OnPointerEnter(PointerEventData eventData)
    {
        //text.color = highlightedColor;
    }
    [CSharpCallLua]
    public void OnPointerExit(PointerEventData eventData)
    {
        //text.color = normalColor;
    }

}
