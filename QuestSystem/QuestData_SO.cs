using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "New Quest", menuName = "Quest/Quest Data")]
public class QuestData_SO : ScriptableObject     //任务数据
{

    [Header("任务名称")]
    public string questName;
    [Header("任务描述")]
    [TextArea]
    public string description;
    [Header("任务地点")]
    public string goal;
    [Header("所需HUD指引NPC名称")]
    public string[] npcs;
    [Header("任务状态")]
    public bool isStarted;
    public bool isComplete;
    public bool isFinished;

    public void CheckQuestPrgress()   //检查任务是否完成
    {
        if (isComplete)
        {
            /*
             * 
             *  任务提示面板任务消失
             * 
             */
            Debug.Log("任务已完成");
        }
    }
}
