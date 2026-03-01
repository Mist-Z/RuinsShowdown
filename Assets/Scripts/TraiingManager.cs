using CommonX;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class TraiingManager : MonoBehaviour
{
    public static TraiingManager instance;
    public GameObject w_Self, a_Self, Canvas, Monster, GameOverPanel;
    public GameObject ManSkill, WoManSkill;
    public Transform newPlayerPosition;
    public Button continueBtn;
    public Text teachText;
    private bool isGameOver = false;
    public List<string> skillman;
    public List<string> skillwoman;
    public List<string> teachTexts;
    private int index = 0;
    public bool IsGameOver { get => isGameOver; set => isGameOver = value; }
    [LuaCallCSharp]
    private void Awake()
    {
        instance = this;
    }
    [LuaCallCSharp]
    private void Start()
    {
        GameObject gO;
        if (PhotonManager.Instance.IsMan)
        {
            gO = Instantiate(w_Self, newPlayerPosition);
            ManSkill.SetActive(true);
            WoManSkill.SetActive(false);
        }
        else
        {
            gO = Instantiate(a_Self, newPlayerPosition);
            ManSkill.SetActive(false);
            WoManSkill.SetActive(true);
        }
        teachText.text = teachTexts[index];
        continueBtn.onClick.AddListener(OnContinue);
        GameOverPanel.transform.GetChild(0).GetChild(1)
            .GetComponent<Button>().onClick.AddListener(() =>
            {
                PhotonManager.Instance.IsOne = false;
                PhotonManager.Instance.IsReturn = true;
                Dictionary<byte, object> data = new Dictionary<byte, object>();
                data.Add((byte)ParamterCode.OnlineState, OnlineState.None);
                data.Add((byte)ParamterCode.loactionNumber, 0);
                data.Add((byte)ParamterCode.PlayerData, isGameOver);
                PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SendState, data, true);
                PhotonManager.Instance.OnliState = OnlineState.None;
                SceneManager.LoadScene("Start");
            });
    }
    [LuaCallCSharp]
    private void Update()
    {
        if (isGameOver)
        {
            GameOverPanel.SetActive(true);
        }
    }
    [LuaCallCSharp]
    private void OnContinue()
    {
        index++;
        if (index < teachTexts.Count)
        {
            teachText.text = teachTexts[index];
        }
        else
        {
            Canvas.SetActive(false);
            Monster.SetActive(true);
        }
    }
}
