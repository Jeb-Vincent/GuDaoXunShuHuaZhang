using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : Singleton<GameManager>     //控制保存游戏中人物属性
{
    [Header("人物模型")]
    public GameObject playerModel;                    //人物模型
    [Header("视角控制脚本")]
    public ToolsScripts toolScripts;
    [Header("洛书石阵")]
    public GameObject luoShu;
    [Header("藏书阁任务")]
    public QuestData_SO questData;

    private int ifFirstCangShuGe = 1;                 //是否第一次接受藏书阁任务,防止多次接受任务

    private void Start()
    {
        //加载保存的数据
        SaveLoadManager.Instance.LoadPlayerPos();
        QuestManager.Instance.LoadQuest();

        //防止完成洛书后返回主场景重复触发独白
        if (LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.LuoShu))
            luoShu.GetComponent<ToShiZhen>().enabled = false;

        //恢复当前任务栏和HUD显示
        for(int i = 0; i < QuestManager.Instance.tasks.Count; i++)   
            if(QuestManager.Instance.tasks[i].IsStarted && !QuestManager.Instance.tasks[i].IsComplete)
            {
                QuestManager.Instance.currentQuestData = QuestManager.Instance.tasks[i].questData;
                QuestUI.Instance.currentQuestUI.SetActive(true);     //显示当前任务UI
                QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QuestManager.Instance.tasks[i].questData.goal;
                for (int j = 0; j < QuestManager.Instance.currentQuestData.npcs.Length; j++)   //HUD指引出现，UIManager中的参数需要和switch严格对应
                {
                    switch (QuestManager.Instance.currentQuestData.npcs[j])
                    {
                        case "衙役甲":
                            UIManager.Instance.npcHUDs[0].SetActive(true);
                            break;
                        case "衙役乙":
                            UIManager.Instance.npcHUDs[1].SetActive(true);
                            break;
                        case "澎湖巡检":
                            UIManager.Instance.npcHUDs[2].SetActive(true);
                            break;
                        case "马都督":
                            UIManager.Instance.npcHUDs[3].SetActive(true);
                            break;
                        case "老木匠":
                            UIManager.Instance.npcHUDs[4].SetActive(true);
                            break;
                        case "七宝楼老板":
                            UIManager.Instance.npcHUDs[5].SetActive(true);
                            break;
                        case "杨辉残魂":
                            UIManager.Instance.npcHUDs[6].SetActive(true);
                            break;
                    }
                }
            }
    }

    private void Update()
    {

        if (PlayerPrefs.HasKey("ifFirstCangShuGe"))
            ifFirstCangShuGe = PlayerPrefs.GetInt("ifFirstCangShuGe");

        if (LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.YiWeiTanSuo) && ifFirstCangShuGe == 1)    //完成异位坍缩并接受藏书阁任务
        {
            PlayerPrefs.SetInt("ifFirstCangShuGe", 0);
            PlayerPrefs.Save();

            var YiWeiTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
            {
                questData = Instantiate(QuestManager.Instance.currentQuestData)
            };
            QuestManager.Instance.GetTask(YiWeiTask.questData).IsComplete = true;    //任务完成
            QuestUI.Instance.currentQuestUI.SetActive(false);

            var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
            {
                questData = Instantiate(questData)
            };
            QuestManager.Instance.tasks.Add(newTask);  //此任务还没被接受，接受并加入到任务列表中
            QuestManager.Instance.GetTask(newTask.questData).IsStarted = true;  //将此任务标记为已接受(任务开始进行)

            QuestManager.Instance.currentQuestData = questData;
            QuestUI.Instance.currentQuestUI.SetActive(true);     //显示当前任务UI
            QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = newTask.questData.goal;
        }
    }
}

