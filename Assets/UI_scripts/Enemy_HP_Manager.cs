using UnityEngine;
using System.Collections;
public class Enemy_HP_Manager : MonoBehaviour
{
    public int MAXHP = 500;
    private float MAXHPchange;//最大HPが変更されたかの確認用
    public float HPspeed = 0.05f;//HPの減少スピード
    public float HP;
    public Main_Enemy_HP Main_Enemy_HP;
    public Enemy_HP enemy_HP;
    [SerializeField] GameObject Enemy;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        HP = MAXHP;
        MAXHPchange = MAXHP;
    }
    void Start()
    {
        Main_Enemy_HP.main_Enemy_HP_Slider.value = MAXHP;
        enemy_HP.enemy_HP_slider.value = MAXHP;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
