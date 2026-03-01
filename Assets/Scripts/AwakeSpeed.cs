using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AwakeSpeed : MonoBehaviour
{
    public float speed = 2f;
    public float time = 1f;
    public float waitTime = 0;
    private Rigidbody rb;
    private void Awake()
    {
        Vector3 vector3 = transform.position;
        rb = GetComponent<Rigidbody>();
        transform.SetParent(null);

        Invoke(nameof(OnSpeed), waitTime);
        Invoke(nameof(OnDestroys), time);

    }
    private void OnSpeed()
    {
        rb.velocity = transform.forward * speed;
    }
    private void OnDestroys()
    {
        Destroy(gameObject);
    }
}
