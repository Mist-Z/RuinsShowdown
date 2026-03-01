using CommonX;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class CharaterAnimator : MonoBehaviour
{
    private Animator animator;
    public string[] animNames;
    private bool isNormal;
    
    public bool IsNormal { get => isNormal; set => isNormal = value; }
    public GameObject[] particles;
    private bool isRun;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if(tag == "Other") return;
        isNormal = IsAnimatorState("Run");
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || 
            Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) && isRun == false)
        {
            isRun = true;
            animator.SetBool("isRun", true);
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, -1);
            PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SyncAnimator, data, true);
        }
        if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.A) &&
            !Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.D) && isRun == true)
        {
            isRun = false;
            animator.SetBool("isRun", false);
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, -2);
            PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SyncAnimator, data, true);
        }
    }
    public void AnimStart(int Number)
    {
        switch (Number)
        {
            case -1:
                if (tag == "Other")
                    animator.SetBool("isRun", true);
                break;
            case -2:
                if (tag == "Other")
                    animator.SetBool("isRun", false);
                break;
            case 0:
                SendAnima(Number);
                break;
            case 1:
                SendAnima(Number);
                break;
            case 2:
                SendAnima(Number);
                break;
            case 3:
                SendAnima(Number);
                break;
            case 4:
                animator.Play("Death");
                break;

            default:
                break;
        }
        
    }
    private void SendAnima(int Number)
    {
        if (tag == "Self")
        {
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, Number);
            PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SyncAnimator, data, true);
        }
        animator.Play(animNames[Number]);
        Instantiate(particles[Number], this.transform);
    }
    //检测动画状态是否为指定状态
    private bool IsAnimatorState(string stateName)
    {
        // 获取当前动画状态信息
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0); // 0 表示默认层
        return stateInfo.IsName(stateName);
    }
}
