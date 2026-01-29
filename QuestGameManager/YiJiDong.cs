using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class YiJiDong : MonoBehaviour   //遗迹洞前独白
{

    public AudioClip clip;
    private int ifFirstYiJiDong = 1;            //独白是否触发过

    private void OnTriggerEnter(Collider other)
    {
        if (PlayerPrefs.HasKey("ifFirstYiJiDong"))
            ifFirstYiJiDong = PlayerPrefs.GetInt("ifFirstYiJiDong");
        if (other.tag == "Player" && ifFirstYiJiDong == 1)
        {
            PlayerPrefs.SetInt("ifFirstYiJiDong", 0);
            PlayerPrefs.Save();
            StartCoroutine(StartMonologue());
        }
    }

    private IEnumerator StartMonologue()
    {
        yield return new WaitForSeconds(0.5f);
        UIManager.Instance.monologue.GetComponent<AudioSource>().clip = clip;
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "这遗迹石板门怎么打不开，这上面好像有一些机关";
        UIManager.Instance.monologue.GetComponent<AudioSource>().Play();
        yield return new WaitForSeconds(5f);
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "到别处看看，说不定<color=red>机关</color>就在附近(寻找机关)";
        yield return new WaitForSeconds(5f);
        UIManager.Instance.monologue.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
    }
}
