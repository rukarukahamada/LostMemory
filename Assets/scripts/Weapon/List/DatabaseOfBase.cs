using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// データの一覧を保管する基盤
/// </summary>
/// <typeparam name="W">保管したいデータ</typeparam>
public abstract class DatabaseOfBase<W> : 
    ScriptableObject where W :BaseData
{
    [SerializeField]public List<W> weaponList = new List<W>();
}
