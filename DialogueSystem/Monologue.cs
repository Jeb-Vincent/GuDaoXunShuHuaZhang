using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Monologue : MonoBehaviour    //人物独白
{

    public TextMeshProUGUI text;
    private AudioSource audioSource;
    private string[] words;
    public AudioClip[] clips;
    public QuestData_SO startQuest;
    public GameObject gameTipUI;
    private int current = 0;

    private void Start()
    {
        words = new string[3];
        words[0] = " 入春才七日，离家已三年。没想我还有能重回这片土地的一天。";
        words[1] = "据<color=#00FFFF>王先生</color>的信来看，如今的华夏数学典籍流失，数学知识十不存一。" +
            "为了师傅，更是为了算学一道，我要尽快寻找遗失的书记，复兴算学。";
        words[2] = "王先生说<color=red>望海楼</color>的<color=#00FFFF>澎湖巡检</color>可以帮助我。";
        audioSource = GetComponent<AudioSource>();
        if(!PlayerPrefs.HasKey("Monologue"))
            PlayMonologue();
    }

    private void Update()
    {
        if (!PlayerPrefs.HasKey("Monologue"))
        {
            if (!audioSource.isPlaying)
            {
                current++;
                if (current < words.Length)
                {
                    text.text = words[current];
                    audioSource.clip = clips[current];
                    audioSource.Play();
                }
                else
                {
                    text.text = "";
                    var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
                    {
                        questData = Instantiate(startQuest)
                    };
                    if (!QuestManager.Instance.HaveQuest(newTask.questData))  //若此任务未被接受
                    {
                        QuestManager.Instance.tasks.Add(newTask);  //接受并加入到任务列表中
                        QuestManager.Instance.GetTask(newTask.questData).IsStarted = true;  //将此任务标记为已接受(任务开始进行)

                        for (int i = 0; i < newTask.questData.npcs.Length; i++)   //HUD指引出现，UIManager中的参数需要和switch严格对应
                        {
                            switch (newTask.questData.npcs[i])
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

                        QuestManager.Instance.currentQuestData = startQuest;
                        QuestUI.Instance.currentQuestUI.SetActive(true);       //显示当前任务UI
                        QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = newTask.questData.goal;        
                    }
                    PlayerPrefs.SetInt("Monologue", 1);                        //独白已完成，再次返回场景不会再触发独白
                    PlayerPrefs.Save();
                    Instantiate(gameTipUI);
                    GameManager.Instance.toolScripts.EnableCursor();           //鼠标显示
                    this.gameObject.GetComponent<Monologue>().enabled = false;
                }
            }
        }     
    }

    private void PlayMonologue()       //开始独白
    {
        text.text = words[current];
        audioSource.clip = clips[current];
        audioSource.Play();
    }
}