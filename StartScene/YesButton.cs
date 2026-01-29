using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class YesButton : MonoBehaviour   //确认开始新游戏
{

    public Button button;
    public GameObject tipPanel;
    public GameObject ani;
    public Transform lCloud;
    public Transform rCloud;

    private void Start()
    {
        button.onClick.AddListener(startNewGame);
    }

    public void startNewGame()
    {
        StartCoroutine(startGame());
    }

    private IEnumerator startGame()
    {
        tipPanel.SetActive(false);
        lCloud.DOLocalMoveX(0, 1.5f);
        rCloud.DOLocalMoveX(0, 1.5f);
        yield return new WaitForSeconds(1.5f);
        ani.SetActive(true);
        PlayerPrefs.DeleteAll();   //删除旧游戏数据
        yield return new WaitForSeconds(2f);
        AsyncOperation opera = SceneManager.LoadSceneAsync("MainMap"); 
    }
}
