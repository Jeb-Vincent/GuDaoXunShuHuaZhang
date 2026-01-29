using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DialogueController))]   //确保挂载的物体有DialogueController脚本
public class DuDuQuestGiver : MonoBehaviour   //根据任务不同状态，提供不同对话
{
    DialogueController controller;
    QuestData_SO currentQuest;

    [Header("对话数据")]
    public DialogueData_SO startDialogue;
    public DialogueData_SO progressDialogue;
    public DialogueData_SO completeDialogue;

    #region 获取任务状态
    public bool IsStarted
    {
        get
        {
            if (QuestManager.Instance.HaveQuest(currentQuest))
                return QuestManager.Instance.GetTask(currentQuest).IsStarted;
            else
                return false;
        }
    }
    public bool IsComplete
    {
        get
        {
            if (QuestManager.Instance.HaveQuest(currentQuest))
                return QuestManager.Instance.GetTask(currentQuest).IsComplete;
            else
                return false;
        }
    }
    public bool IsFinished
    {
        get
        {
            if (QuestManager.Instance.HaveQuest(currentQuest))
                return QuestManager.Instance.GetTask(currentQuest).IsFinished;
            else
                return false;
        }
    }
    #endregion

    private void Awake()
    {
        controller = GetComponent<DialogueController>();
    }
    private void Start()
    {
        controller.currentData = startDialogue;            //确保与NPC第一次对话时是 开始时对话
        currentQuest = controller.currentData.GetQuest();  //拿到对话中的任务数据
    }

    private void Update()   //时刻检测任务状态，提供不同对话数据
    {
        if (IsStarted)         //此时任务已接受
        {
            if (LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.SunMao)
            && LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.SuanPan))   //已完成
                controller.currentData = completeDialogue;
            else              //未完成
                controller.currentData = progressDialogue;
        }
    }
}
