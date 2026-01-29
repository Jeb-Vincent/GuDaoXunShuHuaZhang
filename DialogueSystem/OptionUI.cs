using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionUI : MonoBehaviour    //对话选项
{
    [Header("按钮文本")]
    public TextMeshProUGUI optionText;

    private DialoguePiece currentPiece;
    private Button thisButton;
    private string nextPieceID;
    private bool takeQuest;
    private bool deleteNPC;

    private void Awake()
    {
        thisButton = GetComponent<Button>();
        thisButton.onClick.AddListener(OnOptionClicked);
    }

    public void UpdataOption(DialoguePiece piece, DialogueOption option)   //更新选项信息
    {
        currentPiece = piece;
        optionText.text = option.text;
        nextPieceID = option.targetID;
        takeQuest = option.takeQuest;
        deleteNPC = option.ifDeleteNPC;
    }

    public void OnOptionClicked()     //对话选项点击函数
    {
        if(currentPiece.quest != null)     //当前对话有任务
        {
            var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
            {
                questData = Instantiate(currentPiece.quest)
            };
            if (takeQuest)  //如果这个按钮接受任务
            {
                QuestManager.Instance.tasks.Add(newTask);  //此任务还没被接受，接受并加入到任务列表中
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

                QuestManager.Instance.currentQuestData = currentPiece.quest;
                QuestUI.Instance.currentQuestUI.SetActive(true);     //显示当前任务UI
                QuestUI.Instance.currentQuestUI.transform.GetChild(1).transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = newTask.questData.goal; 
            }
        }

        if (nextPieceID == "")  //如果选项无后续对话
        {
            if (DialogueUI.Instance.audioSource.isPlaying)   //若正在播放语音，则停止播放
                DialogueUI.Instance.audioSource.Stop();

            if (deleteNPC)                                    //隐藏木匠和七宝楼老板模型
                GameManager.Instance.gameObject.GetComponent<DeleteNPC>().enabled = true;

            DialogueUI.Instance.dialoguePanel.gameObject.SetActive(false);

            UIManager.Instance.bgmAudio.volume = DialogueUI.Instance.bgmPreviousVolume;       //恢复BGM原先音量

            GameManager.Instance.toolScripts.EnableCameraMovement();    //允许视角转动
            GameManager.Instance.toolScripts.DisableCursor();           //鼠标隐藏

            if (currentPiece.startGame)                      //若开始任务游戏
            {
                Instantiate(currentPiece.gameUI);
                UIManager.Instance.ifGameUI = true;
                GameManager.Instance.toolScripts.EnableCursor();
            }

            DialogueUI.Instance.ifDialogueUI = false;                   //对话UI隐藏
            return;
        }
        else
            DialogueUI.Instance.UpdateMainDialogue(DialogueUI.Instance.currentData.dialogueIndex[nextPieceID]); //选项后续对话
    }

}
