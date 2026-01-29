using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TransButton : MonoBehaviour   //传送按钮
{

    private Button button;
    private string currentAreaName;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Trans);
    }

    public void Trans()
    {
        StartCoroutine(transAndAnimation());
    }

    public IEnumerator transAndAnimation()
    {

        UIManager.Instance.lCloud.DOLocalMoveX(-85, 1.5f);
        UIManager.Instance.rCloud.DOLocalMoveX(169, 1.5f);
        yield return new WaitForSeconds(1.5f);

        currentAreaName = UIManager.Instance.panelAreaName.text;
        switch (currentAreaName)
        {
            case "禅心洞天":
                UIManager.Instance.transPosition.Trans1();
                break;
            case "鹊渚府":
                UIManager.Instance.transPosition.Trans2();
                break;
            case "碧落湾":
                UIManager.Instance.transPosition.Trans3();
                break;
            case "鹊渚城门":
                UIManager.Instance.transPosition.Trans4();
                break;
            case "云水洞窟":
                UIManager.Instance.transPosition.Trans5();
                break;
            case "鹊渚城":
                UIManager.Instance.transPosition.Trans6();
                break;
            case "青莲村":
                UIManager.Instance.transPosition.Trans7();
                break;
            case "四方石阵":
                UIManager.Instance.transPosition.Trans8();
                break;
        }

        UIManager.Instance.lCloud.DOLocalMoveX(-1494, 1.5f);
        UIManager.Instance.rCloud.DOLocalMoveX(1456, 1.5f);
        UIManager.Instance.openAndClose.mapPanel.SetActive(false);
        UIManager.Instance.areaInfoPanel.SetActive(false);
        UIManager.Instance.openAndClose.isOpen_m = false;

        GameManager.Instance.toolScripts.DisableCursor();       //隐藏鼠标
    }
}
