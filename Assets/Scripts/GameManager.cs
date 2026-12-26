using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{//游戏结束面板 
    [SerializeField] GameObject gameOverPanel;
    //重开按钮
    [SerializeField] Button restartButton;
    //材料文本
    [SerializeField] TextMeshProUGUI materialText;
    //创建静态单例
    public static GameManager instance;
    //创建游戏运行变量，记录当前游戏是否进行
    private bool gameRunning;
    private void Awake()
    {//单例模式
        if (instance == null)
        {
            instance = this;
        }
    }
    //用于获取游戏运行变量
    public bool IsGameRunning()
    {
        return gameRunning;
    }
    //玩家死亡时调用方法
    public void GameOver()
    {
        //结束游戏运行
        gameRunning = false;
        //显示游戏结束UI面板
        gameOverPanel.SetActive(true);


    }
    void Start()
    {
        if (materialText != null)
            materialText.text = "EXP 0";
        //监听器，鼠标点击触发
        restartButton.onClick.AddListener(RestartGame);
    }
    void RestartGame()
    {//解除暂停
        Time.timeScale = 1;
        //重新加载场景，0代表生成列表里的第一个场景
        SceneManager.LoadScene(0);
    }
    //声明材料数量
    private int materialCount;
    //添加材料
    public void AddMaterial(int amount)
    {
        materialCount += amount;
        if (materialText != null)
        {
            materialText.text = "EXP " + materialCount;
            Debug.Log("EXP " + materialCount);
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
}