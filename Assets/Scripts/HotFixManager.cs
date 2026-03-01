using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using XLua;

public class HotFixManager : MonoBehaviour
{
    LuaEnv luaEnv;//lua虚拟机
    private void Awake()
    {
        StartCoroutine(nameof(LoadFromWeb));
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        luaEnv = new LuaEnv();
        luaEnv.AddLoader((ref string filePath) =>
        {
            string path = @"D:\DragonHotFix\" + filePath + ".lua.txt";
            return System.Text.Encoding.UTF8.GetBytes(File.ReadAllText(path));
        });
        luaEnv.DoString("require'Relic'");
    }
    /// <summary>
    /// 从热更新服务器中获取lua脚本资源
    /// </summary>
    /// <returns></returns>
    private void OnDisable()
    {
       luaEnv.DoString("require'RelicDispose'");
    }
    private void OnDestroy()
    {
        luaEnv.Dispose();
    }
    private IEnumerator LoadFromWeb()
    {
        string url = @"http://localhost/AssetBundles/relic.lua.txt";
        UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();
        //获取文本字符串
        string str = request.downloadHandler.text;
        Debug.Log(str);
        //将获取到得的字符串内容复制到本地
        File.WriteAllText(@"D:\DragonHotFix\Relic.lua.txt", str);

        //获取fruitsDispose文件
        string ur2 = @"http://localhost/AssetBundles/relicDispose.lua.txt";
        UnityWebRequest request2 = UnityWebRequest.Get(ur2);
        yield return request2.SendWebRequest();
        //获取文本字符串
        string str2 = request2.downloadHandler.text;
        //将获取到得的字符串内容复制到本地
        File.WriteAllText(@"D:\DragonHotFix\RelicDispose.lua.txt", str2);
    }
}
