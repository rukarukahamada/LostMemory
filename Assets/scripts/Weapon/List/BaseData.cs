using UnityEngine;

/// <summary>
/// データの基盤
/// </summary>
public abstract class BaseData : ScriptableObject
{
    [SerializeField] int id;
    public int ID => id;

    [SerializeField, Header("名前")] private new string name;
    public string Name { get => name; }
}