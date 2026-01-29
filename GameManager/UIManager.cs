using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class UIManager : Singleton<UIManager>   //控制UI效果
{
    [Header("EventSystem预制体")]
    public GameObject eventSystemPrefab;
    [Header("UI开关脚本")]
    public OpenAndClose openAndClose;
    [Header("位置按钮组件")]
    public TextMeshProUGUI panelAreaName;
    public TextMeshProUGUI panelAreaInfo;
    public GameObject areaInfoPanel;
    public DOTweenAnimation areaInfoAni;
    [Header("传送按钮组件")]
    public Transposition transPosition;
    public Transform lCloud;
    public Transform rCloud;
    [Header("人物独白")]
    public GameObject monologue;
    public AudioClip clip;
    public QuestData_SO quest;
    [Header("NPC模型")]
    public GameObject yangHui;
    public Transform muJiang;
    public Transform qiBaoLou;
    [Header("NPC HUD指引")]
    public GameObject[] npcHUDs;
    [Header("对话提示UI")]
    public GameObject dialogueTipUI;
    [Header("背景音乐")]
    public AudioSource bgmAudio;
    [HideInInspector]
    [Header("游戏UI是否显示")]
    public bool ifGameUI = false;

    private void Start()
    {
        Instantiate(eventSystemPrefab);
        StartCoroutine(StartStory());
    }

    private IEnumerator StartStory()         //开场独白
    {
        lCloud.DOMoveX(-1494, 0.5f);
        rCloud.DOMoveX(1456, 0.5f);
        yield return new WaitForSeconds(0.7f);
        monologue.GetComponent<Monologue>().enabled = true;
    }
    public IEnumerator YangHuiPosAndMonologue()    //改变杨辉位置并独白
    {
        yield return new WaitForSeconds(10f);
        yangHui.transform.DOMoveY(520, 10f);
        yield return new WaitForSeconds(5f);
        monologue.GetComponent<AudioSource>().clip = clip;
        monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "我不会辜负前辈你的心愿的，我一定会将你守护一生的数学传承下去，让数学的光辉照耀华夏大地";
        monologue.GetComponent<AudioSource>().Play();
        
        var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
        {
            questData = Instantiate(quest)
        };
        if (!QuestManager.Instance.HaveQuest(newTask.questData))  //若此任务未被接受，不在任务列表中
        {
            QuestManager.Instance.tasks.Add(newTask);  //此任务还没被接受，接受并加入到任务列表中
            QuestManager.Instance.GetTask(newTask.questData).IsStarted = true;  //将此任务标记为已接受(任务开始进行)
            QuestManager.Instance.currentQuestData = newTask.questData;
            QuestUI.Instance.currentQuestUI.SetActive(true);     //显示当前任务UI
            QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = newTask.questData.goal;
        }
    }
    public IEnumerator TalkCloudMove()       //对话中过渡
    {
        yield return new WaitForSeconds(1);
        lCloud.DOLocalMoveX(0, 0.5f);
        rCloud.DOLocalMoveX(0, 0.5f);
        yield return new WaitForSeconds(1.5f);
        lCloud.DOLocalMoveX(-1494, 0.5f);
        rCloud.DOLocalMoveX(1456, 0.5f);
    }
    public void TransCloudMove()             //传送过渡
    {
        lCloud.DOLocalMoveX(0, 0.5f);
        rCloud.DOLocalMoveX(0, 0.5f);
    }
}
