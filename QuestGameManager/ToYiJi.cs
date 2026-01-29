using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ToYiJi : MonoBehaviour
{

    public AudioClip[] clips;

    int ifFirstYiJi = 1;     //是否触发过独白

    private void OnTriggerEnter(Collider other)
    {
        if(PlayerPrefs.HasKey("ifFirstYiJi"))
            ifFirstYiJi = PlayerPrefs.GetInt("ifFirstYiJi");
        if (other.tag == "Player" && ifFirstYiJi == 1)
        {
            PlayerPrefs.SetInt("ifFirstYiJi", 0);
            PlayerPrefs.Save();
            StartCoroutine(StartMonologue());
        }
    }

    private IEnumerator StartMonologue()
    {
        yield return new WaitForSeconds(0.5f);
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clips[0];
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "发生什么事了？";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();

        var newTask = new QuestManager.QuestTask  //把QuestData_SO类型数据转化为QuestTask类型数据，方便修改
        {
            questData = Instantiate(QuestManager.Instance.currentQuestData)
        };
        QuestManager.Instance.GetTask(newTask.questData).IsComplete = true;    //任务完成
        QuestUI.Instance.currentQuestUI.SetActive(false);

        yield return new WaitForSeconds(4f);
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clips[1];
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "何人闯入我的遗址？";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(4f);
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
    }
}
