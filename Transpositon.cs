using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Transposition : MonoBehaviour
{
    public GameObject horse;
    public CapsuleCollider playerScript;
    public Transform transEnd1;
    public Transform transEnd2;
    public Transform transEnd3;
    public Transform transEnd4;
    public Transform transEnd5;
    public Transform transEnd6;
    public Transform transEnd7;
    public Transform transEnd8;


    // Start is called before the first frame update
    void Start()
    {
        UIManager.Instance.lCloud.DOLocalMoveX(-1494, 1.5f);
        UIManager.Instance.rCloud.DOLocalMoveX(1456, 1.5f);
    }


    public void Trans1()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd1.position;
        horse.transform.position = transEnd1.position +new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans2()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd2.position;
        horse.transform.position = transEnd2.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans3()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd3.position;
        horse.transform.position = transEnd3.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans4()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd4.position;
        horse.transform.position = transEnd4.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans5()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd5.position;
        horse.transform.position = transEnd5.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans6()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd6.position;
        horse.transform.position = transEnd6.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans7()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd7.position;
        horse.transform.position = transEnd7.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
    public void Trans8()
    {
        playerScript.enabled = false;
        gameObject.transform.position = transEnd8.position;
        horse.transform.position = transEnd8.position + new Vector3(1, 0, 0);
        playerScript.enabled = true;
    }
}

