using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class OpenAndClose : MonoBehaviour   //控制所有UI的开关
{
    [Header("设置")]
    public GameObject settingsPanel;
    private bool isOpen_s;
    [Header("任务")]
    public GameObject questPanel;
    [HideInInspector]
    public bool isOpen_q;
    [Header("大地图")]
    public GameObject mapPanel;
    [HideInInspector]
    public bool isOpen_m;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))  //设置
        {
            isOpen_s = !isOpen_s;
            if (isOpen_s)
                GameManager.Instance.toolScripts.EnableCursor();
            else
                GameManager.Instance.toolScripts.DisableCursor();
            settingsPanel.SetActive(isOpen_s);
        }
        if(Input.GetKeyDown(KeyCode.P))  //任务
        {
            isOpen_q = !isOpen_q;
            if (isOpen_q)
                GameManager.Instance.toolScripts.EnableCursor();
            else
                GameManager.Instance.toolScripts.DisableCursor();
            questPanel.SetActive(isOpen_q);

            QuestUI.Instance.questContentText.text = "";
            QuestUI.Instance.questGoalText.text = "";
            QuestUI.Instance.SetUpQuestList();  //清空任务面板原有UI
        }
        if(Input.GetKeyDown(KeyCode.M))   //大地图
        {
            isOpen_m = !isOpen_m;
            if (!isOpen_m)
                UIManager.Instance.areaInfoPanel.SetActive(false);
            UIManager.Instance.panelAreaName.text = "";
            UIManager.Instance.panelAreaInfo.text = "";
            
            if (isOpen_m)
                GameManager.Instance.toolScripts.EnableCursor();
            else
                GameManager.Instance.toolScripts.DisableCursor();
            mapPanel.SetActive(isOpen_m);
        }
    }
}
