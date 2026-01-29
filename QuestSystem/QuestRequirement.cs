using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestRequirement : MonoBehaviour    //任务要求UI
{
    private TextMeshProUGUI requireName;
    private TextMeshProUGUI progressNumber;

    private void Awake()
    {
        requireName = GetComponent<TextMeshProUGUI>();
        progressNumber = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
    }

    public void SetUpRequirement(string name, int amount, int currentAmount)   //更新任务需求数量文本
    {
        requireName.text = name;
        progressNumber.text = currentAmount.ToString() + "/" + amount.ToString();
    }

    public void SetUpRequirement(string name, bool isFinished)   //重写函数，判断任务是否完成
    {
        if(isFinished)   //任务已完成，更新UI
        {
            requireName.text = name;
            progressNumber.text = "已完成";
            requireName.color = Color.gray;
            progressNumber.color = Color.gray;
        }
    }
}
