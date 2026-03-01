using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Security.Cryptography;
public class Verfication : MonoBehaviour
{
    //计算文件的Md5哈希值
    public static string CalculatMD5(string filePath)
    {
        //创建MD5的一个实例
        MD5 md5 = MD5.Create();
        FileStream stream = File.OpenRead(filePath);
        //计算哈希值
        byte[] hashByte = md5.ComputeHash(stream);
        //将字节数组转换成十六进制字符串，去掉-，转换成小写字母
        return System.BitConverter.ToString(hashByte).Replace("-", "").ToLowerInvariant();

    }
    //验证文库的MD5哈希值是否与给定的一致 】
    public static bool VerifyMd5(string filePath, string expectedMD5)
    {
        //计算下载文件的哈希值  正确的哈希值
        string actualMD5 = CalculatMD5(filePath);
        //将给定的哈希值与实际计算的哈希值进行比较，忽略大小写
        return string.Equals(expectedMD5, actualMD5, System.StringComparison.OrdinalIgnoreCase);
    }
}