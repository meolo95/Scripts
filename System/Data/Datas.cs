using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[System.Serializable]
public class CardData
{
    public Pair<int, int>[] pairs = Array.Empty<Pair<int, int>>();
}
[System.Serializable]
public class RelicData
{
    public int[] relics = Array.Empty<int>();
}
[System.Serializable]
public class ItemData
{
    public int[] items;
}
[System.Serializable]
public class EnemyData
{
    public EnemyEntry[] enemies = Array.Empty<EnemyEntry>();
}

[System.Serializable]
public class EnemyEntry
{
    public int enemyId;
    public bool isElite;
}


[System.Serializable]
public class PlayerHistoryData
{
    public List<int> ownedCardIds = new List<int>();
    public List<int> ownedRelicIds = new List<int>();
    public List<int> ownedEnemyIds = new List<int>();
}
[System.Serializable]
public class PlayerProgressData
{
    public int TutorialFloor = 0;
    public bool FirstPlay = true;
    public int UnlockLevel = 0;
}


[System.Serializable]
public class LegacyEnemyData
{
    public int[] enemies = Array.Empty<int>();
}




public static class EncryptionUtility
{
    private static readonly string encryptionKey = GenerateKey();

    private static string GenerateKey()
    {
        string[] parts = { "V1@", "mA9", "z#F4", "Xx!2" };
        int[] order = { 2, 0, 3, 1 };
        StringBuilder keyBuilder = new();

        foreach (int index in order)
            keyBuilder.Append(parts[index]);

        return keyBuilder.ToString();
    }


    public static string Encrypt(string plainText)
    {
        byte[] key = Encoding.UTF8.GetBytes(encryptionKey.PadRight(32, ' '));
        byte[] iv = new byte[16];

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    public static string Decrypt(string cipherText)
    {
        byte[] key = Encoding.UTF8.GetBytes(encryptionKey.PadRight(32, ' '));
        byte[] iv = new byte[16];
        byte[] buffer = Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

            using (MemoryStream ms = new MemoryStream(buffer))
            {
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }
    }
}