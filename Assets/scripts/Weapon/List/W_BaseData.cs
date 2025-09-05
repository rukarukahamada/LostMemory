using UnityEngine;

    /// <summary>
    /// 武器のデータの基盤
    /// </summary>
    public abstract class W_BaseData : ScriptableObject
    {
    public int ID => id;
    [SerializeField] int id;

    public string Name
    {
        get => name;
        set => name = value;
    }
    [SerializeField, Header("名前")] private new string name;
    }