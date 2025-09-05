using System.Collections.Generic;
using UnityEngine;

public abstract class W_BaseOfBase<W> : ScriptableObject where W :W_BaseData
{
    [SerializeField]public List<W> weaponList = new List<W>();
}
