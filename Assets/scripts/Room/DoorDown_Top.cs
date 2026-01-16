using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
public class DoorDown_Top : MonoBehaviour
{
    [Header("プレイヤーを入れる")]
    public Transform target;

    [Header("検知範囲")]
    public float range = 3;

    [Header("DoorMarkを入れる")]
    public TextMeshProUGUI check;

    [Header("つなっがているドア")]
    public GameObject connectDoor;

    [Header("FadeInOut")]
    public Image FadeImage;

    public float fadespeed = 0.5f;

    [SerializeField]
    private GameObject mCamera;

    public GameObject closeCameraPoint = null;
    private void Awake()
    {

        mCamera = GameObject.FindWithTag("MainCamera");

        GameObject imageObject = GameObject.Find("FadeInOut");

        FadeImage = imageObject.GetComponent<Image>();


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closeCameraPoint = FindCameraPoint();
    }

    // Update is called once per frame
    void Update()
    {


        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= range)
        {
            // プレイヤーが範囲内にいる間、チェックマークを有効化
            check.enabled = true;

        }
        else // 範囲外に出たとき
        {
            check.enabled = false;
        }
    }
    public void warp()
    {
        target.transform.position = connectDoor.transform.position;
        StartCoroutine(cameraWarp(closeCameraPoint.transform.position));
    }

    public IEnumerator cameraWarp(Vector3 targetCameraPos)
    {
        yield return StartCoroutine(FadeOut());
        Vector3 newPosition = mCamera.transform.position;
        newPosition.x = targetCameraPos.x;
        newPosition.y = targetCameraPos.y;
        mCamera.transform.position = newPosition;
        yield return StartCoroutine(FadeIn());
    }
    public IEnumerator FadeOut()
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = time / fadespeed;
            FadeImage.color = color;
            yield return null;
        }
        color.a = 1f;
        FadeImage.color = color;



    }
    public IEnumerator FadeIn()
    {
        float time = 0f;
        Color color = FadeImage.color;
        while (time < fadespeed)
        {
            time += Time.deltaTime;
            color.a = 1f - time / fadespeed;
            FadeImage.color = color;
            yield return null;
        }
        color.a = 0f;
        FadeImage.color = color;


    }

    private GameObject FindCameraPoint()
    {
        GameObject[] cameraPList = GameObject.FindGameObjectsWithTag("CameraPoint");

        Vector3 currentPosition = transform.position;
        Vector3 currentUp = transform.up; // 自身のトランスフォームの上方向

        // 許容誤差を定義
        const float HorizontalTolerance = 1f;

        List<EvaluatedCameraPoint> allCandidates = new List<EvaluatedCameraPoint>();
        float minHorizontalDistance = Mathf.Infinity;

        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 下方向にあるか（Dot積 < 0）をチェック
            // currentUp（上）と逆方向を向いているものを探す
            if (Vector3.Dot(currentUp, directionToAnchor) < 0)
            {
                // 水平距離を計算（XとZの距離）
                Vector3 horizontalDirection = anchorPosition - currentPosition;
                horizontalDirection.y = 0;
                float horizontalDistance = horizontalDirection.magnitude;

                // 実際の3D距離を計算
                float actualDistance = Vector3.Distance(currentPosition, anchorPosition);

                allCandidates.Add(new EvaluatedCameraPoint
                {
                    CameraPoint = cameraP,
                    HorizontalDistance = horizontalDistance,
                    ActualDistance = actualDistance
                });

                if (horizontalDistance < minHorizontalDistance)
                {
                    minHorizontalDistance = horizontalDistance;
                }
            }
        }

        // 候補が一つも見つからなかった場合
        if (minHorizontalDistance == Mathf.Infinity)
        {
            return null;
        }

        // 2. 最小の水平距離に近いものをフィルタリング
        var filteredCandidates = allCandidates
            .Where(c => Mathf.Abs(c.HorizontalDistance - minHorizontalDistance) < HorizontalTolerance)
            .ToList();

        // 3. 候補が2つ以上あるかチェック
        if (filteredCandidates.Count < 2)
        {
            // 1つしかない場合はnullを返す
            return filteredCandidates.Count == 1 ? filteredCandidates[0].CameraPoint : null;
        }

        // 4. 実際の距離でソート
        var sortedCandidates = filteredCandidates
            .OrderBy(c => c.ActualDistance)
            .ToList();

        // 5. 2番目に近い要素を返す
        return sortedCandidates[1].CameraPoint;
    }

    // 評価値を保持するためのヘルパークラス/構造体 (コードの外部に定義)
    public class EvaluatedCameraPoint
    {
        public GameObject CameraPoint;
        public float HorizontalDistance;
        public float ActualDistance;
    }


}
