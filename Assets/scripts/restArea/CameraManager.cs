using System.Xml.Serialization;
using Cysharp.Threading.Tasks;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class CameraManager : MonoBehaviour
{
    [Header("休憩所を入れる")]
    public Transform target;
    public float minSize;
    public float maxSize;

    public Vector3 offset; //ズームイン時のカメラ位置　 
    public Vector3 cancelset; //ズームアウト時のカメラ位置
    public Transform obj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = new Vector3(0, 1, -10);
        cancelset = new Vector3(0, 3f, -10);
        minSize = 2f; //カメラの最小サイズ
        maxSize = 5f; //カメラの最大サイズ
    }
    public void RestAreaZoom() //ズームイン
    {
        transform.position = target.position + offset;
        Camera.main.orthographicSize = minSize;
    }
    public void RestAreaZoomOut() //ズームアウト
    {
        transform.position = obj.position;
        Camera.main.orthographicSize = maxSize;
    }
}
