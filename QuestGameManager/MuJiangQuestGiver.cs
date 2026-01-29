using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DialogueController))]   //确保挂载的物体有DialogueController脚本
public class MuJiangQuestGiver : MonoBehaviour   //根据任务不同状态，提供不同对话
{
    DialogueController controller;
    QuestData_SO currentQuest;

    [Header("对话数据")]
    public DialogueData_SO startDialogue;
    public DialogueData_SO completeDialogue;

    private void Awake()
    {
        controller = GetComponent<DialogueController>();
    }
    private void Start()
    {
        controller.currentData = startDialogue;  //确保与NPC第一次对话时是 开始时对话
    }

    private void Update()   //时刻检测任务状态，提供不同对话数据
    {
        if (LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.SunMao))   //已完成
            controller.currentData = completeDialogue;
    }
}
