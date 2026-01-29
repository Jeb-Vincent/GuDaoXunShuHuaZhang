using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToShiZhen : MonoBehaviour     //石阵剧情控制
{

    public QuestData_SO quest;
    public AudioClip clip;                 //人物独白语音

    private int ifFirstLuoShu = 1;               //是否第一次独白
    private int ifEndLuoShu = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (PlayerPrefs.HasKey("ifFirstLuoShu"))
            ifFirstLuoShu = PlayerPrefs.GetInt("ifFirstLuoShu");
        if (other.tag == "Player" && ifFirstLuoShu == 1)
        {
            PlayerPrefs.SetInt("ifFirstLuoShu", 0);
            PlayerPrefs.Save();
            StartCoroutine(StartMonologue());
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            if (PlayerPrefs.HasKey("ifEndLuoShu"))
                ifEndLuoShu = PlayerPrefs.GetInt("ifEndLuoShu");
            if (LevelManger.Instance.CheckThisGameIsFinished(LevelManger.Games.LuoShu) && ifEndLuoShu == 1)
            {
                PlayerPrefs.SetInt("ifEndLuoShu", 0);
                PlayerPrefs.Save();
                StartCoroutine(EndMonologue());
            }
        }
    }

    private IEnumerator StartMonologue()
    {
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clip;
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "这些石阵似乎与洛书上的排列有些类似";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(6f);
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";

    }
    private IEnumerator EndMonologue()
    {
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "终于排列好了";

        var newTask1 = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
        {
            questData = Instantiate(QuestManager.Instance.currentQuestData)
        };
        QuestManager.Instance.GetTask(newTask1.questData).IsComplete = true;    //任务完成
        QuestUI.Instance.currentQuestUI.SetActive(false);

        yield return new WaitForSeconds(3f);
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";

        var newTask2 = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
        {
            questData = Instantiate(quest)
        };
        if (!QuestManager.Instance.HaveQuest(newTask2.questData))  //若此任务未被接受，不在任务列表中
        {
            QuestManager.Instance.tasks.Add(newTask2);  //此任务还没被接受，接受并加入到任务列表中
            QuestManager.Instance.GetTask(newTask2.questData).IsStarted = true;  //将此任务标记为已接受(任务开始进行)

            QuestManager.Instance.currentQuestData = newTask2.questData;
            QuestUI.Instance.currentQuestUI.SetActive(true);     //显示当前任务UI
            QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = newTask2.questData.goal;   
        }
    }
}
