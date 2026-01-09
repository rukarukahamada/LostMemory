using System.Collections;
using System.Xml.Serialization;
using Cysharp.Threading.Tasks;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    [Header("休憩所を入れる")]
    public Transform target;
    public float minSize;
    public float maxSize;

    public BossSpawn bossSpawn;

    public Vector3 offset; //ズームイン時のカメラ位置　 
    public Vector3 cancelset; //ズームアウト時のカメラ位置
   

    public GameObject player;

    public GameObject closeCameraPoint = null;

    [Header("FadeInOut")]
    public Image FadeImage;

    public float fadespeed = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = new Vector3(0, 1, -10);
        cancelset = new Vector3(0, 3f, -10);
        minSize = 2f; //カメラの最小サイズ
        maxSize = 7f; //カメラの最大サイズ
    }


    private void Update()
    {
        closeCameraPoint = FindCameraPoint();
    }

    public void RestAreaZoom() //ズームイン
    {
        transform.position = target.position + offset;
        
        Camera.main.orthographicSize = minSize;
        

    }
    public void RestAreaZoomOut() //ズームアウト
    {
        StartCoroutine(WaitIn());
        
        StartCoroutine(WaitOut());
         

        
    }

    public void CameraWarp()
    {
        CameraMove(closeCameraPoint.transform.position);
    }
    


    private IEnumerator WaitIn()
    {
        yield return StartCoroutine(FadeOut());
        CameraMove(closeCameraPoint.transform.position);
        Debug.Log("cameramotonimodootta");
        Camera.main.orthographicSize = maxSize;
    }
    private IEnumerator WaitOut()
    {
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(FadeIn());
    }


    private void CameraMove(Vector3 targetCameraPos)
    {

        //yield return StartCoroutine(FadeOut());

        Vector3 newPosition = this.gameObject.transform.position;
        newPosition.x = targetCameraPos.x;
        newPosition.y = targetCameraPos.y;
        this.gameObject.transform.position = newPosition;

        Debug.Log(closeCameraPoint.name + "にワープしました。");
        Debug.Log(transform.position);
        Debug.Log(closeCameraPoint.transform.position+"close");
        Debug.Log(newPosition+"new");
        Debug.Log(targetCameraPos+"target");

        bossSpawn.ResetBoss();

        //yield return StartCoroutine(FadeIn());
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

        float minDistance = Mathf.Infinity;

        Vector3 currentPosition = player.transform.position;
        Vector3 currentRight = transform.right;
        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {

                float distance = Vector3.Distance(currentPosition, anchorPosition);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closeCameraPoint = cameraP;
                }
            }
        }

        return closeCameraPoint;
    }
}
