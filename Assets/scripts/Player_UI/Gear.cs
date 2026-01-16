using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static W_StatusData;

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

    W_GetStatusData statusData;
    bool stop;

    [SerializeField] ScrollRect scrollRect;
    [SerializeField] VerticalLayoutGroup verticalLayoutGroup;
    [SerializeField] RectTransform viewRect;
    [SerializeField] RectTransform nodeRect;

    Image useImage;

    W_StatusDataStore dataStore;
    [SerializeField] restArea restArea;

    private void Start()
    {
        var player = GameObject.Find("player ex").gameObject;
        if (player == null)
            Debug.LogError("Player‚Ì–¼‘O‚ª•ÏX‚³‚ê‚Ä‚¢‚Ü‚·");
        input = player.GetComponent<PlayerInput>();
        if (restArea == null) restArea = player.GetComponent<restArea>();
        UIMap = input.actions.FindActionMap("UI");
        statusData = input.GetComponent<W_GetStatusData>();

        up = UIMap.FindAction("Up");
        dw = UIMap.FindAction("Down");
        ok = UIMap.FindAction("Decision");

        qeuiImage[0] = mainQeui.transform.GetChild(0).GetComponent<Image>();
        qeuiImage[1] = subQeui.transform.GetChild(0).GetComponent<Image>();
        mainWeaponName = mainQeui.transform.GetChild(1).GetComponent<Text>();
        subWeaponName = subQeui.transform.GetChild(1).GetComponent<Text>();
        dataStore = player.GetComponent<W_StatusDataStore>();

        state.SetActive(false);
        openList = false;

        useMain = 0;
        useSub = 1;
        W_StatusData data = dataStore.FindWithID(useMain + 1);
        mainWeaponName.text = data.Name;

        qeuiStatus[0].text = "UŒ‚—Í:" + data.AddDamage.ToString();
        qeuiStatus[1].text = "‘Ï‹v’l:" + data.MaxEndurance.ToString();
        qeuiStatus[2].text = "‰ñ•œ—Ê:" + data.Heal.ToString();
        qeuiStatus[3].text = "ŠˆŠ„‡:" + data.Percent.ToString();

        qeuiType[0].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), data.Genre).ToString();

        data = dataStore.FindWithID(useSub + 1);
        subWeaponName.text = data.Name;

        qeuiType[1].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), data.Genre).ToString();
        if (list == null) list = transform.Find("WeaponList").gameObject;
        list.SetActive(false);
    }

    private void OnEnable()
    {
        stop = true;
        int cont = content.transform.childCount;
        weaponList = new GameObject[cont];
        for (int i = 0; i < cont; i++)
            weaponList[i] = content.transform.GetChild(i).gameObject;
        mainORsub = true;

        listNumber = 0;

        stop = false;
    }

    private void OnDisable()
    {
        state.SetActive(false);
        openList = false;
    }

    private void Update()
    {
        if (stop) return;
        list.SetActive(openList);
        if (!openList) //¶‘¤
        {
            if (up.WasPressedThisFrame()|| dw.WasPressedThisFrame())
            {
                mainORsub = !mainORsub;
                if (mainORsub)
                {
                    W_StatusData data = dataStore.FindWithID((useMain + 1));

                    qeuiStatus[0].text = "UŒ‚—Í:" + data.AddDamage.ToString();
                    qeuiStatus[1].text = "‘Ï‹v’l:" + data.MaxEndurance.ToString();
                    qeuiStatus[2].text = "‰ñ•œ—Ê:" + data.Heal.ToString();
                    qeuiStatus[3].text = "ŠˆŠ„‡:" + data.Percent.ToString();
                }
                else
                {
                    W_StatusData data = dataStore.FindWithID((useSub + 1));

                    qeuiStatus[0].text = "UŒ‚—Í:" + data.AddDamage.ToString();
                    qeuiStatus[1].text = "‘Ï‹v’l:" + data.MaxEndurance.ToString();
                    qeuiStatus[2].text = "‰ñ•œ—Ê:" + data.Heal.ToString();
                    qeuiStatus[3].text = "ŠˆŠ„‡:" + data.Percent.ToString();
                }
            }
            if (ok.WasPressedThisFrame() && restArea.RestCheack)
            {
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
        else           //‰E‘¤
        {
            if (up.WasPressedThisFrame())
            {
                ListColorChange(0);
                UseColor();
                listNumber--;
                if(listNumber < 0)
                {
                    listNumber = weaponList.Length - 1;
                    scrollRect.verticalNormalizedPosition = 0f;
                }
                ListColorChange(0.7f);
                Scroll();
                GetStatus();
            }
            if (dw.WasPressedThisFrame())
            {
                ListColorChange(0);
                UseColor();
                listNumber++;
                if (listNumber >=weaponList.Length)
                {
                    listNumber = 0;
                    scrollRect.verticalNormalizedPosition = 1f;
                }
                ListColorChange(0.7f);
                Scroll();
                GetStatus();
            }
            
            if (ok.WasPressedThisFrame()) 
            {
                if (mainORsub) //main
                {
                    Image image = weaponList[useSub].GetComponent<Image>();
                    image.color = new Color(0, 0, 0, 0.5f);
                    if (listNumber == useSub)
                        Chang();
                    else
                        useMain = listNumber;

                    W_StatusData setData = dataStore.FindWithID((useMain + 1));
                    mainWeaponName.text = setData.Name;

                    qeuiStatus[0].text = "UŒ‚—Í:" + setData.AddDamage.ToString();
                    qeuiStatus[1].text = "‘Ï‹v’l:" + setData.MaxEndurance.ToString();
                    qeuiStatus[2].text = "‰ñ•œ—Ê:" + setData.Heal.ToString();
                    qeuiStatus[3].text = "ŠˆŠ„‡:" + setData.Percent.ToString();
                    qeuiType[0].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), setData.Genre).ToString();
                }
                else           //sub
                {
                    Image image = weaponList[useMain].GetComponent<Image>();
                    image.color = new Color(0, 0, 0, 0.5f);
                    if (listNumber == useMain)
                        Chang();
                    else
                        useSub = listNumber;

                    W_StatusData setData = dataStore.FindWithID((useSub + 1));
                    mainWeaponName.text = setData.Name;

                    qeuiStatus[0].text = "UŒ‚—Í:" + setData.AddDamage.ToString();
                    qeuiStatus[1].text = "‘Ï‹v’l:" + setData.MaxEndurance.ToString();
                    qeuiStatus[2].text = "‰ñ•œ—Ê:" + setData.Heal.ToString();
                    qeuiStatus[3].text = "ŠˆŠ„‡:" + setData.Percent.ToString();
                    qeuiType[1].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), setData.Genre).ToString();
                }

                var mainData = weaponList[useMain].GetComponent<WeapoData>();
                var subData = weaponList[useSub].GetComponent<WeapoData>();
                statusData.main = mainData.ID;
                statusData.sub = subData.ID;
                statusData.SetData(0);
                statusData.SetData(1);

                qeuiType[0].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), mainData.type).ToString();
                qeuiType[1].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), subData.type).ToString();

                W_StatusData data = dataStore.FindWithID(useMain + 1);
                mainWeaponName.text = data.Name;
                data = dataStore.FindWithID(useSub + 1);
                subWeaponName.text = data.Name;

                state.SetActive(false);
                openList = false;
            }
        }
    }

    /// <summary>
    /// ‘I‘ğ‚µ‚Ä‚¢‚é•Ší‚Ìî•ñ‚ğ“üè
    /// </summary>
    void GetStatus()
    {
        WeapoData data = weaponList[listNumber].GetComponent<WeapoData>();    

        status[0].text = "¨ UŒ‚—Í:" + data.attack.ToString();
        status[1].text = "¨ ‘Ï‹v’l:" + data.max.ToString();
        status[2].text = "¨ ‰ñ•œ—Ê:" + data.heal.ToString();
        status[3].text = "¨ ŠˆŠ„‡:" + data.healP.ToString();
        status[4].text = "•Šíí:" + System.Enum.GetName(typeof(WeaponGenre), data.type).ToString();
    }

    /// <summary>
    /// ƒƒCƒ“‘¤AƒTƒu‘¤‚Ì‘•”õ—“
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
    /// List‚Ì‘•”õ—“
    /// </summary>
    /// <param name="v"></param>
    void ListColorChange(float v)
    {
        Image selictImage = weaponList[listNumber].GetComponent<Image>();
        selictImage.color = new Color(v, v, v, 0.5f);
    }

    /// <summary>
    /// Œ»İ‚Ì‘•”õ‚ÌF‚ğ•Ï‚¦‚é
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
    /// ŒğŠ·
    /// </summary>
    void Chang()
    {
        int kariokiba = useMain;
        useMain = useSub;
        useSub = kariokiba;
    }

    /// <summary>
    /// List‚ÌƒXƒNƒ[ƒ‹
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
        var nodeConterPosition = nodeSize * listNumber + nodeSize / 2f;
        if (topPos > nodeConterPosition)
        {
            var newP = (nodeSize * listNumber) / (nodeSize * weaponList.Length - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
        if (nodeConterPosition > bottomPos)
        {
            var newP = (nodeSize * (listNumber + 1) + spacing - viewportSize) / (nodeSize * weaponList.Length - viewportSize);
            scrollRect.verticalNormalizedPosition = 1f - newP;
        }
    }
}