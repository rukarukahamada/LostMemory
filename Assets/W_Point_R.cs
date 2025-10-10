using System.Collections;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class W_Point_R : MonoBehaviour
{
    Rigidbody rb;

    [SerializeField]
    private GameObject player;

    [SerializeField]
    private GameObject mCamera;

    [Header("FadeInOut")]
    public Image FadeImage;

    [SerializeField]
    public GameObject closeAnchorR;

    GameObject closeL = null;

    public GameObject closeCameraPoint = null;

    public float fadespeed = 8.0f;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        closeAnchorR = FindRAnchor();
        closeCameraPoint= FindCameraPoint();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.transform.position = closeL.transform.position;
            StartCoroutine(FadeOut());
            mCamera.transform.position = closeCameraPoint.transform.position;
            StartCoroutine(FadeIn());
            
        }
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
        
        float minDistance = Mathf.Infinity;

        Vector3 currentPosition = transform.position;
        Vector3 currentRight = transform.right;
        foreach (GameObject anchorL in anchorLList)
        {
            Vector3 anchorPosition = anchorL.transform.position;
            Vector3 directionToAnchor = (anchorPosition - currentPosition).normalized;
            if (Vector3.Dot(currentRight, directionToAnchor) > 0)
            {
                
                float distance = Vector3.Distance(currentPosition, anchorPosition);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    closeL = anchorL;
                }
            }
        }

        return closeL;
    }
    private GameObject FindCameraPoint()
    {
        GameObject[] cameraPList = GameObject.FindGameObjectsWithTag("CameraPoint");

        float minDistance = Mathf.Infinity;

        Vector3 currentPosition = transform.position;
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
