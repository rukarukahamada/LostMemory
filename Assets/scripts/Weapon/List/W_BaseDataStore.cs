using UnityEngine;
/// <summary>
/// データベースを外部から参照できるようにする
/// </summary>
public abstract class W_BaseDataStore<W,U> : MonoBehaviour where W : W_BaseOfBase<U> where U : W_BaseData
{
    public W DataBase => dataBase;
    [SerializeField] protected W dataBase;

    public U FindWithID(int id)
    {
        return dataBase.weaponList.Find(e => e.ID == id);
    }
}
