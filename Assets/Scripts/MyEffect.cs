using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;
[Hotfix]
public class MyEffect : MonoBehaviour
{
    [SerializeField]
    private float  cd;
    private Image CD;
    private Text time;
    public GameObject skill_Indicator1;
    public CharaterMove charaterMove;
    [LuaCallCSharp]
    private void Start()
    {
        CD = transform.Find("CD").GetComponent<Image>();
        time = transform.Find("Time").GetComponent<Text>();
    }
    [LuaCallCSharp]
    public void SkillIndicator()
    {
        //if (CD.fillAmount != 0)
        //{
        //    return;
        //}
        charaterMove.IsAnimaSkill = true;
        skill_Indicator1.SetActive(true);
    }
    [LuaCallCSharp]
    public void UseSkill(Action<int> AnimoFunc, Action AnimoFunc2, int number)
    {
        //if (CD.fillAmount != 0)
        //{
        //    return;
        //}
        //charaterMove.IsAnimaSkill = false;
        //charaterMove.transform.GetChild(0).eulerAngles = new Vector3()
        //{
        //    x = 0,
        //    y = charaterMove.transform.GetChild(1).eulerAngles.y,
        //    z = 0
        //};
        //charaterMove.CurrentAngle = charaterMove.transform.GetChild(1).eulerAngles.y;
        AnimoFunc(number);
        if(AnimoFunc2 != null)
            AnimoFunc2();
        UseSkill2();
        skill_Indicator1.SetActive(false);

    }
    [LuaCallCSharp]
    private void UseSkill2()
    {
        StartCoroutine(UseSkillCor());
    }
    [LuaCallCSharp]
    private IEnumerator UseSkillCor()
    {
        float workTime = 0;
        while (true)
        { 
            workTime += Time.deltaTime;
            CD.fillAmount = Mathf.Lerp(1, 0, workTime / cd);
            time.text = (cd - workTime).ToString("f1");
            if (workTime / cd >= 1)
            {
                time.text = "";
                break;
            }
            yield return null;
        }
    }
    
}
