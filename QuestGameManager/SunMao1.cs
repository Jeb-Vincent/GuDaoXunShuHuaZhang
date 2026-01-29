using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SunMao1 : MonoBehaviour
{

    public void LoadSunMao1()
    {
        StartCoroutine(LoadGame());
    }

    private IEnumerator LoadGame()
    {
        UIManager.Instance.TransCloudMove();
        yield return new WaitForSeconds(3f);
        SaveLoadManager.Instance.SavePlayerPos();
        QuestManager.Instance.SaveQuest();
        AsyncOperation opera = SceneManager.LoadSceneAsync("NewSunMao 1");
    }
}
