using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DeleteNPC : MonoBehaviour      //与马都督对话完后隐藏老木匠和七宝楼老板模型
{

    void Start()
    {
        StartCoroutine(DeleteNPCAndTrans());
    }

    public IEnumerator DeleteNPCAndTrans()
    {
        UIManager.Instance.lCloud.DOLocalMoveX(0, 1f);
        UIManager.Instance.rCloud.DOLocalMoveX(0, 1f);
        yield return new WaitForSeconds(1f);
        UIManager.Instance.muJiang.gameObject.SetActive(false);
        UIManager.Instance.qiBaoLou.gameObject.SetActive(false);

        UIManager.Instance.lCloud.DOLocalMoveX(-1494, 1f);
        UIManager.Instance.rCloud.DOLocalMoveX(1456, 1f);
    }
}
