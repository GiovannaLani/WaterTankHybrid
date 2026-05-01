using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;

public class WatertankSimulationTemperature : MonoBehaviour
{
    public TMP_Text textWaterPump1;
    public TMP_Text textWaterPump2;
    public TMP_Text textWaterDemand;
    public TMP_Text textMaxWaterDemand;

    float level;

    string pump1State;
    string pump2State;

    float pump1Temperature;
    float pump2Temperature;

    bool lowSensorActive;
    bool midSensorActive;
    bool highSensorActive;

    bool pump1Hot = false;
    bool pump2Hot = false;
    bool pump1Broken = false;
    bool pump2Broken = false;

    public Pump pump1, pump2;
    float outputFlow = 0;
    public ParticleSystem outputWater;
    public ParticleSystem outputWater2;
    public List<Sensor> sensors;
    public Thermometer thermometer1, thermometer2;
    public ParticleSystem overflowParticle;
    public Lever lever;
    public float maxHeight = 5;
    private float threshold = 15f;
    private float lastSentFlow = -1;

    public float waterDemand = 7500;
    void Start()
    {
        var emission = outputWater.emission;
        emission.rateOverTime = 0;

        var emission2 = outputWater2.emission;
        emission2.rateOverTime = 0;
        SendFlowMessage(false, false);
    }
    public void SetWaterDemand(TMP_InputField newWaterDemand)
    {
        if (float.TryParse(newWaterDemand.text, out float result))
        {
            waterDemand = result;
            textMaxWaterDemand.text = result.ToString();
        }
        newWaterDemand.text = "";

    }
    void Update()
    {
        outputFlow = waterDemand * lever.waterFlow;

        if (Mathf.Abs(outputFlow - lastSentFlow) >= threshold)
        {
            SendFlowMessage(false, false);
            lastSentFlow = outputFlow;
        }

        SetOutputWaterParticle(outputWater);
        SetOutputWaterParticle(outputWater2);
        textWaterDemand.text = "" + System.Math.Truncate(outputFlow);

        currentLevel = Mathf.Lerp(currentLevel, targetLevel, smoothSpeed * Time.deltaTime);
        AdjustWaterLevel(currentLevel);
    }
    void SendFlowMessage(bool error, bool reset)
    {
        string message = outputFlow.ToString("F2") + "&" + (error ? "1" : "0") + "&" + (reset ? "1" : "0"); ;
        #if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalCall("handleMessageFromUnity", message);
        #endif
    }

    private void SetOutputWaterParticle(ParticleSystem waterParticle)
    {
        var emission = waterParticle.emission;
        var shape = waterParticle.shape;
        shape.radius = lever.waterFlow / 2;
        if (level > 0)
        {
            if (!waterParticle.isPlaying) waterParticle.Play();

            emission.rateOverTime = outputFlow / 10;
        }
        else
        {
            if (waterParticle.isPlaying) waterParticle.Stop();
            emission.rateOverTime = 0;
        }
    }
    public float totalvolume, volume, currentLoad;
    public void UpdateWatertank(string message)
    {
        Debug.Log("Received message: " + message);
        string[] values = message.Split('&');
        
        level = float.Parse(values[0], CultureInfo.InvariantCulture);

        totalvolume = float.Parse(values[1], CultureInfo.InvariantCulture);
        volume = float.Parse(values[2], CultureInfo.InvariantCulture);

        pump1State = values[3];
        pump2State = values[4];
        
        pump1Temperature = float.Parse(values[5], CultureInfo.InvariantCulture);
        pump2Temperature = float.Parse(values[6], CultureInfo.InvariantCulture);
        
        currentLoad = float.Parse(values[7], CultureInfo.InvariantCulture);

        if (int.Parse(values[8]) == 0) lowSensorActive = false;
        else lowSensorActive = true;
        if (int.Parse(values[9]) == 0) midSensorActive = false;
        else midSensorActive = true;
        if (int.Parse(values[10]) == 0) highSensorActive = false;
        else highSensorActive = true;
        

        if (int.Parse(values[11]) == 0) pump1Hot = false;
        else pump1Hot = true;
        if (int.Parse(values[12]) == 0) pump2Hot = false;
        else pump2Hot = true;
        if (int.Parse(values[13]) == 0) pump1Broken = false;
        else pump1Broken = true;
        if (int.Parse(values[14]) == 0) pump2Broken = false;
        else pump2Broken = true;
        
        
        
        bool pump1Active = pump1State.Equals("01") || pump1State.Equals("1") || pump1State.Equals("11");
        bool pump2Active = pump2State.Equals("01") || pump2State.Equals("1") || pump2State.Equals("11");

        targetLevel = Mathf.Clamp01(level);

        pump1.UpdatePumpState(pump1State, pump1Broken);
        pump2.UpdatePumpState(pump2State, pump2Broken);

        UpdateSensorsState();

        thermometer1.SetTemperature(pump1Temperature, pump1Hot);
        thermometer2.SetTemperature(pump2Temperature, pump2Hot);

        if (overflowParticle.isStopped && level == 1 && ((pump1Active && !pump1Broken) || (pump2Active && !pump2Broken))) overflowParticle.Play();
        else if (overflowParticle.isPlaying && (level < 1 || ((!pump1Active || pump1Broken) && (!pump2Active || pump2Broken)))) overflowParticle.Stop();

        if (pump1State.Equals("01")) textWaterPump1.text = "2000";
        else if (pump1State.Equals("11")) textWaterPump1.text = "4000";
        else textWaterPump1.text = "0";

        if (pump2State.Equals("01")) textWaterPump2.text = "2000";
        else if (pump2State.Equals("11")) textWaterPump2.text = "4000";
        else textWaterPump2.text = "0";


    }
    private void UpdateSensorsState()
    {
        if (lowSensorActive) sensors[0].SensorOn();
        else sensors[0].SensorOff();

        if (midSensorActive) sensors[1].SensorOn();
        else sensors[1].SensorOff();

        if (highSensorActive) sensors[2].SensorOn();
        else sensors[2].SensorOff();
    }

    private float currentLevel = 0.5f;
    private float targetLevel = 0.5f;
    public float smoothSpeed = 2.0f;

    void AdjustWaterLevel(float level)
    {

        float newScaleY = level * maxHeight;
        if (newScaleY <= 0.1) newScaleY = 0.001f;
        Vector3 newScale = transform.localScale;
        newScale.y = newScaleY;
        transform.localScale = newScale;

        Vector3 newPosition = transform.localPosition;
        newPosition.y = newScaleY;
        transform.localPosition = newPosition;
    }

    public void MakeError()
    {
        SendFlowMessage(true, false);

    }

    public void Reset()
    {
        SendFlowMessage(false, true);
    }
}
