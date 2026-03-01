using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FiveShots : MonoBehaviour
{
    public float time = 0.2f;
    private void Awake()
    {
        StartCoroutine(nameof(ActivateObj));
    }
    private IEnumerator ActivateObj()
    {
        // 缓存所有子物体的引用
        List<Transform> children = new List<Transform>();
        foreach (Transform child in transform)
        {
            children.Add(child);
        }

        // 遍历缓存的子物体列表
        foreach (Transform child in children)
        {
            if (child.gameObject != null)
            {
                child.gameObject.SetActive(true);
            }
            yield return new WaitForSeconds(time); 
        }
    }

}
