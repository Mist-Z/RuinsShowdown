using CommonX;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class OnlineStateButton : MonoBehaviour
{
    private string statename;
    private string username;
    private Text nameComponet;
    [LuaCallCSharp]
    private void Start()
    {
        nameComponet = transform.GetChild(0).GetComponent<Text>();
        statename = nameComponet.text;
        username = transform.parent.GetChild(1).GetComponent<Text>().text;
    }
    [LuaCallCSharp]
    private void Update()
    {
        string newname = nameComponet.text;
        if(!newname.Equals(statename))
        {
            SetState(newname);
            statename = newname;
        }
        if(PhotonManager.Instance.OnliState == OnlineState.Prepare && newname == "在线")
        {
            nameComponet.text = "邀请";
        }
        else if(PhotonManager.Instance.OnliState != OnlineState.Prepare && newname == "邀请")
        {
            nameComponet.text = "在线";
        }
    }
    [LuaCallCSharp]
    private void SetState(string statename)
    {
        switch (statename)
        {
            case "邀请":
                transform.GetComponent<Image>().color = new Color(1, 1, 1, 1);
                transform.GetComponent<Button>().onClick.AddListener(() =>
                {
                    //发送邀请消息
                    Dictionary<byte, object> data = new Dictionary<byte, object>();
                    data.Add((byte)ParamterCode.Partnername, username);
                    PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendInvite, data, true);
                });
                break;
            case "在线":
                transform.GetComponent<Image>().color = new Color(0, 0, 0, 0.2f);
                transform.GetComponent<Button>().onClick.RemoveAllListeners();
                break;
            case "准备中":
                transform.GetComponent<Image>().color = new Color(0, 0, 0, 0.5f);
                transform.GetComponent<Button>().onClick.RemoveAllListeners();
                break;
            case "游戏中":
                transform.GetComponent<Image>().color = new Color(0, 0, 0, 0);
                transform.GetComponent<Button>().onClick.RemoveAllListeners();
                break;

            default:
                break;
        }
    }
}