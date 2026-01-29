using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class ToStartScene : MonoBehaviour   //返回主界面
{
    public void toStartScene()
    {
        StartCoroutine(toStart());
    }
    private IEnumerator toStart()
    {
        UIManager.Instance.lCloud.DOLocalMoveX(-85, 1.5f);
        UIManager.Instance.rCloud.DOLocalMoveX(169, 1.5f);
        SaveLoadManager.Instance.SavePlayerPos();
        QuestManager.Instance.SaveQuest();
        yield return new WaitForSeconds(1.5f);
        AsyncOperation opera = SceneManager.LoadSceneAsync(0);
    }
}
