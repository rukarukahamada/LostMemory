using UnityEngine;

public class Door_Manager : MonoBehaviour
{

    [Header("一番近いドア"),SerializeField]
    GameObject nearDoor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        nearDoor=FindNearestDoor();

        
    }
    private GameObject FindNearestDoor()
    {
        GameObject[] doors = GameObject.FindGameObjectsWithTag("Door");
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;

        foreach (GameObject door in doors)
        {
            float distance = Vector3.Distance(transform.position, door.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = door;
            }
        }

        return nearest;
    }
    
    public void selectwarp()
    {
        //if(nearDoor.GetComponent<DoorUp>().check.enabled ==true )
        //{
        //    Debug.Log("doorin");
        //    nearDoor.GetComponent<DoorUp>().warp();
        //}
        //else if (nearDoor.GetComponent<DoorDown>().check.enabled == true)
        //{
        //    Debug.Log("doorin");
        //    nearDoor.GetComponent<DoorDown>().warp();
        //}
        // 1. DoorUpコンポーネントを取得し、Nullチェックを行う
        DoorUp doorUp = nearDoor.GetComponent<DoorUp>();
        if (doorUp != null && doorUp.check.enabled == true)
        {
            Debug.Log("doorin");
            doorUp.warp();
        }
        // 2. DoorDownコンポーネントを取得し、Nullチェックを行う
        else
        {
            DoorDown doorDown = nearDoor.GetComponent<DoorDown>();
            if (doorDown != null && doorDown.check.enabled == true)
            {
                Debug.Log("doorin");
                doorDown.warp();
            }
        }

    }
}
