using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetail : MonoBehaviour
{
    [SerializeField] uint id;
    public int Id =>(int) id;

    private void Start()
    {
        Text nameText = transform.GetChild(0).GetComponent<Text>();
        Debug.Log(nameText);
        W_StatusDataStore store = GameObject.Find("player ex").GetComponent<W_StatusDataStore>();
        W_StatusData data = store.FindWithID(Id);
        nameText.text = data.Name;
    }
}
