using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponLifeView : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TextMeshProUGUI text;

    public void WeaponLife(int view,int weaponHP)
    {
        text.text = view.ToString();
        float gauge = (float)view / weaponHP;
        image.fillAmount = gauge;
    }
}
