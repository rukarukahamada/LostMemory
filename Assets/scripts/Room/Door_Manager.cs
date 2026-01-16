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
        DoorUp_Top doorUpT = nearDoor.GetComponent<DoorUp_Top>();
        DoorUp_Bottom doorUpB = nearDoor.GetComponent<DoorUp_Bottom>();
        DoorDown_Bottom doorDownB = nearDoor.GetComponent<DoorDown_Bottom>();
        DoorDown_Top doorDownT= nearDoor.GetComponent<DoorDown_Top>();
        if (doorUpT != null && doorUpT.check.enabled == true)
        {
            Debug.Log("DoorUT");
            Debug.Log("doorin");
            doorUpT.warp();
        }
        else if (doorUpB != null && doorUpB.check.enabled == true) 
        {
            Debug.Log("DoorUB");
            Debug.Log("doorin");
            doorUpB.warp();
        }

        // 2. DoorDownコンポーネントを取得し、Nullチェックを行う
        else if(doorDownT!=null&&doorDownT.check.enabled==true)
        {
            Debug.Log("DoorDT");
            Debug.Log("doorin");
            doorDownT.warp();
        }


        else if (doorDownB != null && doorDownB.check.enabled == true)
        {
            Debug.Log("DoorUD");
            Debug.Log("doorin");
            doorDownB.warp();
        }

    }
}
