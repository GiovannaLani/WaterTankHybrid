using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thermometer : MonoBehaviour
{
    public float minValue = 0.0f;
    public float maxValue = 100.0f;

    public float minAngle = -90.0f;
    public float maxAngle = 90.0f;

    public ParticleSystem fire;

    private float currentAngle;
    private float targetAngle;

    public float smoothSpeed = 1.0f;

    private float currentTempNormalizedValue = 1;

    public Pump pump;
    void Start()
    {
        fire.Stop();
        currentAngle = maxAngle;
        targetAngle = maxAngle;
    }

    void Update()
    {
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, smoothSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0, 0, currentAngle);
    }

    public void SetTemperature(float temp, bool isHot)
    {
        currentTempNormalizedValue = Mathf.InverseLerp(maxValue, minValue, temp);
        targetAngle = Mathf.Lerp(minAngle, maxAngle, currentTempNormalizedValue);
        if (isHot && !fire.isPlaying)
        {
            fire.Play();
        }else if(!isHot && fire.isPlaying)
        {
            fire.Stop();
        }
    }

}