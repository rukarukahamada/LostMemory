using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// MENUのGear管理クラス
/// 武器データをもとに、装備の入れ替えや変更ができる
/// </summary>
public class Gear : MonoBehaviour
{
    PlayerInput input;
    InputActionMap UIMap;
    InputAction up;
    InputAction dw;
    InputAction ok;

    [SerializeField] GameObject mainQeui;
    [SerializeField] GameObject subQeui;
    Text mainWeaponName, subWeaponName;

    [SerializeField] Text[] qeuiStatus=new Text[4];
    [SerializeField] Text[] qeuiType = new Text[2];
    [SerializeField] Text[] status = new Text[5];

    Image[] qeuiImage = new Image[2];
    [SerializeField] GameObject list;
    [SerializeField] GameObject state;
    [SerializeField] GameObject content;
    GameObject[] weaponList;
    int useMain, useSub;
    bool mainORsub;
    bool openList;
    int listNumber;

    GetWeaponData statusData;

    [SerializeField] ScrollRect scrollRect;
    [SerializeField] VerticalLayoutGroup verticalLayoutGroup;
    [SerializeField] RectTransform viewRect;
    [SerializeField] RectTransform nodeRect;

    Image useImage;

    WeaponDataStore dataStore;
    [SerializeField] restArea restArea;

    private void Start()
    {
        var player = GameObject.Find("player ex").gameObject;
        input = player.GetComponent<PlayerInput>();
        if (restArea == null) restArea = player.GetComponent<restArea>();
        UIMap = input.actions.FindActionMap("UI");
        statusData = input.GetComponent<GetWeaponData>();

        up = UIMap.FindAction("Up");
        dw = UIMap.FindAction("Down");
        ok = UIMap.FindAction("Decision");

        qeuiImage[0] = mainQeui.transform.GetChild(0).GetComponent<Image>();
        qeuiImage[1] = subQeui.transform.GetChild(0).GetComponent<Image>();
        mainWeaponName = mainQeui.transform.GetChild(1).GetComponent<Text>();
        subWeaponName = subQeui.transform.GetChild(1).GetComponent<Text>();
        dataStore = player.GetComponent<WeaponDataStore>();

        state.SetActive(false);
        openList = false;

        //表示データの初期化

        useMain = 0;
        useSub = 1;
        WeaponData data = dataStore.FindWithID(useMain + 1);
        mainWeaponName.text = data.Name;
        SetStatus(data);
        WeaponTypeText(qeuiType[0], data.Genre);

        data = dataStore.FindWithID(useSub + 1);
        subWeaponName.text = data.Name;
        WeaponTypeText(qeuiType[1], data.Genre);

        if (list == null) list = transform.Find("WeaponList").gameObject;

        mainORsub = true;
        list.SetActive(false);

        int count = content.transform.childCount;
        weaponList = new GameObject[count];
        for (int i = 0; i < count; i++)
            weaponList[i] = content.transform.GetChild(i).gameObject;

        listNumber = 0;
    }

    private void OnDisable()
    {
        //所持している武器リストを非表示
        state.SetActive(false);
        openList = false;
    }

