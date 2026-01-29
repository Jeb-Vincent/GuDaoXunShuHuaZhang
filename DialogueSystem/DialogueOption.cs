using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueOption    //对话选项信息，  保存选项数据
{
    [Header("选项文本内容")]
    public string text;
    [Header("选项指向对话ID")]
    public string targetID;
    [Header("选项是否接受任务")]
    public bool takeQuest;
    [Header("是否隐藏NPC模型")]
    public bool ifDeleteNPC;
}
