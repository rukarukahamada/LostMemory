using System.Collections.Generic;
using UnityEngine;

public class HPBarManager : MonoBehaviour
{

    public static HPBarManager Instance;
    public List<EnemyHPBar> allBars = new List<EnemyHPBar>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterBar(EnemyHPBar bar)
    {
        if (!allBars.Contains(bar))
            allBars.Add(bar);
    }

    public void UnregisterBar(EnemyHPBar bar)
    {
        if (allBars.Contains(bar))
            allBars.Remove(bar);
    }

    void LateUpdate()
    {
        Dictionary<Transform, float> anchorOffset = new Dictionary<Transform, float>();



        foreach (var bar in allBars)
        {
            if (bar.anchor == null) continue;
            float offset = 0f;
            if (anchorOffset.ContainsKey(bar.anchor))
                offset = anchorOffset[bar.anchor];

            Vector3 pos = bar.anchor.position + Vector3.up * offset;
            bar.transform.position = pos;

            anchorOffset[bar.anchor] = offset - 0.2f;
        }
    }
}
