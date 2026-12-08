using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObj : MonoBehaviour
{
    [SerializeField]
    public float rotateSpeed = 1.0f;

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(Vector3.up, rotateSpeed* Time.deltaTime);
        //this.transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
    }
}
