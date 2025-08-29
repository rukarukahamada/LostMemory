using System.Collections.Generic;
using NUnit.Framework;
using Unity.Multiplayer.Center.Common;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.UI;

public class FastTravelMenu : MonoBehaviour
{
    [SerializeField]
    public int ct = 0;

    [SerializeField]
    List<GameObject> choice = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ct = 0;
        Change();
    }
    public void OnUp()
    {
        ct--;
        if (ct <=-1)
        {
            ct = 0;
        }
        else
        {
            Change();
        }
    }
    public void OnDown()
    {
        ct++;
        if (ct > 1)
        {
            ct = 1;
        }
        else
        {
            Change();
        }
    }
    public void Change()
    {
        Outline outline = choice[ct].GetComponent<Outline>();
        Color transperentColor = outline.effectColor;
        transperentColor.a = 255f;
        outline.effectColor = transperentColor;
        for (int i = 0;i< choice.Count;i++)
        {
            if(ct == i)continue;
            Outline outline1 = choice[i].GetComponent<Outline>();
            Color transperentColor1 = outline1.effectColor;
            transperentColor1.a = 0f;
            outline1.effectColor = transperentColor1;
        }
    }
}
