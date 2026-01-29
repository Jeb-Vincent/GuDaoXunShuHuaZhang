using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EndMonologue : MonoBehaviour       //结尾人物独白
{

    public AudioClip[] clips;
    public GameObject uiPanel;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            StartCoroutine(EndMono());
    }

    private IEnumerator EndMono()
    {
        Instantiate(uiPanel);
        yield return new WaitForSeconds(1f);
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clips[0];
        UIManager.Instance.monologue.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "这就是，华夏千年来的数学瑰宝";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(5f);
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clips[1];
        UIManager.Instance.monologue.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "传承，一直不曾断送";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(5f);
        UIManager.Instance.monologue.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";
    }
}
