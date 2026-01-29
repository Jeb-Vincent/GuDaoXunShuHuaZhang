using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class SaveLoadManager : Singleton<SaveLoadManager>    //保存和加载游戏数据
{
    [SerializeField]
    class SaveData
    {
        public Vector3 playerPostion;
        public bool npcActive;
        public Vector3 muJiangPosition;
        public Vector3 qiBaoLouLaoBanPostion;
        public Vector3 stoneDoorPosition;
        public Vector3 zwsStonePosition;
    }
    public Vector3 Position => transform.position;
    public GameObject mujiang;
    public GameObject qiBaoLouLaoBan;
    public GameObject stoneDoor;
    public GameObject zwsStone;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
    }
    public void Save(System.Object data, string key)      //保存
    {
        var jsonData = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(key, jsonData);
        PlayerPrefs.Save();
    }
    public void Load(System.Object data, string key)      //加载
    {
        if (PlayerPrefs.HasKey(key))
            JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(key), data);
    }

    #region  保存人物位置
    public void SavePlayerPos()
    {
        Save();
    }
    public void LoadPlayerPos()
    {
        Load();
    }
    #endregion
    #region Save and Load

    public void Save()
    {
        Debug.Log("保存");
        SaveByPlayerPrefs();
    }

    public void Load()
    {
        LoadFromPlayerPrefs();
    }

    #endregion

    #region PlayerPrefs
    void SaveByPlayerPrefs()
    {
        var saveData = new SaveData();
        saveData.playerPostion = transform.position;
        saveData.npcActive = mujiang.activeSelf;
        saveData.muJiangPosition = mujiang.transform.position;
        saveData.qiBaoLouLaoBanPostion = qiBaoLouLaoBan.transform.position;
        saveData.stoneDoorPosition = stoneDoor.transform.position;
        saveData.zwsStonePosition = zwsStone.transform.position;
        SaveSystem.SaveByPlayerPrefs("PlayerData", saveData);
    }
    void LoadFromPlayerPrefs()
    {
        var json = SaveSystem.LoadFromPlayerPrefs("PlayerData");
        var saveData = JsonUtility.FromJson<SaveData>(json);
        if(saveData != null)
        {
            transform.position = saveData.playerPostion;
            mujiang.SetActive(saveData.npcActive);
            qiBaoLouLaoBan.SetActive(saveData.npcActive);
            mujiang.transform.position = saveData.muJiangPosition;
            qiBaoLouLaoBan.transform.position = saveData.qiBaoLouLaoBanPostion;
            stoneDoor.transform.position = saveData.stoneDoorPosition;
            zwsStone.transform.position = saveData.zwsStonePosition;
        }
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Developer/Delete Player Data Prefs")]
#endif

    public static void DeletePlayerDataPrefs()
    {
        PlayerPrefs.DeleteAll();
    }
    #endregion
}
