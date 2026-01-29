using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitGame : MonoBehaviour   //退出游戏并保存数据
{

    public void ExitAndSave()
    {
        SaveData();
        Exit();
    }
    public void SaveData()
    { 
        SaveLoadManager.Instance.SavePlayerPos();
        QuestManager.Instance.SaveQuest();
    }
    public void Exit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
