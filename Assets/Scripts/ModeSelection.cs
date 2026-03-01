using CommonX;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class ModeSelection : MonoBehaviour
{
    public Animator Btnaimator;
    public Button up, down;
    public Button returnBtn, startBtn;
    public Button agreedBtn, refuseBtn, trainBtn;
    public Transform loactionGroup;
    [Header("房间位置预制体")]
    public GameObject roomLoaction;
    [Header("单挑位置预制体")]
    public GameObject one_on_one;
    [Header("玩家头像预制体")]
    public GameObject playerHead;
    [Header("邀请面板")]
    public GameObject invitePanel;
    //private List<string> roomPlayers;
    private int loactionNumber = 0;
    private string partnerName = "";
    private bool isInput = false;//防止连按
    private bool isInvite = false;
    private Image ret, start;
    private void Start()
    {
        PhotonManager.Instance.RoomPlayers = new List<string>();
        ret = returnBtn.GetComponent<Image>();
        start = startBtn.GetComponent<Image>();
        up.GetComponent<Button>().onClick.AddListener(() => {
            if (!isInput)
            {
                PhotonManager.Instance.RoomPlayers.Add(PhotonManager.Instance.Username);
                loactionNumber = 2;
                isInput = true;
                ret.raycastTarget = true;
                start.raycastTarget = true;
                Inroom();
                Invoke(nameof(CreateTow), 1.5f);
            }
        });
        down.GetComponent<Button>().onClick.AddListener(() => {
            if (!isInput)
            {
                PhotonManager.Instance.RoomPlayers.Add(PhotonManager.Instance.Username);
                loactionNumber = 5;
                isInput = true;
                ret.raycastTarget = true;
                start.raycastTarget = true;
                Inroom();
                Invoke(nameof(CreateFive), 1.5f);
            }
        });
        returnBtn.onClick.AddListener(() => {
            if (isInput)
            {
                PhotonManager.Instance.RoomPlayers.Remove(PhotonManager.Instance.Username);
                Dictionary<byte, object> data = new Dictionary<byte, object>();
                using (StringWriter sw = new StringWriter())
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
                    xmlSerializer.Serialize(sw, PhotonManager.Instance.RoomPlayers);
                    data.Add((byte)(ParamterCode.UsernameList), sw.ToString());
                }
                PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.AgreedInvite, data, true);
                Invoke(nameof(OnReturn), 0.3f);
            }
        });
        agreedBtn.onClick.AddListener(OnAgreed);

        refuseBtn.onClick.AddListener(() => {
            PhotonManager.Instance.RoomPlayers = new List<string>();
            loactionNumber = 0;
            isInvite = false;
            invitePanel.SetActive(false);
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Partnername, partnerName);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.RefuseInvite, data, true);
        });
        startBtn.onClick.AddListener(() => {
            if (PhotonManager.Instance.RoomPlayers[0] != PhotonManager.Instance.Username)
            {
                PhotonManager.Instance.ShowTip("只有房主能开始游戏", 1.5f);
            }
            else if(PhotonManager.Instance.RoomPlayers.Count < loactionNumber)
            {
                PhotonManager.Instance.ShowTip("人数不够", 1.5f);
            }
            else
            {
                Dictionary<byte,object> data = new Dictionary<byte, object>();
                PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.StartGame, data, true);
            }
        });
        trainBtn.onClick.AddListener(() => {
            PhotonManager.Instance.OnliState = OnlineState.Gameing;
            //序列化  发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.OnlineState, OnlineState.Gameing);
            data.Add((byte)ParamterCode.loactionNumber, 0);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendState, data, true);
            PhotonManager.Instance.IsOne = true;
            SceneManager.LoadScene("Setect");
        });
    }
    public void OnAcceptInvite(List<string> roomPlayers, string partnername, int loactionNumber)
    {
        if(isInvite) return;
        isInvite = true;
        PhotonManager.Instance.RoomPlayers = roomPlayers;
        this.loactionNumber = loactionNumber;
        partnerName = partnername;
        invitePanel.SetActive(true);
        invitePanel.transform.GetChild(0).GetComponent<Text>().text = 
            "好友" + partnername + "邀请你加入房间";
    }
    private void OnReturn()
    {
        PhotonManager.Instance.RoomPlayers = new List<string>();
        loactionNumber = 0;
        isInput = false;
        ret.raycastTarget = false;
        start.raycastTarget = false;
        Outroom();
        StartCoroutine(nameof(SceneLoadIn));
        foreach (Transform item in loactionGroup)
        {
            Destroy(item.gameObject);
        }
        foreach(Transform item in one_on_one.transform)
        {
            Destroy(item.gameObject);
        }
    }
    public void OnRefreshPlayers(List<string> roomPs)
    {
        PhotonManager.Instance.RoomPlayers = roomPs;
        foreach (Transform item in loactionGroup)
        {
            Destroy(item.gameObject);
        }
        foreach (Transform item in one_on_one.transform)
        {
            Destroy(item.gameObject);
        }

        Dictionary<byte, object> data = new Dictionary<byte, object>();
        using (StringWriter sw = new StringWriter())
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
            xmlSerializer.Serialize(sw, PhotonManager.Instance.RoomPlayers);
            data.Add((byte)(ParamterCode.UsernameList), sw.ToString());
        }
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.RefreshRooms, data, true);

        if (loactionNumber == 2)
        {
            Invoke(nameof(CreateTow), 0.1f);
        }
        else if (loactionNumber == 5)
        {
            Invoke(nameof(CreateFive), 0.1f);
        }
    }
    private void OnAgreed()
    {
        if (!isInput)
        {
            if(loactionNumber < PhotonManager.Instance.RoomPlayers.Count + 1)
            {
                PhotonManager.Instance.ShowTip("房间人数已满，加入失败", 1.5f);
                isInvite = false;
                invitePanel.SetActive(false);
                PhotonManager.Instance.RoomPlayers = new List<string>();
                loactionNumber = 0;
                partnerName = "";
                return;
            }
            isInput = true;
            ret.raycastTarget = true;
            start.raycastTarget = true;
            PhotonManager.Instance.RoomPlayers.Add(PhotonManager.Instance.Username);
            //序列化  发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            using (StringWriter sw = new StringWriter())
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
                xmlSerializer.Serialize(sw, PhotonManager.Instance.RoomPlayers);
                data.Add((byte)(ParamterCode.UsernameList), sw.ToString());
            }
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.AgreedInvite, data, true);
            Inroom();
            isInvite = false;
            invitePanel.SetActive(false);
        }
    }
    private void Inroom()
    {
        PhotonManager.Instance.OnliState = OnlineState.Prepare;
        //序列化  发送数据
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParamterCode.OnlineState, OnlineState.Prepare);
        data.Add((byte)ParamterCode.loactionNumber, loactionNumber);
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendState, data, true);
        Btnaimator.SetBool("isIn", false);
        StartCoroutine(nameof(SceneLoadOut));
    }
    private void Outroom()
    {
        PhotonManager.Instance.OnliState = OnlineState.None;
        //序列化  发送数据
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        data.Add((byte)ParamterCode.OnlineState, OnlineState.None);
        data.Add((byte)ParamterCode.loactionNumber, loactionNumber);
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SendState, data, true);
        Btnaimator.SetBool("isIn", true);
        StartCoroutine(nameof(SceneLoadIn));
    }
    private void CreateTow()
    {
        
        int i = 0;
        while (i < 2)
        {
            GameObject.Instantiate(roomLoaction, one_on_one.transform);
            i++;
        }
        int n = 0;
        foreach(string name in PhotonManager.Instance.RoomPlayers)
        {
            GameObject loction = one_on_one.transform.GetChild(n).gameObject;
            GameObject player = Instantiate(playerHead, loction.transform);
            player.transform.GetChild(0).GetComponent<Text>().text = name;
            n++;
        }
    }
    private void CreateFive()
    {
        int i = 0;
        while (i < 5)
        {
            GameObject.Instantiate(roomLoaction, loactionGroup);
            i++;
        }
        int n = 0;
        foreach (string name in PhotonManager.Instance.RoomPlayers)
        {
            GameObject loction = loactionGroup.GetChild(n).gameObject;
            GameObject player = Instantiate(playerHead, loction.transform);
            player.transform.GetChild(0).GetComponent<Text>().text = name;
            n++;
        }
    }
    private IEnumerator SceneLoadOut()
    {
        Color TempColor = ret.color;
        Color TempColor2 = start.color;
        Color TempColor3 = ret.transform.GetChild(0).GetComponent<Text>().color;
        TempColor.a = 0;
        TempColor2.a = 0;
        TempColor3.a = 0;
        ret.color = TempColor;
        ret.transform.GetChild(0).GetComponent<Text>().color = TempColor3;
        start.color = TempColor2;
        start.transform.GetChild(0).GetComponent<Text>().color = TempColor3;

        while (ret != null && ret.color.a < 1)
        {
            ret.color += new Color(0, 0, 0, 0.6f * Time.deltaTime);
            ret.transform.GetChild(0).GetComponent<Text>().color += new Color(0, 0, 0, 0.8f * Time.deltaTime);
            start.color += new Color(0, 0, 0, 0.6f * Time.deltaTime);
            start.transform.GetChild(0).GetComponent<Text>().color += new Color(0, 0, 0, 0.8f * Time.deltaTime);
            yield return null;//等待一帧
        }
    }
    private IEnumerator SceneLoadIn()
    {
        Color TempColor = ret.color;
        Color TempColor2 = start.color;
        Color TempColor3 = ret.transform.GetChild(0).GetComponent<Text>().color;
        TempColor.a = 0;
        TempColor2.a = 0;
        TempColor3.a = 0;
        ret.color = TempColor;
        ret.transform.GetChild(0).GetComponent<Text>().color = TempColor3;
        start.color = TempColor2;
        start.transform.GetChild(0).GetComponent<Text>().color = TempColor3;
        while (ret != null && ret.color.a > 0)
        {
            ret.color -= new Color(0, 0, 0, 0.6f * Time.deltaTime);
            ret.transform.GetChild(0).GetComponent<Text>().color -= new Color(0, 0, 0, 0.8f * Time.deltaTime);
            start.color -= new Color(0, 0, 0, 0.6f * Time.deltaTime);
            start.transform.GetChild(0).GetComponent<Text>().color -= new Color(0, 0, 0, 0.8f * Time.deltaTime);
            yield return null;//等待一帧
        }
    }
}
