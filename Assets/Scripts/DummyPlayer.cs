using CommonX;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class DummyPlayer : MonoBehaviour
{
    public float maxHealth = 100;
    private float currentHealth;
    public float armor = 2;//»¤¼×
    private string username;
    private Image Hp;
    public bool isMoster = false;

    public string Username { get => username; set => username = value; }
    [LuaCallCSharp]
    private void Start()
    {
        currentHealth = maxHealth;
        Hp = transform.GetChild(1).GetChild(0).GetChild(0).GetComponent<Image>();
        transform.GetChild(1).GetChild(1).GetComponent<Text>().text = username;
    }
    [LuaCallCSharp]
    private void Update()
    {
        if(currentHealth <= 0 && !isMoster)
        {
            transform.GetChild(0).GetComponent<CharaterAnimator>().AnimStart(4);
            transform.GetChild(1).gameObject.SetActive(false);
            Destroy(this);
        }
        if(currentHealth <= 0 && isMoster)
        {
            GetComponent<MonsterAI>()?.OnDeath();
        }
    }
    [LuaCallCSharp]
    public void TakeDamage(float damage)
    {
        damage = TakingDamage(damage);
        if (!isMoster)
        {
            Dictionary<byte, object> data = new Dictionary<byte, object>();
            data.Add((byte)ParamterCode.PlayerData, damage);
            data.Add((byte)ParamterCode.Username, username);
            PhotonManager.Instance.Peer.OpCustom((byte)OperationCode.SyncDamage, data, true);
        }
        if(isMoster)
        {
            GetComponent<MonsterAI>()?.OnDamage();
        }
        Hp.fillAmount = currentHealth / maxHealth;
    }
    [LuaCallCSharp]
    private float TakingDamage(float damage)
    {
        damage = damage - armor;
        currentHealth -= damage;
        return damage;
    }
    [LuaCallCSharp]
    public void OnSyncDummy(float damage)
    {
        currentHealth -= damage;
        Hp.fillAmount = currentHealth / maxHealth;
    }
}
