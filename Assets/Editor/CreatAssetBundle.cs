using UnityEditor;
using System.IO;
using System.Text;
using UnityEngine.Networking;

public class CreateAssetBundle
{
    [MenuItem("Assets/BuildBundleAssets")]
    static void CreatAssetBundles()
    {
        // 设置上传路径
        string path = "AssetBundles";
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        // 打包上传
        BuildPipeline.BuildAssetBundles(path, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);

        // 修正文件名拼写错误，并将所有MD5值写入同一个文件
        StringBuilder md5Content = new StringBuilder();

        // 添加每个AssetBundle的MD5值（格式：文件名|MD5值）
        md5Content.AppendLine($"enemy.obj|{Verfication.CalculatMD5(Path.Combine(path, "cube.a"))}");
        md5Content.AppendLine($"canvas.ui|{Verfication.CalculatMD5(Path.Combine(path, "box.box"))}");
        md5Content.AppendLine($"picture.img|{Verfication.CalculatMD5(Path.Combine(path, "picture.img"))}");
        md5Content.AppendLine($"returnimg.img|{Verfication.CalculatMD5(Path.Combine(path, "canvas.ui"))}");
        //md5Content.AppendLine($"returnimg.img|{Verfication.CalculatMD5(Path.Combine(path, "returnimg.img"))}");



        // 写入合并后的MD5文件
        File.WriteAllText(Path.Combine(path, "MD5.txt"), md5Content.ToString());

        //Debdeug.Log("AssetBundles构建完成，MD5文件已生成");
    }
}