using UnityEngine;
/// <summary>
/// データベースを外部から参照できるようにする
/// </summary>
public abstract class BaseDataStore<W,U> : 
    MonoBehaviour where W : DatabaseOfBase<U> where U : BaseData
{
    [SerializeField] protected W dataBase;
    public W DataBase => dataBase;

    /// <summary>
    /// 取得したいデータをIDを利用して受け取る
    /// </summary>
    /// <param name="id">取得したいデータのID</param>
    /// <returns>取得したデータ</returns>
    public U FindWithID(int id)
    {
        return dataBase.weaponList.Find(e => e.ID == id);
    }
}
