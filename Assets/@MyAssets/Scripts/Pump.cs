using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Pump : MonoBehaviour
{
    public ParticleSystem pumpWater;
    public TMP_Text pumpText;
    public Material pumpTextMaterial;
    public Color onColor, offColor, superOn, wrong;
    public ParticleSystem smoke;
    public void UpdatePumpState(string motorPump, bool isBroken)
    {
        pumpText.text = motorPump;
        bool isActive = false;
        if (motorPump.Equals("01") || motorPump.Equals("1") ||  motorPump.Equals("11")) isActive = true;
        if (motorPump.Equals("01") || motorPump.Equals("1"))
        {
            var emission = pumpWater.emission;
            emission.rateOverTime = 100;

            var shape = pumpWater.shape;
            shape.angle = 4;
            shape.radius = 0.1f;
            pumpTextMaterial.color = onColor;

        }
        else if (motorPump.Equals("11"))
        {
            var emission = pumpWater.emission;
            emission.rateOverTime = 300;

            var shape = pumpWater.shape;
            shape.angle = 5;
            shape.radius = 0.3f;
            pumpTextMaterial.color = superOn;

        }
        else if (motorPump.Equals("00"))
        {
            pumpTextMaterial.color = offColor;
        }
        if (motorPump.Equals("10"))
        {
            if (!smoke.isPlaying) smoke.Play();
            pumpTextMaterial.color = wrong;

        }
        else
        {
            if (smoke.isPlaying) smoke.Stop();
        }

        if (!isBroken)
        {
            if (isActive)
                pumpWater.Play();
            else
                pumpWater.Stop();
        }
        else
        {
            pumpWater.Stop();
        }
    }

}
