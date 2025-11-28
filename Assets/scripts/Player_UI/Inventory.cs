using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    InputAction up;
    InputAction dw;
    GameObject[] InList;
    int itemListNo = 0;
    PlayerInput input;

    [SerializeField] Text itemName;
    [SerializeField] Text itemData;
    [SerializeField] Image itemImage;
    InputActionMap UIMap;

    [SerializeField] ScrollRect scrollRect;
    [SerializeField] VerticalLayoutGroup verticalLayoutGroup;
    [SerializeField] RectTransform viewRect;
    [SerializeField] RectTransform nodeRect;
    float scroll;
    [SerializeField] int mieteru = 10;
    W_StatusDataStore dataStore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GameObject.Find("player ex").GetComponent<PlayerInput>();
        UIMap = input.actions.FindActionMap("UI");
        if (input == null)
            Debug.Log("Playerの名前が変更されています、用修正");

        up = UIMap.FindAction("Up");
        dw = UIMap.FindAction("Down");

        dataStore = GameObject.Find("player ex").GetComponent<W_StatusDataStore>();
        if (dataStore == null) Debug.Log("player ex が変更されている");

    }
    private void OnEnable()
    {
        InList = new GameObject[transform.childCount];
        for (int i = 0; i < InList.Length; i++)
            InList[i] = transform.GetChild(i).gameObject;
        if (InList.Length > 0)
        {
            scroll = 1f / ((float)InList.Length - mieteru);
            if (scroll < 0f) scroll = 0f;

            itemListNo = 0;
            Image image = InList[itemListNo].GetComponent<Image>();
            image.color = new Color(0.4f, 0.4f, 0.4f, 0.78f);

            var itemID = InList[itemListNo].GetComponent<ItemDetail>().Id;
            var data = dataStore.FindWithID(itemID);
            itemName.text = data.Name;
            itemData.text = data.Info;
            itemImage.sprite = data.Image;

            Scroll();
        }
    }

    private void OnDisable()
    {
        InList = null;
    }

    // Update is called once per frame
    void Update()
    {
        if (InList.Length >= 2) 
        {
            if (up.WasPressedThisFrame())
            {
                Image image = InList[itemListNo].GetComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0.78f);
                itemListNo--;
                if (itemListNo < 0)
                {
                    itemListNo = InList.Length - 1;
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                Detail();
                if (itemListNo != InList.Length - 1)
                    Scroll();
            }
            if (dw.WasPressedThisFrame())
            {
                Image image = InList[itemListNo].GetComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0.78f);
                itemListNo++;
                if (itemListNo >= InList.Length)
                {
                    itemListNo = 0;
                    scrollRect.verticalNormalizedPosition = 1.0f;
                }
                Detail();
                if (itemListNo != 0)
                    Scroll();
            }
        }
    }

    void Detail()
    {
        Image image = InList[itemListNo].GetComponent<Image>();
        image.color = new Color(0.4f, 0.4f, 0.4f, 0.78f);

        var itemID = InList[itemListNo].GetComponent<ItemDetail>().Id;
        var data = dataStore.FindWithID(itemID);
        itemName.text = data.Name;
        itemData.text = data.Info;
        itemImage.sprite = data.Image;
    }

    void Scroll() //スクロール
    {
        var spacing = verticalLayoutGroup.spacing;
        var p = 1f - scrollRect.verticalNormalizedPosition;
        var nodeCount = InList.Length;
        var viewportSize = viewRect.sizeDelta.y;
        var harlViewport = viewportSize * 0.5f;
        var nodeSize = nodeRect.sizeDelta.y + spacing;
        var centerPos = (nodeSize * nodeCount - viewportSize) * p + harlViewport;
        var topPos = centerPos - harlViewport;
        var bottomPos = centerPos + harlViewport;
        var nodeConterPosition = nodeSize * itemListNo + nodeSize / 2f;
        if (topPos > nodeConterPosition)
        {
            var newP = (nodeSize * itemListNo) / (nodeSize * nodeCount - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
        if (nodeConterPosition > bottomPos)
        {
            var newP = (nodeSize * (itemListNo + 1) + spacing - viewportSize) / (nodeSize * nodeCount - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
    }
}
