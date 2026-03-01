using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShowIntroduce : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject canvas;
    public int number = 0;
    private Transform introducePanel;
    private Text tot;

    private void Start()
    {
        introducePanel = canvas.transform.Find("IntroducePanel");
        tot = introducePanel.GetChild(0).GetComponent<Text>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(tot != null)
        {   
            //鼠标移入时显示文本
            introducePanel.gameObject.SetActive(true);
            if (PhotonManager.Instance.IsMan)
            {
                tot.text = TraiingManager.instance.skillman[number];
            }
            else
            {
                tot.text = TraiingManager.instance.skillwoman[number];
            }
        }   
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if(tot != null)
        {
            //鼠标移出时隐藏文本
            introducePanel.gameObject.SetActive(false);
            tot.text = "";
        }
    }   
}
