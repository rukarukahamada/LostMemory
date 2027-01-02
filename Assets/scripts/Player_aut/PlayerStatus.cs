using UnityEngine;
using static Player_SP_Manager;

/// <summary>
/// Playerの状態を管理するクラス
/// </summary>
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

    /// <summary>
    /// スタミナを消費する
    /// </summary>
    /// <param name="useSP">消費するスタミナ数</param>
    public void Process(float useSP)
    {
        model.Decrement(useSP);
    }
}
