using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponLifeView : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Image weaponImage;
    [SerializeField] GameObject breakCheck;
    [SerializeField] TextMeshProUGUI text;
    private void Start()
    {
        breakCheck.SetActive(false);
    }

    public void WeaponLife(int view, int weaponHP, Sprite wepim, bool bre) //武器の耐久値をゲージで表す
    {
        text.text = view.ToString();
        image.fillAmount = (float)view / weaponHP;
        weaponImage.sprite = wepim;
        if (bre)
            breakCheck.SetActive(true);
        else
            breakCheck.SetActive(false);
    }
}
