using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Gear : MonoBehaviour
{
    PlayerInput input;
    InputActionMap UIMap;
    InputAction up;
    InputAction dw;
    InputAction ri;
    InputAction lf;
    InputAction ok;
     GameObject[,] weaponList;
    int[] weaponListNo = new int[2];
    int lr; //左右

    int useL, useR; //装備

    [SerializeField] GameObject[] content;
    int count;

    [SerializeField] ScrollRect[] scrollRect;
    [SerializeField] VerticalLayoutGroup[] verticalLayoutGroup;
    [SerializeField] RectTransform[] viewRect;
    [SerializeField] RectTransform[] nodeRect;
    float scroll;
    [SerializeField] int mieteru = 13;

    W_GetStatusData statusData;

    Image[] useImage = new Image[2];

    bool stop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GameObject.Find("player ex").GetComponent<PlayerInput>();
        UIMap = input.actions.FindActionMap("UI");
        if (input == null)
            Debug.Log("Playerの名前が変更されています、用修正");

        up = UIMap.FindAction("Up");
        dw = UIMap.FindAction("Down");
        ri = UIMap.FindAction("R2");
        lf = UIMap.FindAction("L2");
        ok = UIMap.FindAction("Decision");
        useL = 0;
        useR = 1;

        statusData = input.GetComponent<W_GetStatusData>();

    }

    private void OnEnable()
    {
        stop = true;
        count = content[0].transform.childCount;
        if(count > 0)
        {
            weaponList = new GameObject[2, count];
            for (int two = 0; two < 2; two++)
                for (int i = 0; i < count; i++)
                    weaponList[two, i] = content[two].transform.GetChild(i).gameObject;

            lr = 0;
            weaponListNo[0] = 0;
            weaponListNo[1] = 0;

            Debug.Log(weaponList[lr, weaponListNo[0]].name);

            Image image = weaponList[0,weaponListNo[lr]].GetComponent<Image>();
            image.color = new Color(0.4f, 0.4f, 0.4f, 0.78f);

            scrollRect[0].verticalNormalizedPosition = 1f;
            scrollRect[1].verticalNormalizedPosition = 1f;

            useImage[0] = weaponList[0,useL].GetComponent<Image>();
            useImage[0].color = new Color(0.8f, 0.8f, 0.8f, 0.78f);

            useImage[1] = weaponList[1,useR].GetComponent<Image>();
            useImage[1].color = new Color(0.8f, 0.8f, 0.8f, 0.78f);
        }
        stop = false;
    }

    private void OnDisable()
    {
        Image image = weaponList[1, weaponListNo[lr]].GetComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.78f);
        weaponList = null;
    }

    // Update is called once per frame
    void Update()
    {
        if(ri.WasPressedThisFrame())
        {
            Image image = weaponList[lr, weaponListNo[lr]].GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.78f);
            lr++;
            if (lr > 1)
                lr = 0;
            Detail();
            Scroll();
        }
        if(lf.WasPressedThisFrame())
        {
            Image image = weaponList[lr, weaponListNo[lr]].GetComponent<Image>();
            lr--;
            if (lr < 0)
                lr = 1;
            Detail();
            Scroll();
        }
        if (count >= 2) 
        {
            if (up.WasPressedThisFrame())
            {
                Image image = weaponList[lr, weaponListNo[lr]].GetComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0.78f);
                weaponListNo[lr]--;
                if (weaponListNo[lr] < 0) 
                {
                    weaponListNo[lr] = count - 1;
                    scrollRect[lr].verticalNormalizedPosition = 0f;
                }
                Detail();
                if (weaponListNo[lr] != count - 1) 
                    Scroll();
            }
            if (dw.WasPressedThisFrame())
            {
                Image image = weaponList[lr, weaponListNo[lr]].GetComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0.78f);
                weaponListNo[lr]++;
                if (weaponListNo[lr] >= count) 
                {
                    weaponListNo[lr] = 0;
                    scrollRect[lr].verticalNormalizedPosition = 1.0f;
                }
                Detail();
                if (weaponListNo[lr] != 0)
                    Scroll();
            }
        }
        if (!stop && ok.WasCompletedThisFrame()) 
        {
            if(lr== 0)
            {
                if (weaponListNo[0] == useR)
                    Chang();
                else
                    useL = weaponListNo[0];
            }
            if (lr == 1)
            {
                if (weaponListNo[1] == useL)
                    Chang();
                else
                    useR = weaponListNo[1];
            }
            var mainID = weaponList[0, useL].GetComponent<WeapoData>().ID;
            var subID = weaponList[0, useR].GetComponent<WeapoData>().ID;
            statusData.main = mainID;
            statusData.sub = subID;
            statusData.SetData(0);
            statusData.SetData(1);

            Image owari = useImage[0];
            useImage[0] = weaponList[0, useL].GetComponent<Image>();
            owari.color = new Color(0, 0, 0, 0.78f);

            owari = useImage[1];
            useImage[1] = weaponList[1, useR].GetComponent<Image>();
            owari.color = new Color(0, 0, 0, 0.78f);
        }

        useImage[0].color = new Color(0.8f, 0.8f, 0.8f, 0.78f);
        useImage[1].color = new Color(0.8f, 0.8f, 0.8f, 0.78f);
    }

    void Detail()
    {
        Image image = weaponList[lr, weaponListNo[lr]].GetComponent<Image>();
        image.color = new Color(0.4f, 0.4f, 0.4f, 0.78f);
    }

    void Scroll()
    {
        var spacing = verticalLayoutGroup[lr].spacing;
        var p = 1f - scrollRect[lr].verticalNormalizedPosition;
        var viewportSize = viewRect[lr].sizeDelta.y;
        var harlViewport = viewportSize * 0.5f;
        var nodeSize = nodeRect[lr].sizeDelta.y + spacing;
        var centerPos = (nodeSize * count - viewportSize) * p + harlViewport;
        var topPos = centerPos - harlViewport;
        var bottomPos = centerPos + harlViewport;
        var nodeConterPosition = nodeSize * weaponListNo[lr] + nodeSize / 2f;
        if (topPos > nodeConterPosition)
        {
            var newP = (nodeSize * weaponListNo[lr]) / (nodeSize * count - viewportSize);
            scrollRect[lr].verticalNormalizedPosition = 1f - newP;
        }
        if (nodeConterPosition > bottomPos)
        {
            var newP = (nodeSize * (weaponListNo[lr] + 1) + spacing - viewportSize) / (nodeSize * count - viewportSize);
            scrollRect[lr].verticalNormalizedPosition = 1f - newP;
        }
    }

    void Chang()
    {
        int kariokiba = useL;
        useL = useR;
        useR = kariokiba;
    }
}
