using UnityEngine;

public class restManager : MonoBehaviour
{
    [SerializeField]
    GameObject[] restList;

    restArea RestArea;
    PlayerController playerController;

    private void Update()
    {
        var rPos =RestArea.nearestArea.transform.position;
        var pPos=playerController.transform.position;
    }
}



//ここにすべてのレストエリアの情報を入れてプレイヤーから位置情報を貰ってプレイヤーに一番近いレストエリアの情報を返す