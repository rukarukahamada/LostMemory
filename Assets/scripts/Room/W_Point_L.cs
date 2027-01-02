using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class W_Point_L : MonoBehaviour
{
    Rigidbody rb;

    [SerializeField]
    private Enemy_HP_Manager Enemy_hp_Manager;

    [SerializeField]
    private restArea restarea;

    [SerializeField]
    private GameObject player;

    [SerializeField]
    private GameObject mCamera;

    [Header("FadeInOut")]
    public Image FadeImage;

    [SerializeField]
    public GameObject closeAnchorL;

    GameObject closeR = null;

    public GameObject closeCameraPoint = null;
    
    public float fadespeed = 0.5f;

    private void Awake()
    {
        player = GameObject.FindWithTag("Player");
        mCamera = GameObject.FindWithTag("MainCamera");

        GameObject imageObject = GameObject.Find("FadeInOut");

        FadeImage = imageObject.GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        closeAnchorL = FindLAnchor();
        closeCameraPoint = FindCameraPoint();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 修正されたFadeInOutのコルーチンを順番に実行
            StartCoroutine(TeleportAndFade(closeR.transform.position, closeCameraPoint.transform.position));
        }
    }
    public IEnumerator TeleportAndFade(Vector3 targetPlayerPos, Vector3 targetCameraPos)
    {
        // プレイヤーの入力を無効化しているのはOnTriggerEnter直後

        GameObject[] enemy = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject obj in enemy)
        {
            // その敵が HP マネージャーを持っていれば取得して実行
            if (obj.TryGetComponent<Enemy_HP_Manager>(out var hpManager))
            {
                hpManager.HPdestroy();
            }
            Destroy(obj);
        }

        restarea = player.GetComponent<restArea>();

        //-------------------------------------------------
        var spawnobj = GameObject.FindWithTag("Spawn");
        SpawnPoint spawnPoint = spawnobj.GetComponent<SpawnPoint>();
        spawnPoint.Spawn();

        // 1. フェードアウト
        yield return StartCoroutine(FadeOut());

        // 2. 画面が完全に暗くなっている間にテレポート
        player.transform.position = targetPlayerPos;
        Vector3 newPosition = mCamera.transform.position;
        newPosition.x = targetCameraPos.x;
        newPosition.y = targetCameraPos.y;
        mCamera.transform.position = newPosition;

        // 3. フェードイン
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

    private GameObject FindLAnchor()
    {
        GameObject[] anchorRList = GameObject.FindGameObjectsWithTag("AnchorR");

        float minDistance = Mathf.Infinity;

        Vector3 currentPosition = transform.position;
        Vector3 currentLeft = -transform.right;
        foreach (GameObject anchorR in anchorRList)
        {
            Vector3 anchorPosition = anchorR.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;
            if (Vector3.Dot(currentLeft, directionToAnchor) > 0)
            {

                float distance = Vector3.Distance(currentPosition, anchorPosition);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closeR = anchorR;
                }
            }
        }

        return closeR;
    }
    public GameObject FindCameraPoint()
    {
        GameObject[] cameraPList = GameObject.FindGameObjectsWithTag("CameraPoint");

        float minDistance = Mathf.Infinity;

        Vector3 currentPosition = transform.position;
        Vector3 currentRight = -transform.right;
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