    private void Update()
    {
        list.SetActive(openList);
        if (!openList) // 左側 (現在装備中の武器が並んでいる)を選択している
        {
            // 上下入力を検知した
            if (up.WasPressedThisFrame() || dw.WasPressedThisFrame())
            {
                //表示している数値を変更する
                mainORsub = !mainORsub;
                if (mainORsub)
                {
                    SetStatus(dataStore.FindWithID(useMain + 1));
                }
                else
                {
                    SetStatus(dataStore.FindWithID(useSub + 1));
                }
            }
            // 決定入力を検知した
            if (ok.WasPressedThisFrame() && restArea.RestCheack)
            {
                //所持している武器リストを表示　選択状態にする
                state.SetActive(true);
                openList = true;

                ListColorChange(0.7f);
                if (mainORsub)
                    useImage = weaponList[useSub].GetComponent<Image>();
                else
                    useImage = weaponList[useMain].GetComponent<Image>();
                UseColor();
                ListColorChange(0.7f);
                GetStatus();
            }
            QeuiListColor();
        }
        else           //右側 (装備できる武器が並んでいる)を選択している
        {
            // 上入力を検知した
            if (up.WasPressedThisFrame())
            {
                //今、選択している箇所の色をなくし　新しく選択する箇所に色を付ける
                ListColorChange(0);
                UseColor();
                listNumber--;
                if (listNumber < 0)
                {
                    listNumber = weaponList.Length - 1;
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                ListColorChange(0.7f);
                Scroll();
                GetStatus();
            }
            // 下入力を検知した
            if (dw.WasPressedThisFrame())
            {
                //今、選択している箇所の色をなくし　新しく選択する箇所に色を付ける
                ListColorChange(0);
                UseColor();
                listNumber++;
                if (listNumber >= weaponList.Length)
                {
                    listNumber = 0;
                    scrollRect.verticalNormalizedPosition = 1f;
                }
                ListColorChange(0.7f);
                Scroll();
                GetStatus();
            }
            // 決定入力を検知した
            if (ok.WasPressedThisFrame())
            {
                //今、選択している欄を判断し、交換する
                //今、装備している武器を選択した場合、入れ替える
                if (mainORsub) //main
                {
                    Image image = weaponList[useSub].GetComponent<Image>();
                    image.color = new Color(0, 0, 0, 0.5f);
                    if (listNumber == useSub)
                        Chang();
                    else
                        useMain = listNumber;

                    WeaponData setData = dataStore.FindWithID((useMain + 1));
                    mainWeaponName.text = setData.Name;
                    SetStatus(setData);
                    WeaponTypeText(qeuiType[0], setData.Genre);
                }
                else           //sub
                {
                    Image image = weaponList[useMain].GetComponent<Image>();
                    image.color = new Color(0, 0, 0, 0.5f);
                    if (listNumber == useMain)
                        Chang();
                    else
                        useSub = listNumber;

                    WeaponData setData = dataStore.FindWithID((useSub + 1));
                    mainWeaponName.text = setData.Name;

                    SetStatus(setData);
                    WeaponTypeText(qeuiType[1], setData.Genre);
                }

                var mainData = weaponList[useMain].GetComponent<MenuWeaponData>();
                var subData = weaponList[useSub].GetComponent<MenuWeaponData>();
                statusData.main = mainData.ID;
                statusData.sub = subData.ID;
                statusData.SetData(0);
                statusData.SetData(1);

                WeaponTypeText(qeuiType[0], mainData.type);
                WeaponTypeText(qeuiType[1], subData.type);

                WeaponData data = dataStore.FindWithID(useMain + 1);
                mainWeaponName.text = data.Name;
                data = dataStore.FindWithID(useSub + 1);
                subWeaponName.text = data.Name;

                state.SetActive(false);
                openList = false;
            }
        }
    }

    /// <summary>
    /// 現在装備している武器のステータスを表示する
    /// </summary>
    /// <param name="data">表示する武器</param>
    void SetStatus(WeaponData data)
    {
        qeuiStatus[0].text = "攻撃力:" + data.AddDamage.ToString();
        qeuiStatus[1].text = "耐久値:" + data.MaxEndurance.ToString();
        qeuiStatus[2].text = "回復量:" + data.Heal.ToString();
        qeuiStatus[3].text = "活割合:" + data.Percent.ToString();
    }

    /// <summary>
    /// 選択している武器の情報を入手
    /// </summary>
    void GetStatus()
    {
        MenuWeaponData data = weaponList[listNumber].GetComponent<MenuWeaponData>();

        status[0].text = "→ 攻撃力:" + data.attack.ToString();
        status[1].text = "→ 耐久値:" + data.max.ToString();
        status[2].text = "→ 回復量:" + data.heal.ToString();
        status[3].text = "→ 活割合:" + data.healP.ToString();
        WeaponTypeText(status[4], data.type);
    }

    /// <summary>
    /// 武器種の表示
    /// </summary>
    /// <param name="t">表示箇所</param>
    /// <param name="type">武器種番号</param>
    void WeaponTypeText(Text t, int type)
    {
        t.text = "武器種:" + type switch
        {
            0 => "大剣",
            1 => "直剣",
            _ => "なにか"
        };
    }

    /// <summary>
    /// メイン側、サブ側の装備欄
    /// </summary>
    void QeuiListColor()
    {
        if (mainORsub)
        {
            qeuiImage[0].color = new Color(0.7f, 0.7f, 0.7f, 0.5f);
            qeuiImage[1].color = new Color(0f, 0f, 0f, 0.5f);
        }
        else
        {
            qeuiImage[1].color = new Color(0.7f, 0.7f, 0.7f, 0.5f);
            qeuiImage[0].color = new Color(0f, 0f, 0f, 0.5f);
        }
    }

    /// <summary>
    /// Listの装備欄
    /// </summary>
    /// <param name="v">色の付け具合</param>
    void ListColorChange(float v)
    {
        Image selictImage = weaponList[listNumber].GetComponent<Image>();
        selictImage.color = new Color(v, v, v, 0.5f);
    }

    /// <summary>
    /// 現在の装備の色を変える
    /// </summary>
    void UseColor()
    {
        if (mainORsub)
        {
            useImage = weaponList[useSub].GetComponent<Image>();
            useImage.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        }
        else
        {
            useImage = weaponList[useMain].GetComponent<Image>();
            useImage.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        }
    }

    /// <summary>
    /// 交換
    /// </summary>
    void Chang()
    {
        int kariokiba = useMain;
        useMain = useSub;
        useSub = kariokiba;
    }

    /// <summary>
    /// Listの自動スクロール
    /// </summary>
    void Scroll()
    {
        var spacing = verticalLayoutGroup.spacing;
        var p = 1f - scrollRect.verticalNormalizedPosition;
        var viewportSize = viewRect.sizeDelta.y;
        var harlViewport = viewportSize * 0.5f;
        var nodeSize = nodeRect.sizeDelta.y + spacing;
        var centerPos = (nodeSize * weaponList.Length - viewportSize) * p + harlViewport;
        var topPos = centerPos - harlViewport;
        var bottomPos = centerPos + harlViewport;
        var nodeCenterPosition = nodeSize * listNumber + nodeSize / 2f;
        if (topPos > nodeCenterPosition)
        {
            var newP = (nodeSize * listNumber) / (nodeSize * weaponList.Length - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
        if (nodeCenterPosition > bottomPos)
        {
            var newP = (nodeSize * (listNumber + 1) + spacing - viewportSize) / (nodeSize * weaponList.Length - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
    }
}