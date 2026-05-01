using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sensor : MonoBehaviour
{
    public Material offMaterial;
    public Material onMaterial;
    public Light sensorLight;
    public void SensorOn()
    {
        GetComponent<MeshRenderer>().material = onMaterial;
        sensorLight.enabled = true;
    }
    public void SensorOff()
    {
        GetComponent<MeshRenderer>().material = offMaterial;
        sensorLight.enabled = false;
    }
}
