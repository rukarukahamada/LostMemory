using UnityEngine;

public class Gizmo_pos : MonoBehaviour
{
    //シーンでしか見えない、スポーンポイントのデバック用目印
    [SerializeField, Header("表示色")] public Color GizmoColor = Color.red;
   
    private void OnDrawGizmos()
    {
        Gizmos.color = GizmoColor;
        Gizmos.DrawSphere(transform.position, 0.5f);
    }



    
   
}
