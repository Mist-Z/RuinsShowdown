using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutomaticDestroy : MonoBehaviour
{
    public float time = 2f;
    private void Awake()
    {
        Invoke(nameof(OnDestroys), time);
    }
    private void OnDestroys()
    {
        Destroy(gameObject);
    }
}
