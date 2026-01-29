using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestNameButton : MonoBehaviour       //任务名称按钮
{
    [Header("按钮文本")]
    public TextMeshProUGUI questNameText;
    [Header("任务数据")]
    public QuestData_SO currentQuest;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(UpdataQuestContent);
    }

    public void UpdataQuestContent()    //更新任务详情、要求UI
    {
        QuestUI.Instance.SetUpRequireList(currentQuest);
    }

    public void SetUpNameButton(QuestData_SO questData)  //更新按钮文本
    {
        currentQuest = questData;
        if (questData.isComplete)
            questNameText.text = questData.questName + "(已完成)";
        else
            questNameText.text = questData.questName;
    }
}
