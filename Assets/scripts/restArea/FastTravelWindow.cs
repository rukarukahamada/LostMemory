using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FastTravelWindow : MonoBehaviour
{
    [SerializeField]
    public int ct = 0;

    [SerializeField]
    List<GameObject> point = new List<GameObject>();

    [SerializeField]
    public List<GameObject> warp = new List<GameObject>();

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
        if (ct > 3)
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
        Outline outline = point[ct].GetComponent<Outline>();
        Color transperentColor = outline.effectColor;
        transperentColor.a = 255f;
        outline.effectColor = transperentColor;
        for (int i = 0; i < point.Count; i++)
        {
            if (ct == i) continue;
            Outline outline1 = point[i].GetComponent<Outline>();
            Color transperentColor1 = outline1.effectColor;
            transperentColor1.a = 0f;
            outline1.effectColor = transperentColor1;
        }
    }
}

