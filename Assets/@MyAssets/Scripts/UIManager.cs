using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject InfoPanel;
    public GameObject content;
    public Vector2 maxDimension, minDimension;
    public Sprite minImage, maxImage;
    public Button MinMaxButton;

    private bool isInfoMax = true;

    public TMP_InputField WaterDemandInput;
    public void MinMaxInfoPanel()
    {
        if (isInfoMax)
        {
            MinimizeUI();
        }
        else
        {
            MaximizeUI();
        }
    }
    private void MinimizeUI()
    {
        isInfoMax = false;
        MinMaxButton.image.sprite = maxImage;
        content.SetActive(false);
        InfoPanel.GetComponent<RectTransform>().sizeDelta = minDimension;
        InfoPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(minDimension.x / 2, -(minDimension.y / 2));
    }

    private void MaximizeUI()
    {
        isInfoMax = true;
        MinMaxButton.image.sprite = minImage;
        content.SetActive(true);
        InfoPanel.GetComponent<RectTransform>().sizeDelta = maxDimension;
        InfoPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(maxDimension.x / 2, -(maxDimension.y / 2));
    }

    void Start()
    {
        WaterDemandInput.onEndEdit.AddListener(HandleEndEdit);
    }
    public WatertankSimulation waterSim;
    void HandleEndEdit(string text)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            waterSim.SetWaterDemand(WaterDemandInput);
        }
    }
}
