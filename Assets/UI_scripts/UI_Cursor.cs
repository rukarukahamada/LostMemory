using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//使わなくなる-----------------UIのplayerInputに変更予定--------------------------
public class UI_Cursor: MonoBehaviour
{
    public RectTransform cursorTransform;
    public float moveSpeed = 1000f;
    public Canvas canvas;
    public float deadZone = 0.2f;

    private PointerEventData pointerData;
    private EventSystem eventSystem;
    private GraphicRaycaster raycaster;

    void Start()
    {
        eventSystem = EventSystem.current;
        raycaster = canvas.GetComponent<GraphicRaycaster>();

        // マウスカーソルを非表示（必要なら）
        //Cursor.visible = false;
    }

    void Update()
    {
        HandleMovement();
        HandleClick();
    }

    void HandleMovement()
    {
        // 左スティックの入力
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector2 input = new Vector2(horizontal, vertical);

        // デッドゾーン処理（小さい入力は無視）
        if (input.magnitude < deadZone)
            input = Vector2.zero;

        // カーソル移動
        cursorTransform.anchoredPosition += input * moveSpeed * Time.deltaTime;

        // 画面制限
        Vector2 clampedPos = cursorTransform.anchoredPosition;
        clampedPos.x = Mathf.Clamp(clampedPos.x, -900, 900);
        clampedPos.y = Mathf.Clamp(clampedPos.y, -500, 500);
        cursorTransform.anchoredPosition = clampedPos;
    }

    void HandleClick()
    {
        // AボタンやSubmitボタンを押したとき（Enterキーでも動作）
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetButtonDown("Submit") || Input.GetKeyDown(KeyCode.JoystickButton0))
        {
            pointerData = new PointerEventData(eventSystem);
            pointerData.position = cursorTransform.position;

            List<RaycastResult> results = new List<RaycastResult>();
            raycaster.Raycast(pointerData, results);

            foreach (RaycastResult result in results)
            {
                if (ExecuteEvents.CanHandleEvent<IPointerClickHandler>(result.gameObject))
                {
                    // 処理できる場合のみ実行
                    ExecuteEvents.Execute(result.gameObject, pointerData, ExecuteEvents.pointerClickHandler);
                }
            }
        }
    }
}














