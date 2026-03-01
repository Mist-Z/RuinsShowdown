using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CommonX;
using XLua;
[Hotfix]
public class SelectManager : MonoBehaviour
{
    public GameObject w_Text, a_Text, Player;
    public Button left, right, confirmBtn;
    bool isCofirm = false;
    public Text lastTime;
    int time = 5;
    [CSharpCallLua]
    private void Start()
    {
        left.onClick.AddListener(OnSetectPlayer);
        right.onClick.AddListener(OnSetectPlayer);
        confirmBtn.onClick.AddListener(() =>
        {
            isCofirm = true;
            confirmBtn.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            confirmBtn.transform.GetChild(0).GetComponent<Text>().color = new Color(0, 0, 0, 0.6f);
            confirmBtn.GetComponent<Button>().onClick.RemoveAllListeners();
        });
        OnCountDown();
    }
    [CSharpCallLua]
    private void OnCountDown()
    {
        lastTime.text = "倒计时： " + time.ToString();
        time--;
        if(time == -1)
        {
            PhotonManager.Instance.IsMan = w_Text.activeSelf;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.IsMan, w_Text.activeSelf);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.GetCareer, data, true);
            if(!PhotonManager.Instance.IsOne)
            {
                SceneManager.LoadScene("Game");
            }
            else
            {
                SceneManager.LoadScene("Training camp");
            }
        }
        Invoke(nameof(OnCountDown), 1);
    }
    [CSharpCallLua]
    private void OnSetectPlayer()
    {
        //if (isCofirm) 
        //{
        //    PhotonManager.Instance.ShowTip("已经选择，无法修改", 2f);
        //    return;
        //}
        //if (w_Text.activeSelf)
        //{
        //    w_Text.SetActive(false);
        //    a_Text.SetActive(true);
        //    Player.transform.GetChild(0).gameObject.SetActive(false);
        //    Player.transform.GetChild(1).gameObject.SetActive(true);
        //}
        //else
        //{
        //    w_Text.SetActive(true);
        //    a_Text.SetActive(false);
        //    Player.transform.GetChild(0).gameObject.SetActive(true);
        //    Player.transform.GetChild(1).gameObject.SetActive(false);
        //}
    }
}
