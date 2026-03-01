using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CommonX;
using XLua;
[Hotfix]
public class StartManager : MonoBehaviour
{
    public InputField usernameIF, passwordIF;
    public InputField usernameIF2, passwordIF2, passwordIF3;
    public Button LoginBtn, RegisterBtn, ReturnBtn, EnterBtn, ExitBtn, LogoutBtn, RegisterBtn2, OutBtn, ChangeBtn;
    public GameObject RegisterPanel, GamePanel, ChangePanel;
    public Text username, goldNumber;
    [CSharpCallLua]
    private void Start()
    {
        if(PhotonManager.Instance.IsReturn)
        {
            PhotonManager.Instance.IsReturn = false;
            GamePanel.SetActive(true);
            SendGetGoldNumber();
            username.text = PhotonManager.Instance.Username;
        }
        
        LoginBtn.onClick.AddListener(() => {
            //先对账号密码校验
            if (string.IsNullOrEmpty(usernameIF.text) ||
            string.IsNullOrEmpty(passwordIF.text))
            {
                PhotonManager.Instance.ShowTip("输入的账号或密码不能为空", 1.5f);
                return;
            }
            //发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Username, usernameIF.text);
            data.Add((byte)ParamterCode.Password, passwordIF.text);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.Login, data, true);
        });
        RegisterBtn.onClick.AddListener(() => {
            RegisterPanel.SetActive(true);
        });
        ReturnBtn.onClick.AddListener(() => {

            RegisterPanel.SetActive(false);
        });
        OutBtn.onClick.AddListener(() => {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
        ExitBtn.onClick.AddListener(() => {
            //发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Username, PhotonManager.Instance.Username);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.OutLogin, data, true);
            PhotonManager.Instance.ShowTip("退出成功", 1.5f);
            GamePanel.SetActive(false);
            PhotonManager.Instance.Username = "";
            username.text = PhotonManager.Instance.Username;
        });
        RegisterBtn2.onClick.AddListener(() => {
            //先对账号密码校验
            if (string.IsNullOrEmpty(usernameIF2.text) ||
            string.IsNullOrEmpty(passwordIF2.text))
            {
                PhotonManager.Instance.ShowTip("输入的账号或密码不能为空", 2f);
                return;
            }
            //发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Username, usernameIF2.text);
            data.Add((byte)ParamterCode.Password, passwordIF2.text);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.Register, data, true);
        });
        LogoutBtn.onClick.AddListener(() => {
            //发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Username, PhotonManager.Instance.Username);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.Logout, data, true);
        });
        ChangeBtn.onClick.AddListener(() => {
            if(string.IsNullOrEmpty(passwordIF3.text))
            {
                PhotonManager.Instance.ShowTip("输入的密码不能为空", 2f);
                return;
            }
            //发送数据
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.Password, passwordIF3.text);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.Change, data, true);
        });
    }
    [CSharpCallLua]
    public void GetNumber(int number)
    {
        goldNumber.text = number.ToString();
    }
    [CSharpCallLua]
    public void HandleLogin(ReturnCode returnCode)
    {
        if (returnCode == ReturnCode.Success)
        {
            PhotonManager.Instance.ShowTip("登录成功", 1.5f);
            PhotonManager.Instance.Username = usernameIF.text;
            InitContent();
            GamePanel.SetActive(true);
            SendGetGoldNumber();
            username.text = PhotonManager.Instance.Username;
        }
        else
        {
            PhotonManager.Instance.ShowTip("登录失败", 1.5f);
        }
    }
    [CSharpCallLua]
    public void HandleRegister(ReturnCode returnCode)
    {
        if (returnCode == ReturnCode.Success)
        {
            PhotonManager.Instance.ShowTip("注册成功", 1.5f);
            InitContent();
            RegisterPanel.SetActive(false);
        }
        else
        {
            PhotonManager.Instance.ShowTip("注册失败", 1.5f);
        }
    }
    [CSharpCallLua]
    public void HandleChange(ReturnCode returnCode)
    {
        if (returnCode == ReturnCode.Success)
        {
            PhotonManager.Instance.ShowTip("修改成功", 1.5f);
            ChangePanel.SetActive(false);
            passwordIF3.text = "";
        }
        else
        {
            PhotonManager.Instance.ShowTip("修改失败", 1.5f);
        }
    }
    [CSharpCallLua]
    public void HandleLogout(ReturnCode returnCode)
    {
        PhotonManager.Instance.ShowTip("注销成功", 1.5f);
        PhotonManager.Instance.Username = "";
        GamePanel.SetActive(false);
    }
    [CSharpCallLua]
    private void SendGetGoldNumber()
    {
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SetAndGetdNumber, data, true);
    }
    //重置输入框
    [CSharpCallLua]
    private void InitContent()
    {
        usernameIF.text = "";
        passwordIF.text = "";
        usernameIF2.text = "";
        passwordIF2.text = "";
    }
}
