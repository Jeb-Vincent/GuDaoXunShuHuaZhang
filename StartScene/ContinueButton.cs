using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class ContinueButton : MonoBehaviour
{
    public Button button;
    public Transform lCloud;
    public Transform rCloud;
    public GameObject ani;
    void Start()
    {
        button.onClick.AddListener(ContinueOldGame);
    }

    public void ContinueOldGame()
    {
        StartCoroutine(ContinueGame());
    }

    private IEnumerator ContinueGame()
    {
        lCloud.DOLocalMoveX(0, 1.5f);
        rCloud.DOLocalMoveX(0, 1.5f);
        yield return new WaitForSeconds(2f);
        ani.SetActive(true);
        AsyncOperation opera = SceneManager.LoadSceneAsync("MainMap");
    }
}
