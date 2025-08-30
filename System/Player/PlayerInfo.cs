using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerNums
{
    [SerializeField] string name;
    [SerializeField] int hp;
    [SerializeField] int maxMana;

    [SerializeField] int protectionValue;


    public Portrait portrait;

    public int skillIndex;
    public Sprite skillIcon;

    public string Name {  get { return name; } }
    public int HP {  get { return hp; }}
    public int MaxMana { get {  return maxMana; }}
    public int ProtectionValue { get { return protectionValue; }}
}

[CreateAssetMenu(fileName = "PlayerInfo", menuName = "Scriptable Object/PlayerInfo")]
public class PlayerInfo : ScriptableObject
{
    public PlayerNums[] playerNums;
}
