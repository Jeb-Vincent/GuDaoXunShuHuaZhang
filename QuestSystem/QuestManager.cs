using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class QuestManager : Singleton<QuestManager>    //任务管理器
{
    [System.Serializable]
    public class QuestTask  //任务列表中的任务数据(可修改的副本)
    {
        public QuestData_SO questData;
        
        public bool IsStarted { get { return questData.isStarted; } set { questData.isStarted = value; } }
        public bool IsComplete { get { return questData.isComplete; } set { questData.isComplete = value; } }
        public bool IsFinished { get { return questData.isFinished; } set { questData.isFinished = value; } }
    }

    public List<QuestTask> tasks = new List<QuestTask>();    //任务列表，保存人物接受的任务
    public QuestData_SO currentQuestData;

    public void SaveQuest()    //保存任务数据
    {
        PlayerPrefs.SetInt("QuestCount", tasks.Count);
        for (int i = 0; i < tasks.Count; i++)
            SaveLoadManager.Instance.Save(tasks[i].questData, "task" + i);
    }
    public void LoadQuest()   //读取任务数据
    {
        var questCount = PlayerPrefs.GetInt("QuestCount");
        for (int i = 0; i < questCount; i++)
        {
            var newQuest = ScriptableObject.CreateInstance<QuestData_SO>();
            SaveLoadManager.Instance.Load(newQuest, "task" + i);
            tasks.Add(new QuestTask { questData = newQuest });
        }
    }

    public bool HaveQuest(QuestData_SO data)    //检查任务列表中是否含有 data 这个任务
    {
        if (data != null)
            return tasks.Any(q => q.questData.questName == data.questName);
        else
            return false;
    }

    public QuestTask GetTask(QuestData_SO data)  //查找指定任务
    {
        return tasks.Find(q => q.questData.questName == data.questName);
    }
}
