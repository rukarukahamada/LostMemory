using System.Collections.Generic;
using NUnit.Framework;
using Unity.Multiplayer.Center.Common;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;


#if UNITY_EDITOR
using UnityEditor.ShaderKeywordFilter;
#endif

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
        if (ct <= -1)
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
        Color transparentColor = outline.effectColor;
        transparentColor.a = 255f;
        outline.effectColor = transparentColor;

        for (int i = 0; i < choice.Count; i++)
        {
            if (ct == i) continue;
            Outline outline1 = choice[i].GetComponent<Outline>();
            Color transparentColor1 = outline1.effectColor;
            transparentColor1.a = 0f;
            outline1.effectColor = transparentColor1;
        }
    }
}
