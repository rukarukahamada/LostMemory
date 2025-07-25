using UnityEngine;

public class WeaponLife : MonoBehaviour
{
    [SerializeField] PlayerControler pc;
    [SerializeField] PlayerAttack pa;
    [SerializeField] WeaponLifeView wlv;
    [SerializeField, Header("•Ší‚ÌÅ‘å‘Ï‹v’l")] int weaponLife = 10;
    [SerializeField, Header("•Ší‚ÌŒ»Ý‘Ï‹v’l")] public int nowLife;
    [SerializeField, Header("‰ñ•œŠJŽn‚Ü‚Å‚ÌŽžŠÔ")] float timer;
    [SerializeField, Header("‰ñ•œ‚·‚é”’l")] int heal;
    [SerializeField, Header("”j‘¹‚©‚ç‚Ì‰ñ•œ")] int raise;
    float nowTime = 0;

    private void Start()
    {
        nowLife = weaponLife;
        wlv.WeaponLife(nowLife, weaponLife);
    }

    private void Update()
    {
        if (weaponLife != nowLife) 
        {
            nowTime += Time.deltaTime;
            if(nowTime > timer)
            {
                nowLife += heal;
                nowTime = 0;
                wlv.WeaponLife(nowLife,weaponLife);
            }
        }
        if (nowLife <= 0 && pa.enabled) 
        {
            nowLife = 0;
            pa.enabled = false;
            pc.enabled = true;
        }
        if (!pa.enabled && nowLife >= raise) 
        {
            pa.enabled = true;
        }
    }

    public void UseWeapon(int damage)
    {
        nowLife -= damage;
        nowTime = 0;
        wlv.WeaponLife(nowLife, weaponLife);
    }
}
