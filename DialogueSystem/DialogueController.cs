using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueController : MonoBehaviour    //碰撞触发对话
{
    [Header("对话数据")]
    public DialogueData_SO currentData;

    private bool canTalk = false;    //现在是否可以对话

    private void OnTriggerEnter(Collider other)     //角色进入触发器
    {
        if (other.CompareTag("Player") && currentData != null)
            canTalk = true;
        UIManager.Instance.dialogueTipUI.SetActive(true);
    }

    private void OnTriggerExit(Collider other)      //角色离开触发器
    {
        if (other.CompareTag("Player"))
        {
            if (DialogueUI.Instance.audioSource.isPlaying)
                DialogueUI.Instance.audioSource.Stop();
            DialogueUI.Instance.dialoguePanel.gameObject.SetActive(false);  //关闭对话UI
            GameManager.Instance.toolScripts.EnableCameraMovement();        //允许视角转动
            canTalk = false; 
        }
        UIManager.Instance.dialogueTipUI.SetActive(false);
        DialogueUI.Instance.ifDialogueUI = false;                           //对话UI隐藏
        
        if(!UIManager.Instance.ifGameUI)
            GameManager.Instance.toolScripts.DisableCursor();               //鼠标隐藏
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
            if (Input.GetKeyDown(KeyCode.E) && canTalk && !DialogueUI.Instance.ifDialogueUI)    //按E对话
            {
                OpenDialogue();
                UIManager.Instance.dialogueTipUI.SetActive(false);
            }
    }

    public void OpenDialogue()    //传入NPC身上挂载的对话数据
    {
        DialogueUI.Instance.UpdateDialogueData(currentData);  //传入对话数据
        DialogueUI.Instance.UpdateMainDialogue(currentData.dialoguePieces[0]);  //从对话数据第一条对话开始
    }
}
