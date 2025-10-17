using UnityEngine;
using UnityEngine.UI;

public class WeaponLifeViewSub : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] GameObject breakCheck;


    private void Start()
    {
        breakCheck.SetActive(false);
    }
    public void WeaponLife(int view, int weaponHP,bool bre) //武器の耐久値をゲージで表す
    {
        image.fillAmount = (float)view / weaponHP;
        if (bre)
            breakCheck.SetActive(true);
        else
            breakCheck.SetActive(false);
    }
}
