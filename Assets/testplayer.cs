using UnityEngine;
using UnityEngine.InputSystem;

public class testplayer : MonoBehaviour
{
    [SerializeField] private GameObject menuScreen;
    [SerializeField] private GameObject menuSelect;
    [SerializeField] private GameObject gearMenu;
    [SerializeField] private GameObject gear;
    [SerializeField] private GameObject inventoryMenu;
    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject returnMenu;
    [SerializeField] private GameObject Return;
    [SerializeField] private GameObject optionMenu;
    [SerializeField] private GameObject option;

    int menuCount = 0;
    bool isMenuActive = false;
    bool isSelectActive = false;

    PlayerInput playerInput;

    // 各アクションを適切なアクションマップから取得するように変更
    InputAction menuAction; // これはプレイヤーマップまたは共通マップに置いてメニューを開くトリガーとする
    InputAction decisionAction;
    InputAction backAction;
    InputAction rightAction;
    InputAction leftAction;

    void Start()
    {
        menuScreen.SetActive(false);
        playerInput = GetComponent<PlayerInput>();

        // ゲーム開始時はPlayerマップを有効にし、UIマップを無効にする
        playerInput.actions.FindActionMap("Player").Enable();
        playerInput.actions.FindActionMap("UI").Disable(); // 「UI」という名前のアクションマップがあることを前提とします

        // アクションの取得
        // MenuアクションはPlayerマップ（または常時有効なマップ）に置く
        menuAction = playerInput.actions.FindActionMap("Player").FindAction("Menu");
        // UI操作アクションはUIマップから取得
        decisionAction = playerInput.actions.FindActionMap("UI").FindAction("Decision");
        backAction = playerInput.actions.FindActionMap("UI").FindAction("Back");
        rightAction = playerInput.actions.FindActionMap("UI").FindAction("Right");
        leftAction = playerInput.actions.FindActionMap("UI").FindAction("Left");
    }

    void Update()
    {
        // メニューの開閉
        if (menuAction.WasPressedThisFrame())
        {
            isMenuActive = !isMenuActive;
            menuScreen.SetActive(isMenuActive);

            // サブメニューを全て非表示にする
            gearMenu.SetActive(false);
            inventoryMenu.SetActive(false);
            returnMenu.SetActive(false);
            optionMenu.SetActive(false);

            if (isMenuActive)
            {
                // メニューが開いたとき: プレイヤー操作を無効にし、UI操作を有効にする
                playerInput.actions.FindActionMap("Player").Disable();
                playerInput.actions.FindActionMap("UI").Enable();
            }
            else
            {
                // メニューが閉じたとき: プレイヤー操作を有効にし、UI操作を無効にする
                playerInput.actions.FindActionMap("Player").Enable();
                playerInput.actions.FindActionMap("UI").Disable();
                menuCount = 0; // メニュー選択をリセット
                isSelectActive = false; // サブメニューのアクティブ状態をリセット
            }
            Debug.Log("MENU Active: " + isMenuActive);
        }

        // メインメニューがアクティブでない場合、それ以降のメニュー入力を処理しない
        if (!isMenuActive) return;

        // メインメニューからの戻る操作（サブメニューが開いていない場合）
        if (backAction.WasPressedThisFrame() && !isSelectActive)
        {
            menuScreen.SetActive(false);
            isMenuActive = false;
            playerInput.actions.FindActionMap("Player").Enable(); // プレイヤーマップを再度有効化
            playerInput.actions.FindActionMap("UI").Disable(); // UIマップを無効化
            menuCount = 0; // メニュー選択をリセット
            Debug.Log("Backボタンでメニューを閉じました。");
            return; // 処理を終了
        }

        // サブメニューが開いていない場合のみ、メニューオプションをナビゲート
        if (!isSelectActive)
        {
            if (rightAction.WasPressedThisFrame())
            {
                menuCount++;
                if (menuCount > 3) { menuCount = 3; }
            }
            else if (leftAction.WasPressedThisFrame())
            {
                menuCount--;
                if (menuCount < 0) { menuCount = 0; }
            }
        }

        // メニュー選択ロジック
        switch (menuCount)
        {
            case 0: // Gear
                menuSelect.transform.localPosition = gear.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    gearMenu.SetActive(true);
                    inventoryMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;
                }
                if (backAction.WasPressedThisFrame() && isSelectActive)
                {
                    gearMenu.SetActive(false);
                    isSelectActive = false;
                }
                break;
            case 1: // Inventory
                menuSelect.transform.localPosition = inventory.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    inventoryMenu.SetActive(true);
                    gearMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;
                }
                if (backAction.WasPressedThisFrame() && isSelectActive)
                {
                    inventoryMenu.SetActive(false);
                    isSelectActive = false;
                }
                break;
            case 2: // Return
                menuSelect.transform.localPosition = Return.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    returnMenu.SetActive(true);
                    gearMenu.SetActive(false);
                    inventoryMenu.SetActive(false);
                    optionMenu.SetActive(false);
                    isSelectActive = true;
                }
                if (backAction.WasPressedThisFrame() && isSelectActive)
                {
                    returnMenu.SetActive(false);
                    isSelectActive = false;
                }
                break;
            case 3: // Option
                menuSelect.transform.localPosition = option.transform.localPosition;
                if (decisionAction.WasPressedThisFrame())
                {
                    optionMenu.SetActive(true);
                    gearMenu.SetActive(false);
                    returnMenu.SetActive(false);
                    inventoryMenu.SetActive(false);
                    isSelectActive = true;
                }
                if (backAction.WasPressedThisFrame() && isSelectActive)
                {
                    optionMenu.SetActive(false);
                    isSelectActive = false;
                }
                break;
            default:
                break;
        }
    }
}