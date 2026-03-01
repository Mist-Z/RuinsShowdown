using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
using XLua;
[Hotfix]
public class DamageArea : MonoBehaviour
{
    public float damage = 15f;
    public float duartion = 1f;
    private bool isActivated = true;
    [CSharpCallLua]
    private void Start()
    {
        Invoke(nameof(DeactiveTrigger), duartion);
    }
    [CSharpCallLua]
    private void DeactiveTrigger()
    {
        isActivated = false;
    }
    [CSharpCallLua]
    private void OnTriggerEnter(Collider other)
    {
        if (isActivated)
        {
            if (other.CompareTag("Other"))
            {
                other.GetComponent<DummyPlayer>()?.TakeDamage(damage);
            }
        }
    }
}
