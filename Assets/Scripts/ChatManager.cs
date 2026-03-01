using CommonX;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Xml.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    public static ChatManager Instance;
    [Header("好友名片预制体")]
    public GameObject FriendCardPrefab;
    [Header("对象消息预制体")]
    public GameObject ChatMessage;
    [Header("自身消息预制体")]
    public GameObject SelfMessage;
    [Header("好友名片生成的父物体")]
    public Transform ContenTra;
    [Header("聊天消息的父物体")]
    public Transform ContenChat;
    [Header("消息输入框")]
    public InputField ChatIF;
    [Header("聊天记录面板")]
    public Transform ChatPanel;
    [Header("聊天对象")]
    public Text ChatPartnerText;
    [Header("群聊按键")]
    public Button ChatBtn;
    private string partnername;
    private Dictionary<string, GameObject> playerDict = new Dictionary<string, GameObject>();
    private Dictionary<string, ChatWrite> chatRecords = new Dictionary<string, ChatWrite>();
    private ChatWrite groupChat = new ChatWrite();
    private bool isGroupChat = false;
    private int groupUnreadNumber = 0;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        ChatBtn.onClick.AddListener(() => {
            isGroupChat = true;
            partnername = null;
            ChatWrite.currentChat = null;
            groupUnreadNumber = 0;
            ChatBtn.transform.Find("UnreadMessages").gameObject.SetActive(false);
            ChatPanel.gameObject.SetActive(true);
            ChatPartnerText.text = "聊天大厅";
            foreach (Transform item in ContenChat.transform)
            {
                Destroy(item.gameObject);
            }
            foreach (PlayerMessage message in groupChat.Messages)
            {
                if (message.Username == PhotonManager.Instance.Username)
                {
                    GameObject mess = GameObject.Instantiate(SelfMessage, ContenChat);
                    mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                    mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                    mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
                }
                else
                {
                    GameObject mess = GameObject.Instantiate(ChatMessage, ContenChat);
                    mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                    mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                    mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
                }
            }
        });
    }
    private void Update()
    {
        if (ChatPanel.gameObject.activeSelf && ChatIF.text != "" && Input.GetKeyDown(KeyCode.Return))
        {
            if (!isGroupChat)
            {
                SendMessage(PhotonManager.Instance.Username,
                ChatIF.text, partnername);
            }
            else
            {
                SendGroupChatMessage(PhotonManager.Instance.Username,
                ChatIF.text);
            }
        }
        if (!ChatPanel.gameObject.activeSelf)
        {
            ChatWrite.currentChat = null;
            isGroupChat = false;
        }
    }
    //发送消息
    private void SendMessage(string username, string message, string partnername)
    {
        if(!playerDict.ContainsKey(partnername))
        {
            PhotonManager.Instance.ShowTip("该玩家已下线，无法发送", 1.5f);
            return;
        }
        if (playerDict[partnername].transform.GetChild(3)
                .GetChild(0).GetComponent<Text>().text == "游戏中")
        {
            PhotonManager.Instance.ShowTip("该玩家正在进行游戏，无法发送", 1.5f);
            return;
        }
        PlayerMessage tempMessage = new PlayerMessage()
        { Message = message, Username = username, WriteTime = System.DateTime.Now, Partnername = partnername };
        //生成并记录消息
        GameObject mess = GameObject.Instantiate(SelfMessage, ContenChat);
        mess.transform.Find("Image/Name").GetComponent<Text>().text = username;
        mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message;
        mess.transform.Find("Time").GetComponent<Text>().text = tempMessage.WriteTime.ToString();
        chatRecords[partnername].WriteChat(tempMessage);
        //序列化  发送数据
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParamterCode.Partnername, partnername);
        using (StringWriter sw = new StringWriter())
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(PlayerMessage));
            xmlSerializer.Serialize(sw, tempMessage);
            data.Add((byte)(ParamterCode.PlayerMessage), sw.ToString());
        }
        
        ChatIF.text = "";
        //发送数据
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendMessage, data, true);
    }
    //发送群聊消息
    private void SendGroupChatMessage(string username, string message)
    {
        PlayerMessage tempMessage = new PlayerMessage()
        { Message = message, Username = username, WriteTime = System.DateTime.Now };
        //生成并记录消息
        GameObject mess = GameObject.Instantiate(SelfMessage, ContenChat);
        mess.transform.Find("Image/Name").GetComponent<Text>().text = username;
        mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message;
        mess.transform.Find("Time").GetComponent<Text>().text = tempMessage.WriteTime.ToString();
        groupChat.WriteChat(tempMessage);
        //序列化  发送数据
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParamterCode.Partnername, null);
        using (StringWriter sw = new StringWriter())
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(PlayerMessage));
            xmlSerializer.Serialize(sw, tempMessage);
            data.Add((byte)(ParamterCode.PlayerMessage), sw.ToString());
        }
        ChatIF.text = "";
        //发送数据
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendMessage, data, true);
    }
    //接收消息
    public void OnAcceptMessage(PlayerMessage message)
    {
        if (message.Partnername != null)
        {
            string tempPartnername = message.Username;
            chatRecords[tempPartnername].WriteChat(message);
            if (!chatRecords[tempPartnername].IsOpenChat())
            {
                chatRecords[tempPartnername].UnreadNumber++;
                playerDict[tempPartnername].transform.Find("UnreadMessages").gameObject.SetActive(true);
                playerDict[tempPartnername].transform.Find("UnreadMessages").GetChild(0)
                        .GetComponent<Text>().text = chatRecords[tempPartnername].UnreadNumber.ToString();
            }
            else
            {
                //生成并记录消息
                GameObject mess = GameObject.Instantiate(ChatMessage, ContenChat);
                mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
            }
        }
        else
        {
            groupChat.WriteChat(message);
            if (!isGroupChat)
            {
                groupUnreadNumber++;
                ChatBtn.transform.Find("UnreadMessages").gameObject.SetActive(true);
                ChatBtn.transform.Find("UnreadMessages").GetChild(0)
                        .GetComponent<Text>().text = groupUnreadNumber.ToString();
            }
            else
            {
                //生成并记录消息
                GameObject mess = GameObject.Instantiate(ChatMessage, ContenChat);
                mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
            }
        }
    }
    //获取其他玩家状态玩家
    public void OnStartState(List<PlayerState> playerStates)
    {
        // 启动 Coroutine，并将 playerStates 作为参数传递
        StartCoroutine(DelayedUpdatePlayerStates(playerStates));
    }
    public void OnAcceptState(string partnername, OnlineState onlineState)
    {
        if(PhotonManager.Instance.OnliState != OnlineState.Gameing) 
            playerDict[partnername].transform.GetChild(3).
                GetChild(0).GetComponent<Text>().text = SetStateName(onlineState);
    }
    private IEnumerator DelayedUpdatePlayerStates(List<PlayerState> playerStates)
    {
        // 等待一秒
        yield return new WaitForSeconds(1.0f);

        // 遍历 playerStates 并更新状态
        foreach (PlayerState tempState in playerStates)
        {
            playerDict[tempState.Username].transform.GetChild(3)
                .GetChild(0).GetComponent<Text>().text = SetStateName(tempState.State);
            Debug.Log(SetStateName(tempState.State));
        }
    }
    private string SetStateName(OnlineState onlineState)
    {
        switch (onlineState)
        {
            case OnlineState.None:
                if (PhotonManager.Instance.OnliState == OnlineState.Prepare)
                {
                    return "邀请";
                }
                else
                {
                    return "在线";
                }
            case OnlineState.Prepare:
                return "准备中";
            case OnlineState.Gameing:
                return "游戏中";

            default:
                return "";
        }
    }
    //刷新在线玩家
    public void OnRefersh(List<string> usernames)
    {
        // 收集需要移除的玩家
        List<string> toRemove = new List<string>();
        foreach (string key in playerDict.Keys)
        {
            if (!usernames.Contains(key))
            {
                toRemove.Add(key);
            }
        }
        // 移除下线玩家
        foreach (string key in toRemove)
        {
            Destroy(playerDict[key]);
            chatRecords.Remove(key);
            playerDict.Remove(key);
        }
        //生成在线玩家列表
        foreach (string name in usernames)
        {
            if (name != PhotonManager.Instance.Username)
            {
                if (!playerDict.ContainsKey(name))
                {
                    GameObject go = GameObject.Instantiate(FriendCardPrefab, ContenTra);
                    go.transform.GetChild(1).GetComponent<Text>().text = name;
                    playerDict.Add(name, go);
                    chatRecords[name] = new ChatWrite();
                    go.transform.GetComponent<Button>().onClick.AddListener(() => {
                        isGroupChat = false;
                        partnername = name;
                        ChatWrite.currentChat = chatRecords[name];
                        chatRecords[name].OpenChat();
                        chatRecords[name].UnreadNumber = 0;
                        playerDict[name].transform.Find("UnreadMessages").gameObject.SetActive(false);
                        ChatPanel.gameObject.SetActive(true);
                        ChatPartnerText.text = name;
                        foreach (Transform item in ContenChat.transform)
                        {
                            Destroy(item.gameObject);
                        }
                        foreach (PlayerMessage message in chatRecords[name].Messages)
                        {
                            if (message.Username == PhotonManager.Instance.Username)
                            {
                                GameObject mess = GameObject.Instantiate(SelfMessage, ContenChat);
                                mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                                mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                                mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
                            }
                            else if (message.Username == name)
                            {
                                GameObject mess = GameObject.Instantiate(ChatMessage, ContenChat);
                                mess.transform.Find("Image/Name").GetComponent<Text>().text = message.Username;
                                mess.transform.Find("MessageBG/Message").GetComponent<Text>().text = message.Message;
                                mess.transform.Find("Time").GetComponent<Text>().text = message.WriteTime.ToString();
                            }
                        }
                    });
                }
            }
        }
    }
}
