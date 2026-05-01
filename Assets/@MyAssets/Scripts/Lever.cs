using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations.Rigging;

public class Lever : MonoBehaviour
{
    public Transform lever;         
    public float minAngle = -45f;     
    public float maxAngle = 45f;      
    public float waterFlow;         
    public Camera mainCamera;    
    private bool leverSelected = false; 
    private Vector3 initialPointLever;     

    public Toggle autoToggle;
    public GameObject[] arrows;
    public float changeSpeed = 10f;  
    private bool isAutomated = false;  
    private Coroutine autoCoroutine;
    private float currentAngle;        
    private float targetAngle;        
    public GameObject person;
    public Transform handle;
    public Transform hand;
    public TwoBoneIKConstraint ikHand;

    public Transform cubeWaterAmount;          
    public float maximumHeight = 5f;   
    private Vector3 cubeBaseScale;   
    private Vector3 cubeBasePosition;

    void Start()
    {
        lever.localRotation = Quaternion.Euler(lever.localRotation.eulerAngles.x, lever.localRotation.eulerAngles.y, maxAngle);
        autoToggle.onValueChanged.AddListener(OnToggleChanged);
        currentAngle = NormalizeAngle(lever.localRotation.eulerAngles.z);
        initialPointLever = lever.position;
        ikHand.weight = 0;
        cubeBaseScale = cubeWaterAmount.localScale;
        cubeBasePosition = cubeWaterAmount.position;
        UpdateCuboHeight();

    }
    float DiscretizarFlujo(float valor, int pasos)
    {
        return Mathf.Round(valor * pasos) / pasos;
    }
    void Update()
    {
        if(!isAutomated)
        {
            ikHand.weight = 0;
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.transform == lever)
                    {
                        leverSelected = true;
                    }
                }
            }

            if (leverSelected && Input.GetMouseButton(0))
            {
                MoverPalancaConRaton();
            }

            if (Input.GetMouseButtonUp(0))
            {
                leverSelected = false;
            }
        }
    }

    void MoverPalancaConRaton()
    {
        Vector3 mousePos = Input.mousePosition;

        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        Plane plane = new Plane(Vector3.right, initialPointLever); 
        float distance;

        if (plane.Raycast(ray, out distance))
        {
            Vector3 pointScreen = ray.GetPoint(distance);

            float differenceY = pointScreen.y - initialPointLever.y;

            float angle = Mathf.Lerp(maxAngle, minAngle, Mathf.InverseLerp(-1f, 1f, differenceY));

            angle = Mathf.Clamp(angle, minAngle, maxAngle);

            lever.localRotation = Quaternion.Euler(lever.localRotation.eulerAngles.x, lever.localRotation.eulerAngles.y, angle);

            waterFlow = Mathf.InverseLerp(maxAngle, minAngle, angle);
            waterFlow = DiscretizarFlujo(waterFlow, 10);
            UpdateCuboHeight();
        }
    }

    void UpdateArmAndHandPosition(float angulo)
    {
        hand.position = handle.position ;
    }

    public void OnToggleChanged(bool isOn)
    {
        isAutomated = isOn;
        ChangeArrows(!isOn);
        if (isOn)
        {
            StartCoroutine(AumentarPesoIK());
        }
        else
        {
            if (autoCoroutine != null)
            {
                StopCoroutine(autoCoroutine);
                ikHand.weight = 0; 

            }
        }
    }
    private void ChangeArrows(bool isOn)
    {
        foreach(GameObject arrow in arrows)
        {
            arrow.SetActive(isOn);
        }
    }
    IEnumerator AumentarPesoIK()
    {
        while (ikHand.weight < 0.6f && isAutomated)
        {
            ikHand.weight += 0.05f; 
            yield return new WaitForSeconds(0.01f); 
        }

        ikHand.weight = 1;

        currentAngle = NormalizeAngle(lever.localRotation.eulerAngles.z);
        if(isAutomated) autoCoroutine = StartCoroutine(AutoChangeSlider());
    }
    IEnumerator AutoChangeSlider()
    {
        while (isAutomated)
        {
            targetAngle = Random.Range(minAngle, maxAngle);
            if (Random.value < 0.1f) targetAngle = maxAngle;
            while ((Mathf.Abs(NormalizeAngle(currentAngle) - targetAngle)) > 0.01f)
            {
                currentAngle = Mathf.MoveTowards(NormalizeAngle(currentAngle), targetAngle, changeSpeed * Time.deltaTime);
                lever.localRotation = Quaternion.Euler(lever.localRotation.eulerAngles.x, lever.localRotation.eulerAngles.y, currentAngle);
                waterFlow = Mathf.InverseLerp(maxAngle, minAngle, currentAngle);
                waterFlow = DiscretizarFlujo(waterFlow, 10);
                if (waterFlow < 0.1) waterFlow = 0;
                UpdateCuboHeight();
                UpdateArmAndHandPosition(currentAngle);

                yield return null;  
            }

            yield return new WaitForSeconds(Random.value * 5);
        }
    }

    float NormalizeAngle(float angle)
    {
        if (angle > 180)
            angle -= 360;
        return angle;
    }

    void UpdateCuboHeight()
    {
        float nuevaAltura = Mathf.Lerp(0f, maximumHeight, waterFlow);

        Vector3 nuevaEscala = new Vector3(cubeBaseScale.x, nuevaAltura / cubeBaseScale.y, cubeBaseScale.z);
        cubeWaterAmount.localScale = nuevaEscala;

        cubeWaterAmount.position = new Vector3(cubeBasePosition.x, cubeBasePosition.y + (nuevaAltura / 2), cubeBasePosition.z);

    }
}