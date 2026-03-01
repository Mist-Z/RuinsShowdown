using CommonX;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UIElements;
public class CharaterMove : MonoBehaviour
{
    [SerializeField]
    private bool isMan = true;
    private bool isAttack = false;
    //当前旋转角度
    private float currentAngle = 0;
    //左右旋转速度
    private float rotationSpeed = 180f;
    [SerializeField]
    private float moveSpeed = 6;
    private CharaterAnimator animator;
    public MyEffect[] effects;
    public GameObject[] skill_Indicator1s;
    private Vector3 targetDirection; // 目标方向
    private Vector3 lastPosition;
    private float lastRotion;
    private bool isAnimaSkill = false;
    private List<DummyPlayer> dummyPlayers;
    public bool IsAnimaSkill { get => isAnimaSkill; set => isAnimaSkill = value; }
    public float CurrentAngle { get => currentAngle; set => currentAngle = value; }
    private void Start()
    {
        //lastPosition = transform.position;
        animator = transform.GetChild(0).GetComponent<CharaterAnimator>();
        lastRotion = transform.GetChild(0).eulerAngles.y;
        Vector3Data positionData = new Vector3Data();
        positionData.x = transform.position.x;
        positionData.y = transform.position.y;
        positionData.z = transform.position.z;
        Dictionary<byte, object> data = new Dictionary<byte, object>();
        //序列化  发送数据
        using (StringWriter sw = new StringWriter())
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(Vector3Data));
            xmlSerializer.Serialize(sw, positionData);
            data.Add((byte)(ParamterCode.PlayerData), sw.ToString());
        }
        PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SyncPosition, data, true);
        Dictionary<byte, object> data1 = new Dictionary<byte, object>();
        data1.Add((byte)ParamterCode.PlayerData, lastRotion);
        PhotonManager.Instance?.Peer.OpCustom((byte)OperationCode.SyncRotate, data1, true);
        InvokeRepeating(nameof(SyncPosition), 2, 0.04f);//一秒25次
    }
    private void Update()
    {
        //if(PhotonManager.Instance.IsDeath) return;
        if(PhotonManager.Instance.IsDeath || GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        dummyPlayers = new List<DummyPlayer>(FindObjectsOfType<DummyPlayer>());
        UserSkill();
        PlayerRotate();
    }
    private void SyncPosition()
    {
        //同步位置前，判断有没有移动
        if (Vector3.Distance(lastPosition, transform.position) > 0.1f)
        {
            lastPosition = transform.position;
            //进行同步个给服务器
            Vector3Data positionData = new Vector3Data();
            positionData.x = transform.position.x;
            positionData.y = transform.position.y;
            positionData.z = transform.position.z;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            //序列化  发送数据
            using (StringWriter sw = new StringWriter())
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(Vector3Data));
                xmlSerializer.Serialize(sw, positionData);
                data.Add((byte)(ParamterCode.PlayerData), sw.ToString());
            }
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SyncPosition, data, true);
        }
        //同步旋转数据给服务器
        if (Mathf.Abs(lastRotion - transform.GetChild(0).eulerAngles.y) > 0.1f)
        {
            lastRotion = transform.GetChild(0).eulerAngles.y;
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, lastRotion);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SyncRotate, data, true);
        }
    }
    private void PlayerRotate()
    {
        float deltaTime = Time.deltaTime; // 获取时间间隔
        // 根据按键输入设置目标角度
        float targetAngle = currentAngle;
        if (Input.GetKey(KeyCode.W))
        {
            targetAngle = 0; // 旋转到 0 度
        }
        else if (Input.GetKey(KeyCode.S))
        {
            targetAngle = currentAngle > 0 ? 180 : -180; // 旋转到 180 或 -180 度
        }
        else if (Input.GetKey(KeyCode.A))
        {
            targetAngle = -90; // 旋转到 -90 度
        }
        else if (Input.GetKey(KeyCode.D))
        {
            targetAngle = 90; // 旋转到 90 度
        }
        // 使用 Mathf.DeltaAngle 计算最短角度差
        float angleDelta = Mathf.DeltaAngle(currentAngle, targetAngle);
        // 根据角度差调整旋转方向
        if (Mathf.Abs(angleDelta) > rotationSpeed * deltaTime)
        {
            // 如果角度差大于每帧可以旋转的最大角度，则按最大速度旋转
            currentAngle += Mathf.Sign(angleDelta) * rotationSpeed * deltaTime;
        }
        else
        {
            // 如果角度差小于每帧可以旋转的最大角度，则直接设置为目标角度
            currentAngle = targetAngle;
        }

        // 应用旋转
        animator.transform.rotation = Quaternion.Euler(0, currentAngle, 0);
        if (animator.IsNormal)
        {
            transform.Translate(transform.GetChild(0).forward * moveSpeed * deltaTime);
        }
    }
    private void UserSkill()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            effects[0].SkillIndicator();
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                effects[0].UseSkill(animator.AnimStart,null, 0);
            }
        }
        else if (Input.GetKey(KeyCode.E))
        {
            effects[1].SkillIndicator();
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                effects[1].UseSkill(animator.AnimStart, null, 1);
            }
        }
        else if (Input.GetKey(KeyCode.R))
        {
            effects[2].SkillIndicator();
            if (Input.GetKeyDown(KeyCode.Mouse1))
            {
                effects[2].UseSkill(animator.AnimStart, UltimateSkill, 2);
            }
        }
        if (Input.GetKeyUp(KeyCode.Q) || Input.GetKeyUp(KeyCode.E) || Input.GetKeyUp(KeyCode.R))
        {
            foreach(GameObject indicator1s in skill_Indicator1s)
            {
                isAnimaSkill = false;
                indicator1s.gameObject.SetActive(false);
            }
        }
        if (Input.GetKeyDown(KeyCode.Mouse0) && !isAttack)
        {
            isAttack = true;
            float attRange = isMan ? 3f : 7.5f;
            Transform dummyPlayer = null;
            foreach(DummyPlayer player in dummyPlayers)
            {
                if (attRange > Vector3.Distance(player.transform.position, transform.position))
                {
                    attRange = Vector3.Distance(player.transform.position, transform.position);
                    dummyPlayer = player.transform;
                }
            }
            if(dummyPlayer)
            {
                Debug.Log(0);
                transform.GetChild(0).forward = dummyPlayer.position - transform.position;
                transform.GetChild(0).eulerAngles = new Vector3 (0, transform.GetChild(0).eulerAngles.y, 0);
                currentAngle = transform.GetChild(0).eulerAngles.y;
            }
            animator.AnimStart(3);
            skill_Indicator1s[3].SetActive(true);
            Invoke(nameof(DisableObject), 1f);
        }
        if(isAnimaSkill)
        {
            // 获取鼠标在屏幕上的位置
            Vector3 mousePosition = Input.mousePosition;

            // 获取屏幕中心的位置
            Vector3 screenCenter = new Vector3(Screen.width / 2, Screen.height / 2, 0);

            // 计算鼠标位置与屏幕中心的差值
            Vector3 direction = mousePosition - screenCenter;

            // 计算目标角度（绕Y轴）
            float targetAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;

            // 平滑旋转到目标角度
            Quaternion targetRotation = Quaternion.Euler(0, targetAngle, 0);
            transform.GetChild(1).rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        
    }
    private void DisableObject()
    {
        skill_Indicator1s[3].SetActive(false);
        if(isAttack)
            isAttack = false;
    }
    private void UltimateSkill()
    {
        if (isMan)
        {
            // 获取角色的前方方向
            Vector3 forwardDirection = transform.GetChild(0).forward;
            // 计算瞬移后的位置
            Vector3 newPosition = transform.position + forwardDirection * 7.5f;
            // 将角色瞬移到新位置
            transform.position = newPosition;
        }
    }
}
