using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankMove : MonoBehaviour
{
    Vector3 newPos;

    private void Start()
    {
        newPos = gameObject.transform.position;
    }
    // Update is called once per frame
    void Update()
    {
        newPos.z += Time.deltaTime;
        gameObject.transform.position = newPos;
    }
}
