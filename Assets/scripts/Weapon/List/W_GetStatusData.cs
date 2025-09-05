using UnityEngine;

public class W_GetStatusData : MonoBehaviour
{
    [SerializeField] int i;
    W_StatusDataStore data;

    private void Start()
    {
        GameObject store = GameObject.Find("KARIDAYO");
        data = store.GetComponent<W_StatusDataStore>();

        var maindata = data.FindWithID(i);
        Debug.Log(maindata.Name);
    }


}
