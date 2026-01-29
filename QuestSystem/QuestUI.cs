using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUI : Singleton<QuestUI>       //任务面板UI
{

    [Header("任务按钮")]
    public RectTransform questListTransform;
    public QuestNameButton questNameButton;
    [Header("任务详情")]
    public TextMeshProUGUI questContentText;
    [Header("任务要求")]
    public TextMeshProUGUI questGoalText;
    [Header("当前任务UI")]
    public GameObject currentQuestUI;

    public void SetUpQuestList()   //更新任务列表UI
    {
        //清空原有任务UI
        foreach (Transform item in questListTransform)
            Destroy(item.gameObject);
        
        //更新任务UI
        foreach(var task in QuestManager.Instance.tasks)
        {
            var newTask = Instantiate(questNameButton, questListTransform);
            newTask.SetUpNameButton(task.questData);
        }    
    }

    public void SetUpRequireList(QuestData_SO questData)   //更新任务要求UI
    {
        questContentText.text = questData.description;     //更新任务详情文本
        questGoalText.text = questData.goal;               //更新任务要求文本
    }

    
}
