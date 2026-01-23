using System.Collections;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class W_Point_R : MonoBehaviour
{
    Rigidbody rb;

    [SerializeField]
    private Enemy_HP_Manager Enemy_hp_Manager;

    //[SerializeField]
    //private restArea restarea;

    [SerializeField]
    private GameObject player;

    [SerializeField]
    private GameObject mCamera;

    [Header("FadeInOut")]
    public Image FadeImage;

    [SerializeField]
    public GameObject closeAnchorL;

    GameObject closeL = null;

    public GameObject closeCameraPoint = null;

    public float fadespeed = 0.5f;



    //[SerializeField]
    //private PlayerInput playerInput;

    private void Awake()
    {
        player = GameObject.FindWithTag("Player");
        mCamera = GameObject.FindWithTag("MainCamera");

        GameObject imageObject = GameObject.Find("FadeInOut");

        FadeImage = imageObject.GetComponent<Image>();

        //playerInput=GetComponent<PlayerInput>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        closeAnchorL = FindRAnchor();
        closeCameraPoint = FindCameraPoint();

    }

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //player.transform.position = closeL.transform.position;
            //StartCoroutine(FadeOut());
            //Vector3 newPosition = mCamera.transform.position;
            //newPosition.x = closeCameraPoint.transform.position.x;
            //newPosition.y = closeCameraPoint.transform.position.y;
            //mCamera.transform.position = newPosition;
            //StartCoroutine(FadeIn());


            //if (playerInput != null)
            //{
           //     playerInput.DeactivateInput();
           // }

            // プレイヤーとカメラの瞬間移動処理をFadeOutの完了を待つように変更（推奨）
            // または、FadeOutのコルーチン内の一番暗い部分に移動させる

            // 修正されたFadeInOutのコルーチンを順番に実行
            StartCoroutine(TeleportAndFade(closeAnchorL.transform.position, closeCameraPoint.transform.position));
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

        //restarea = player.GetComponent<restArea>();


        //-------------------------------------------------
        var spawnobj = GameObject.FindWithTag("Spawn");
        SpawnPoint spawnPoint = spawnobj.GetComponent<SpawnPoint>();
        spawnPoint.Spawn();

        //closeAnchorL = FindRAnchor();
        //closeCameraPoint = FindCameraPoint();

        // 1. フェードアウト
        yield return StartCoroutine(FadeOut());

        

        

        // 1. フェードアウト
        //yield return StartCoroutine(FadeOut());

        // 2. 画面が完全に暗くなっている間にテレポート
        player.transform.position = targetPlayerPos;
        Vector3 newPosition = mCamera.transform.position;
        newPosition.x = targetCameraPos.x;
        newPosition.y = targetCameraPos.y;
        mCamera.transform.position = newPosition;

        // 3. フェードイン
        yield return StartCoroutine(FadeIn());

        // 4. フェードインが完了した後でプレイヤーの入力を有効化
        //if (playerInput != null)
        //{
        //    playerInput.ActivateInput();
        //}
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

    private GameObject FindRAnchor()
    {
        GameObject[] anchorLList = GameObject.FindGameObjectsWithTag("AnchorL");

        float minHeightDifference = Mathf.Infinity;

        GameObject closeL = null;

        Vector3 currentPosition = transform.position;
        Vector3 currentRight = transform.right;
        foreach (GameObject anchorL in anchorLList)
        {
            Vector3 anchorPosition = anchorL.transform.position;
            // 現在のオブジェクトからカメラポイントへの方向ベクトル
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 1. 右方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {
                // 高さの差の絶対値を計算
                float heightDifference = Mathf.Abs(anchorPosition.y - currentPosition.y);

                // 最小の高さの差を更新
                if (heightDifference < minHeightDifference)
                {
                    minHeightDifference = heightDifference;
                }
            }
        }
        if (minHeightDifference == Mathf.Infinity)
        {
            return null;
        }

        float minDistance = Mathf.Infinity;

        foreach (GameObject anchorL in anchorLList)
        {
            Vector3 anchorPosition = anchorL.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 1. 右方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {
                // 2. 最小の高さの差と**ほぼ同じ**高さを持つかをチェック (許容誤差 $\epsilon$ を使用)
                float heightDifference = Mathf.Abs(anchorPosition.y - currentPosition.y);
                const float heightTolerance = 0.1f; // 許容する高さの誤差 (調整可能)

                if (Mathf.Abs(heightDifference - minHeightDifference) < heightTolerance)
                {
                    // 3. その中で、最も距離が近いものを探す
                    float distance = Vector3.Distance(currentPosition, anchorPosition);

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closeL = anchorL;
                    }
                }
            }
        }
        

        return closeL;
    }
    private GameObject FindCameraPoint()
    {
        GameObject[] cameraPList = GameObject.FindGameObjectsWithTag("CameraPoint");

        float minHeightDifference = Mathf.Infinity;

        GameObject closeCameraPoint = null;

        Vector3 currentPosition = transform.position;
        Vector3 currentRight = transform.right;
        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            // 現在のオブジェクトからカメラポイントへの方向ベクトル
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 1. 右方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {
                // 高さの差の絶対値を計算
                float heightDifference = Mathf.Abs(anchorPosition.y - currentPosition.y);

                // 最小の高さの差を更新
                if (heightDifference < minHeightDifference)
                {
                    minHeightDifference = heightDifference;
                }
            }
        }
        if (minHeightDifference == Mathf.Infinity)
        {
            return null;
        }

        float minDistance = Mathf.Infinity;

        foreach (GameObject cameraP in cameraPList)
        {
            Vector3 anchorPosition = cameraP.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;

            // 1. 右方向にあるか（Dot積 > 0）をチェック
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {
                // 2. 最小の高さの差と**ほぼ同じ**高さを持つかをチェック (許容誤差 $\epsilon$ を使用)
                float heightDifference = Mathf.Abs(anchorPosition.y - currentPosition.y);
                const float heightTolerance = 0.1f; // 許容する高さの誤差 (調整可能)

                if (Mathf.Abs(heightDifference - minHeightDifference) < heightTolerance)
                {
                    // 3. その中で、最も距離が近いものを探す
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
