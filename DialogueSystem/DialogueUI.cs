using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : Singleton<DialogueUI>   //对话控制器
{
    [Header("对话人物头像")]
    public Image icon;
    [Header("人物名称文本")]
    public TextMeshProUGUI npcName;
    [Header("对话文本")]
    public TextMeshProUGUI mainText;
    [Header("下一句按钮")]
    public Button nextButton;
    [Header("对话面板")]
    public GameObject dialoguePanel;
    [Header("对话数据")]
    public DialogueData_SO currentData;
    [Header("选项面板")]
    public RectTransform optionPanel;
    [Header("选项预制体")]
    public OptionUI optionPrefab;
    [Header("语音播放器")]
    public AudioSource audioSource;
    [Header("NPC动作")]
    public NPC_Animator[] npcAni;

    public float bgmPreviousVolume;  //BGM对话前音量
    public bool ifDialogueUI;        //对话UI是否显示

    int currentIndex = 0;            //当前播放的对话条序号
    bool ifChangePos = false;        //是否改变木匠和七宝楼老板位置
    bool ifDeleteNpc = false;        //是否隐藏木匠和七宝楼老板模型

    protected override void Awake()
    {
        base.Awake();
        nextButton.onClick.AddListener(ContinueDialogue);
    }

    public void ContinueDialogue()   //下一句按钮点击函数
    {
        if (currentIndex < currentData.dialoguePieces.Count)  //防止currentIndex越界，保证下一句话存在
            UpdateMainDialogue(currentData.dialoguePieces[currentIndex]);
        else
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
            dialoguePanel.gameObject.SetActive(false);                    //没有话了直接关闭对话UI

            GameManager.Instance.toolScripts.EnableCameraMovement();      //允许视角转动
            GameManager.Instance.toolScripts.DisableCursor();             //隐藏鼠标
            UIManager.Instance.bgmAudio.volume = bgmPreviousVolume;       //恢复BGM原先音量

            ifDialogueUI = false;                                         //对话UI隐藏
        }
    }

    public void UpdateDialogueData(DialogueData_SO data)   //传入对话数据
    {
        currentData = data;
        currentIndex = 0;

        bgmPreviousVolume = UIManager.Instance.bgmAudio.volume;         //控制BGM音量
    }

    public void UpdateMainDialogue(DialoguePiece piece)   //显示对话UI
    {

        GameManager.Instance.toolScripts.DisableCameraMovement();       //禁止视角转动
        GameManager.Instance.toolScripts.EnableCursor();                //显示鼠标

        if (UIManager.Instance.bgmAudio.volume > 0.5f)
            UIManager.Instance.bgmAudio.volume = 0.3f;

        dialoguePanel.SetActive(true);
        ifDialogueUI = true;        //对话UI显示
        currentIndex++;

        if (piece.image != null)    //有头像显示头像
        {
            icon.enabled = true;
            icon.sprite = piece.image;
        }
        else
            icon.enabled = false;

        npcName.text = piece.name;
        //if (piece.name != "")       //有名称显示名称 

        if(piece.audioClip != null) //对话含语音播放语音
        {
            if(audioSource.isPlaying)
                audioSource.Stop();
            audioSource.clip = piece.audioClip;
            audioSource.Play();
            if(piece.name != "" && piece.name != "杜玉")
            {
                switch (piece.name)      //根据名称调用动作     npcAni顺序需要严格对应
                {
                    case "衙役甲":
                        npcAni[0].TalkingAction1();
                        break;
                    case "衙役乙":
                        npcAni[1].TalkingAction1();
                        break;
                    case "澎湖巡检":
                        npcAni[2].TalkingAction1();
                        break;
                    case "马都督":
                        npcAni[3].TalkingAction1();
                        break;
                    case "老木匠":
                        npcAni[4].TalkingAction1();
                        break;
                    case "七宝楼老板":
                        npcAni[5].TalkingAction1();
                        break;
                    case "杨辉残魂":
                        npcAni[6].TalkingAction1();
                        break;
                }
            }
        }

        mainText.text = "";     //更新对话文本
        mainText.text = piece.text;

        if(piece.completeQuest)
        {
            var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
            {
                questData = Instantiate(QuestManager.Instance.currentQuestData)
            };

            for (int i = 0; i < newTask.questData.npcs.Length; i++)   //HUD指引消失，UIManager中的参数需要和switch严格对应
            {
                switch (newTask.questData.npcs[i])
                {
                    case "衙役甲":
                        UIManager.Instance.npcHUDs[0].SetActive(false);
                        break;
                    case "衙役乙":
                        UIManager.Instance.npcHUDs[1].SetActive(false);
                        break;
                    case "澎湖巡检":
                        UIManager.Instance.npcHUDs[2].SetActive(false);
                        break;
                    case "马都督":
                        UIManager.Instance.npcHUDs[3].SetActive(false);
                        break;
                    case "老木匠":
                        UIManager.Instance.npcHUDs[4].SetActive(false);
                        break;
                    case "七宝楼老板":
                        UIManager.Instance.npcHUDs[5].SetActive(false);
                        break;
                    case "杨辉残魂":
                        UIManager.Instance.npcHUDs[6].SetActive(true);
                        break;
                }
            }

            QuestManager.Instance.GetTask(newTask.questData).IsComplete = true;
            QuestUI.Instance.currentQuestUI.SetActive(false);
        }

        if (piece.transition)   //对话会使用到过渡场景
        {
            nextButton.interactable = false;
            if (currentIndex < currentData.dialoguePieces.Count)
                StartCoroutine(TalkTransition(currentData.dialoguePieces[currentIndex]));
            else                //若是对话最后一句
                StartCoroutine(EndTalkTrans());
        }

        if (piece.name == "马都督" && piece.posiiton)
            ifChangePos = true;

        if (piece.name == "杨辉" && piece.posiiton)      //杨辉消失
            StartCoroutine(UIManager.Instance.YangHuiPosAndMonologue());

        if (piece.options.Count == 0 && currentData.dialoguePieces.Count > 0)  //如果本条对话没有选项并且还有后续对话
        {
            if(!piece.transition)
                nextButton.interactable = true;
            nextButton.transform.GetChild(0).gameObject.SetActive(true);
            nextButton.gameObject.SetActive(true);  //显示下一句按钮
        }
        else
        //nextButton.gameObject.SetActive(false);
        {
            nextButton.interactable = false;
            nextButton.transform.GetChild(0).gameObject.SetActive(false);
        }

        CreateOptions(piece);    //生成选项
    }

    public void CreateOptions(DialoguePiece piece)   //生成对话选项
    {
        if (optionPanel.childCount > 0)     //先把已有的选项删除
            for (int i = 0; i < optionPanel.childCount; i++)
                Destroy(optionPanel.GetChild(i).gameObject);

        for (int i = 0; i < piece.options.Count; i++)    //生成新选项
        { 
            var option = Instantiate(optionPrefab, optionPanel);
            option.UpdataOption(piece, piece.options[i]);
        }
    }

    private IEnumerator TalkTransition(DialoguePiece piece)      //对话中过渡
    {
        StartCoroutine(UIManager.Instance.TalkCloudMove());
        yield return new WaitForSeconds(2.5f);
        mainText.text = piece.text;
        if (piece.audioClip != null) //对话含语音播放语音
        {
            if (audioSource.isPlaying)
                audioSource.Stop();
            audioSource.clip = piece.audioClip;
            audioSource.Play();
        }
        currentIndex++;
        nextButton.interactable = true;
    }
    private IEnumerator EndTalkTrans()       //结束对话时过渡
    {
        StartCoroutine(UIManager.Instance.TalkCloudMove());
        yield return new WaitForSeconds(2.5f);
        if(ifChangePos)      //对话完后改变木匠和七宝楼老板位置
        {
            UIManager.Instance.muJiang.localPosition = new Vector3(-372, 35.75f, 646.55f);
            UIManager.Instance.qiBaoLou.localPosition = new Vector3(-372, 35.75f, 651);
            ifChangePos = false;
        }
        dialoguePanel.gameObject.SetActive(false);                    //没有话了直接关闭对话UI
        ifDialogueUI = false;                                         //对话UI隐藏

        GameManager.Instance.toolScripts.EnableCameraMovement();      //允许视角转动
        GameManager.Instance.toolScripts.DisableCursor();             //隐藏鼠标

        UIManager.Instance.bgmAudio.volume = bgmPreviousVolume;       //恢复BGM原先音量
    }
}
