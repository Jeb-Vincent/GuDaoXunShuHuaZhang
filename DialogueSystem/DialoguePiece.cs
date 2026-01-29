using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class DialoguePiece     //对话信息， 保存每条对话的各种数据
{
    [Header("对话ID")]
    public string ID;
    [Header("对话角色名称")]
    public string name;
    [Header("对话人物头像")]
    public Sprite image;
    [Header("对话内容")]
    [TextArea]
    public string text;
    [Header("对话语音")]
    public AudioClip audioClip;
    [Header("是否改变NPC位置")]
    public bool posiiton;
    [Header("是否UI过渡")]
    public bool transition;
    [Header("是否开始游戏")]
    public bool startGame;
    [Header("游戏UI")]
    public GameObject gameUI;
    [Header("是否完成当前任务")]
    public bool completeQuest;
    [Header("任务数据")]
    public QuestData_SO quest;

    [Header("对话选项列表")]
    public List<DialogueOption> options = new List<DialogueOption>();
}
