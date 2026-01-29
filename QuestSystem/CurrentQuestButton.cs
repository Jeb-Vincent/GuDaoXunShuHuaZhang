using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CurrentQuestButton : MonoBehaviour
{

    public Button button;

    void Start()
    {
        button.onClick.AddListener(OpenCloseUI);
    }

    public void OpenCloseUI()
    {
        QuestUI.Instance.questContentText.text = "";
        QuestUI.Instance.questGoalText.text = "";
        QuestUI.Instance.SetUpQuestList();  //清空任务面板原有UI
        QuestUI.Instance.SetUpRequireList(QuestManager.Instance.currentQuestData);  //任务面板加载当前任务详情
        UIManager.Instance.openAndClose.isOpen_q = !UIManager.Instance.openAndClose.isOpen_q;
        UIManager.Instance.openAndClose.questPanel.SetActive(UIManager.Instance.openAndClose.isOpen_q);
    }
}
