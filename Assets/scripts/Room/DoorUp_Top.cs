using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class DoorUp_Top: MonoBehaviour
{
    [Header("プレイヤーを入れる")]
    public Transform target;

    [Header("検知範囲")]
    public float range=3;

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

        // 水平距離（左右の差）の最小値を格納する変数
        float minHorizontalDistance = Mathf.Infinity;

        GameObject closeCameraPoint = null;

        Vector3 currentPosition = transform.position;
        // 上方向を基準にする (下方向を判定するために使用)
        Vector3 currentUp = transform.up;

        // 1. **下方向**にあるCameraPointの中で、**水平距離**が最小のものを探す

        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            // 現在のオブジェクトからカメラポイントへの方向ベクトル
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 【方向チェック】1. 上方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentUp, directionToAnchor) > 0)
            {
                // 水平方向のベクトルを計算（Y軸成分を無視）
                Vector3 horizontalDirection = anchorPosition - currentPosition;
                horizontalDirection.y = 0;

                // 水平距離（左右の差）を計算
                float horizontalDistance = horizontalDirection.magnitude;

                // 最小の水平距離を更新
                if (horizontalDistance < minHorizontalDistance)
                {
                    minHorizontalDistance = horizontalDistance;
                }
            }
        }

        // CameraPointが一つも見つからなかった場合
        if (minHorizontalDistance == Mathf.Infinity)
        {
            return null;
        }

        // 2. **最小の水平距離**を持つCameraPointの中で、**最も距離が近いもの**を探す

        float minDistance = Mathf.Infinity;
        const float horizontalTolerance = 0.5f; // 許容する水平距離の誤差 (調整可能)

        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 【方向チェック】1. 上方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentUp, directionToAnchor) > 0)
            {
                // 水平方向のベクトルを計算
                Vector3 horizontalDirection = anchorPosition - currentPosition;
                horizontalDirection.y = 0;
                float horizontalDistance = horizontalDirection.magnitude;

                // 【水平距離チェック】2. 最小の水平距離と**ほぼ同じ**水平距離を持つかをチェック
                if (Mathf.Abs(horizontalDistance - minHorizontalDistance) < horizontalTolerance)
                {
                    // 【距離チェック】3. その中で、最も距離が近いものを探す（距離はVector3.Distanceを使用）
                    float distance = Vector3.Distance(currentPosition, anchorPosition);

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closeCameraPoint = cameraP;
                    }
                }
            }
        }

        return closeCameraPoint;
    }

}