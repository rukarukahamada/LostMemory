using UnityEngine;
using static Player_SP_Manager;

public class PlayerSPdata : MonoBehaviour
{
    public float spData;

    ExampleModel model;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        model = new ExampleModel(gameObject);
    }

    private void Update()
    {
        spData = model.Num;
    }

    public void Stamina(float reduce)
    {
        model.Decrement(reduce);
    } 
}
