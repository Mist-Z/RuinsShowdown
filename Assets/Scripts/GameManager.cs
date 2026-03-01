using CommonX;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject w_Self, w_Other, a_Self, a_Other;
    public Transform newPlayerPosition;
    private GameObject victory, fail, tip;
    private Dictionary<string, GameObject> roomPlayers = new Dictionary<string, GameObject>();
    private CharaterMove charaterMove;
    private List<DummyPlayer> otherPlayerList = new List<DummyPlayer>();
    private Dictionary<string, float> playerDamages = new Dictionary<string, float>();
    private bool isGameOver = false;
    private Image Hp;
    private Text HpValues;
    private float currentHp, MaxHp;
    private string killerName = "";

    public bool IsGameOver { get => isGameOver; set => isGameOver = value; }

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        PhotonManager.Instance.IsDeath = false;
        int index = PhotonManager.Instance.RoomPlayers
            .IndexOf(PhotonManager.Instance.Username);
        GameObject gO;
        Transform HpRes;
        if (PhotonManager.Instance.IsMan)
        {
            gO = Instantiate(w_Self, newPlayerPosition.GetChild(index));
        }
        else
        {
            gO = Instantiate(a_Self, newPlayerPosition.GetChild(index));
        }
        victory = gO.transform.GetChild(3).GetChild(6).gameObject;
        fail = gO.transform.GetChild(3).GetChild(7).gameObject;
        tip = gO.transform.GetChild(3).GetChild(8).gameObject;
        charaterMove = gO.GetComponent<CharaterMove>();
        HpRes = gO.transform.GetChild(3).GetChild(3);
        gO.transform.GetChild(3).GetChild(4).GetComponent<Text>().text = PhotonManager.Instance.Username;
        Hp = HpRes.GetChild(0).GetComponent<Image>();
        HpValues = HpRes.GetChild(1).GetComponent<Text>();
        MaxHp = PhotonManager.Instance.IsMan ? 120 : 100;
        currentHp = MaxHp;
        HpValues.text = currentHp.ToString() + "/" + MaxHp.ToString();
        InvokeRepeating(nameof(DetectGameState), 2f, 0.05f);
    }
    public void GetNumber(string str)
    {
        tip.SetActive(true);
        tip.transform.GetChild(0).GetComponent<Text>().text = str;
        Invoke(nameof(SetTipFalse), 3);
    }
    private void SetTipFalse()
    {
        tip.SetActive(false);
    }
    public void GetNumber(ReturnCode returnCode)
    {
        if (returnCode == ReturnCode.Success)
        {
            victory.SetActive(true);
        }
        else
        {
            fail.SetActive(true);
        }
    }
    private void DetectGameState()
    {
        otherPlayerList = new List<DummyPlayer>(FindObjectsOfType<DummyPlayer>());
        if (!isGameOver && otherPlayerList.Count == 0 && !PhotonManager.Instance.IsDeath)
        {
            isGameOver = true;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, GameState.Victory);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.GameOver, data, true);
            Dictionary<byte, object> data2 = new Dictionary<byte, object>();
            data2.Add((byte)ParamterCode.PlayerData, 3);
            data2.Add((byte)ParamterCode.Username, PhotonManager.Instance.Username);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SetAndGetdNumber, data2, true);
        }
    }
    public void SycnNewPlayer(bool isMan, string partnername)
    {
        int index = PhotonManager.Instance.RoomPlayers
           .IndexOf(partnername);
        GameObject gO;
        if (isMan)
        {
            gO = Instantiate(w_Other, newPlayerPosition.GetChild(index));
        }
        else
        {
            gO = Instantiate(a_Other, newPlayerPosition.GetChild(index));
        }
        gO.GetComponent<DummyPlayer>().Username = partnername;
        roomPlayers.Add(partnername, gO);
    }
    public void SycnPlayerData(List<PlayerData> playerDatas)
    {
        foreach(PlayerData playerData in playerDatas)
        {
            GameObject tempPlayer;
            if(roomPlayers.TryGetValue(playerData.Username, out tempPlayer))
            {
                tempPlayer.transform.position = new Vector3()
                {
                    x = playerData.Pos.x,
                    y = playerData.Pos.y,
                    z = playerData.Pos.z
                };
                tempPlayer.transform.GetChild(0).eulerAngles = new Vector3()
                {
                    x = 0,
                    y = playerData.Rot,
                    z = 0
                };
            }
        }
    }
    public void SycnPlayerAnimator(int number, string partnourname)
    {
        CharaterAnimator tempAnima;
        GameObject tempPlayer;
        if (roomPlayers.TryGetValue(partnourname, out tempPlayer))
        {
            tempAnima = tempPlayer.transform.GetChild(0).GetComponent<CharaterAnimator>();
            if (tempAnima != null)
                tempAnima.AnimStart(number);
        }
    }
    public void SycnDamage(float damage, string partnourname)
    {
        if (!playerDamages.ContainsKey(partnourname))
        {
            playerDamages.Add(partnourname, damage);
        }
        else
        {
            float cumulativeDamage = playerDamages[partnourname] + damage;
            playerDamages[partnourname] = cumulativeDamage;
        }
        currentHp -= damage;
        if(currentHp <= 0)
        {
            currentHp = 0;
            killerName = partnourname;
            charaterMove.transform.GetChild(0).GetComponent<CharaterAnimator>().AnimStart(4);
            PhotonManager.Instance.IsDeath = true;
            isGameOver = true;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, GameState.Fail);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.GameOver, data, true);
            string str = "击杀玩家" + PhotonManager.Instance.Username + "获得2个金币";
            Dictionary<byte, object> data2 = new Dictionary<byte, object>();
            data2.Add((byte)ParamterCode.PlayerData, 2);
            data2.Add((byte)ParamterCode.Username, partnourname);
            data2.Add((byte)ParamterCode.PlayerMessage, str);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SetAndGetdNumber, data2, true);
        }
        Hp.fillAmount = currentHp / MaxHp;
        HpValues.text = currentHp.ToString() + "/" + MaxHp.ToString();
    }
    public void SycnDummy(float damage, string username)
    {
        DummyPlayer tempDummy;
        GameObject tempPlayer;
        if (roomPlayers.TryGetValue(username, out tempPlayer))
        {
            tempDummy = tempPlayer.GetComponent<DummyPlayer>();
            if (tempDummy != null)
            {
                Debug.Log("GameManager");
                tempDummy.OnSyncDummy(damage);
            }
        }
    }
    public void OnGameOver(ReturnCode returnCode)
    {
        GameObject gameOverPanel = charaterMove.transform.GetChild(3).GetChild(5).gameObject; 
        gameOverPanel.SetActive(true);
        if(returnCode == ReturnCode.Success)
        {
            gameOverPanel.transform.GetChild(1).GetComponent<Image>().sprite =
            Resources.Load<Sprite>("胜利");
        }
        else if (returnCode == ReturnCode.Fail)
        {
            gameOverPanel.transform.GetChild(1).GetComponent<Image>().sprite =
            Resources.Load<Sprite>("失败");
        }
        string damagesWrites; 
        if (killerName != "")
        {
            damagesWrites = "你被玩家" + killerName + "击杀\n";
        }
        else
        {
            damagesWrites = "恭喜你获得胜利\n";
        }
        foreach(string name in playerDamages.Keys)
        {
            damagesWrites += "玩家" + name + "共计对你造成" + playerDamages[name] + "伤害\n";
        }
        gameOverPanel.transform.GetChild(0).GetChild(1).GetComponent<Text>().text = damagesWrites;
        gameOverPanel.transform.GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
            PhotonManager.Instance.IsReturn = true;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.OnlineState, OnlineState.None);
            data.Add((byte)ParamterCode.loactionNumber, 0);
            data.Add((byte)ParamterCode.PlayerData, isGameOver);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendState, data, true);
            PhotonManager.Instance.OnliState = OnlineState.None;
            SceneManager.LoadScene("Start");
        });

    }
}
