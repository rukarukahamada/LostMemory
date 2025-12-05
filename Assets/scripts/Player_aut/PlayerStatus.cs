using UnityEngine;
using static Player_SP_Manager;

public class PlayerStatus : MonoBehaviour
{
    private ExampleModel model;
    public float sp;
    public int damage = 60;
    public int condition = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        model = new ExampleModel(gameObject);
    }

    private void Update()
    {
        sp = model.Num;
    }

    public void Prosess(float useSP)
    {
        model.Decrement(useSP);
    }
}
