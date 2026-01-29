using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AreaButton : MonoBehaviour    //地点按钮
{

    [Header("数据")]
    public string areaName;
    [TextArea]
    public string areaInfo;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(SetUpAreaInfo);
    }

    public void SetUpAreaInfo()
    {
        UIManager.Instance.panelAreaName.text = areaName;
        UIManager.Instance.panelAreaInfo.text = areaInfo;
        UIManager.Instance.areaInfoPanel.SetActive(true);
        UIManager.Instance.areaInfoAni.DOPlay();
    }
}
