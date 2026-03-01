using CommonX;
using ExitGames.Client.Photon;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class PhotonManager : MonoBehaviour, IPhotonPeerListener
{
    public static PhotonManager Instance;
    private PhotonPeer peer;
    private string username;
    private OnlineState onliState = OnlineState.None;
    private List<string> roomPlayers = new List<string>();
    private bool isOne = false;
    private bool isMan = true;
    private bool isDeath = false;
    private bool isReturn = false;
    public PhotonPeer Peer { get => peer; set => peer = value; }
    public string Username { get => username; set => username = value; }
    public OnlineState OnliState { get => onliState; set => onliState = value; }
    public List<string> RoomPlayers { get => roomPlayers; set => roomPlayers = value; }
    public bool IsMan { get => isMan; set => isMan = value; }
    public bool IsDeath { get => isDeath; set => isDeath = value; }
    public bool IsReturn { get => isReturn; set => isReturn = value; }
    public bool IsOne { get => isOne; set => isOne = value; }
    [LuaCallCSharp]
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
        peer = new PhotonPeer(this, ConnectionProtocol.Udp);
        //建立连接
        peer.Connect("127.0.0.1:5057", "ParkourGame1");
        //Invoke(nameof(sendTest), 1f);
    }
    [LuaCallCSharp]
    private void Update()
    {
        //和Photon服务器建立监听服务
        peer.Service();

    }
    [LuaCallCSharp] 
    private void OnDestroy()
    {
        //断开连接
        if (peer.PeerState == PeerStateValue.Connected)
            peer.Disconnect();

    }
    [LuaCallCSharp]
    public void DebugReturn(DebugLevel level, string message)
    {
        
    }
    [LuaCallCSharp]
    public void OnEvent(EventData eventData)
    {
        switch (eventData.Code)
        {
            case (byte)EventCode.AcceptMessage:
                OnAcceptMessage(eventData);
                break;
            case (byte)EventCode.Refresh:
                OnRefresh(eventData);
                break;
            case (byte)EventCode.AcceptState:
                OnAcceptState(eventData);
                break;
            case (byte)EventCode.AcceptStartList:
                OnAcceptStartList(eventData);
                break;
            case (byte)EventCode.AcceptInvite:
                OnAcceptInvite(eventData);
                break;
            case (byte)EventCode.RefreshPlayers:
                OnRefreshPlayers(eventData);
                break;
            case (byte)EventCode.RefuseInvite:
                OnRefusePlayers(eventData);
                break;
            case (byte)EventCode.StartGame:
                OnGameStart(eventData);
                break;
            case (byte)EventCode.SyncNewPlayer:
                OnSyncNewPlayer(eventData);
                break;
            case (byte)EventCode.SyncPayerData:
                OnSyncPayerData(eventData);
                break;
            case (byte)EventCode.SyncPlayerAnima:
                OnSyncAnima(eventData);
                break;
            case (byte)EventCode.SyncDamage:
                OnSyncDamage(eventData);
                break;
            case (byte)EventCode.SyncDummy:
                OnSyncDummy(eventData);
                break;
            case (byte)EventCode.GetGoldNumber:
                OnGetNumber(eventData);
                break;
                

            default:
                break;
        }
    }
    [LuaCallCSharp]
    private void OnGetNumber(EventData eventData)
    {
        object numberObj, strObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerData, out numberObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerMessage, out strObj);
        if(numberObj != null) 
            GameObject.Find("StartManager").GetComponent<StartManager>().GetNumber(int.Parse(numberObj.ToString()));
        if(strObj != null)
        {
            Debug.Log(strObj.ToString());
            GameManager.Instance.GetNumber(strObj.ToString());
        }
    }
    [LuaCallCSharp] 
    private void OnSyncDummy(EventData eventData)
    {
        object damageObj, usernameObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerData, out damageObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.Username, out usernameObj);
        GameManager.Instance.SycnDummy(float.Parse(damageObj.ToString()), usernameObj.ToString());
    }
    [LuaCallCSharp] 
    private void OnSyncDamage(EventData eventData)
    {
        object partnernameObj, damageObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerData, out damageObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.Partnername, out partnernameObj);
        GameManager.Instance.SycnDamage(float.Parse(damageObj.ToString()), partnernameObj.ToString());
    }
    [LuaCallCSharp] 
    private void OnSyncAnima(EventData eventData)
    {
        object AnimaObj, partnernameObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerData, out AnimaObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.Partnername, out partnernameObj);
        GameManager.Instance.SycnPlayerAnimator(int.Parse(AnimaObj.ToString()), partnernameObj.ToString());
    }
    [LuaCallCSharp] 
    private void OnSyncPayerData(EventData eventData)
    {
        object playerDataObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerData, out playerDataObj);
        //反序列化得到List集合数据
        using (StringReader reader = new StringReader(playerDataObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<PlayerData>));
            List<PlayerData> playerDataList = (List<PlayerData>)serializer.Deserialize(reader);
            //获取与自己同一房间内的所有玩家的游戏数据
            GameManager.Instance?.SycnPlayerData(playerDataList);
        }
    }
    [LuaCallCSharp]
    private void OnSyncNewPlayer(EventData eventData)
    {
        object isManObj, partnernameObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.IsMan, out isManObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.Partnername, out partnernameObj);
        GameManager.Instance.SycnNewPlayer((bool)isManObj, partnernameObj.ToString());
    }
    [LuaCallCSharp]
    private void OnGameStart(EventData eventData)
    {
        onliState = OnlineState.Gameing;

        //序列化  发送数据
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParamterCode.OnlineState, OnlineState.Gameing);
        data.Add((byte)ParamterCode.loactionNumber, 0);
        Peer.OpCustom((byte)OperationCode.SendState, data, true);
        SceneManager.LoadScene("Setect");
    }
    [LuaCallCSharp] 
    private void OnRefusePlayers(EventData eventData)
    {
        ShowTip("该玩家拒绝进入房间", 1.5f);
    }
    [LuaCallCSharp]
    private void OnRefreshPlayers(EventData eventData)
    {
        object roomPlayersObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.UsernameList, out roomPlayersObj);
        //反序列化
        using (StringReader reader = new StringReader(roomPlayersObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<string>));
            List<string> roomPlayers = (List<string>)serializer.Deserialize(reader);
            //foreach (string roomPlayer in roomPlayers)
            //{
            //    Debug.Log(roomPlayer);
            //}
            GameObject.Find("ModeSelection").GetComponent<ModeSelection>().OnRefreshPlayers(roomPlayers);
        }
    }
    [LuaCallCSharp]
    private void OnAcceptInvite(EventData eventData)
    {
        object roomPlayersObj, partnernameObj, loactionNumObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.UsernameList, out roomPlayersObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.Partnername, out partnernameObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.loactionNumber, out loactionNumObj);
        //反序列化得到List集合数据
        using (StringReader reader = new StringReader(roomPlayersObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<string>));
            List<string> roomPlayers = (List<string>)serializer.Deserialize(reader);
            GameObject.Find("ModeSelection").GetComponent<ModeSelection>().
                OnAcceptInvite(roomPlayers, partnernameObj.ToString(), int.Parse(loactionNumObj.ToString()));
        }
    }
    [LuaCallCSharp]
    private void OnAcceptMessage(EventData eventData)
    {
        object messageObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerMessage, out messageObj);
        //反序列化
        using (StringReader reader = new StringReader(messageObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(PlayerMessage));
            PlayerMessage tempMessage = (PlayerMessage)serializer.Deserialize(reader);
            if(onliState != OnlineState.Gameing)
                ChatManager.Instance?.OnAcceptMessage(tempMessage);
        }
    }
    [LuaCallCSharp]
    private void OnAcceptStartList(EventData eventData)
    {
        object startListObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.StartList, out startListObj);
        //反序列化得到List集合数据
        using (StringReader reader = new StringReader(startListObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<PlayerState>));
            List<PlayerState> startStates = (List<PlayerState>)serializer.Deserialize(reader);
            ChatManager.Instance.OnStartState(startStates);
        }
    }
    [LuaCallCSharp]
    private void OnRefresh(EventData eventData)
    {
        object playerDataObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.PlayerOnlineList, out playerDataObj);
        //反序列化得到List集合数据
        using (StringReader reader = new StringReader(playerDataObj.ToString()))
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<string>));
            List<string> playerOnlineList = (List<string>)serializer.Deserialize(reader);
            ChatManager.Instance?.OnRefersh(playerOnlineList);
        }
    }
    [LuaCallCSharp]
    private void OnAcceptState(EventData eventData) 
    {
        object playerNameObj, onlineSateObj;
        eventData.Parameters.TryGetValue((byte)ParamterCode.Username, out playerNameObj);
        eventData.Parameters.TryGetValue((byte)ParamterCode.OnlineState, out onlineSateObj);
        ChatManager.Instance?.OnAcceptState(playerNameObj.ToString(), (OnlineState)onlineSateObj);
    }
    //当客户端主动向服务器发送，处理请求的响应
    //比如：登录注册
    public void OnOperationResponse(OperationResponse operationResponse)
    {
        switch (operationResponse.OperationCode)
        {
            case (byte)OperationCode.Login:
                Onlogin(operationResponse);
                break;
            case (byte)OperationCode.Register:
                OnRegister(operationResponse);
                break;
            case (byte)OperationCode.Logout:
                OnLogout(operationResponse);
                break;
            case (byte)OperationCode.Change:
                OnChange(operationResponse);
                break;
            case (byte)OperationCode.GameOver:
                OnGameOver(operationResponse);
                break;
            case (byte)OperationCode.SetAndGetdNumber:
                OnSetAndGetdNumber(operationResponse);
                break;

            default: 
                break;
        }
    }
    [LuaCallCSharp]
    private void OnSetAndGetdNumber(OperationResponse operationResponse)
    {
        GameManager.Instance.GetNumber((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    private void Onlogin(OperationResponse operationResponse)
    {
        StartManager startManager = GameObject.Find("StartManager").GetComponent<StartManager>();
        startManager.HandleLogin((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    private void OnRegister(OperationResponse operationResponse)
    {
        StartManager startManager = GameObject.Find("StartManager").GetComponent<StartManager>();
        startManager.HandleRegister((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    private void OnChange(OperationResponse operationResponse)
    {
        StartManager startManager = GameObject.Find("StartManager").GetComponent<StartManager>();
        startManager.HandleChange((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    private void OnLogout(OperationResponse operationResponse)
    {
        StartManager startManager = GameObject.Find("StartManager").GetComponent<StartManager>();
        startManager.HandleLogout((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    private void OnGameOver(OperationResponse operationResponse)
    {
        GameManager.Instance.OnGameOver((ReturnCode)operationResponse.ReturnCode);
    }
    [LuaCallCSharp]
    public void OnStatusChanged(StatusCode statusCode)
    {
        Debug.Log(statusCode);
    }
    [LuaCallCSharp]
    public void ShowTip(string message, float time)
    {
        GameObject.Find("TipText").GetComponent<Text>().text = message;
        Invoke(nameof(ResetText), time);
    }
    [LuaCallCSharp]
    private void ResetText()
    {
        Text tip;
        tip = GameObject.Find("TipText").GetComponent<Text>();
            tip.text = "";
    }
}
