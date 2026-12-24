using System.Collections;
using TMPro;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour

{
    //添加用户界面元素，时间文本
    [SerializeField] TextMeshProUGUI timeText;
    //波次文本
    [SerializeField] TextMeshProUGUI waveText;
    //波次运行
    bool waveRunning = true;
    //记录波次
    int currentWave = 0;
    //记录波次时间
    int currentWaveTime;
    //创建波次管理器的静态实例
    public static WaveManager instance;
    //单例模式
    private void Awake()
    {if(instance==null)
        instance = this;
    }
    //开始新波次
    
    void Start()
    {
        StartNewWave();   
    }
    void StartNewWave()
    {//开始新波次时停止所有协程
        StopAllCoroutines();
        //设置字体颜色
        timeText.color= Color.red;
        //波次加一
        currentWave++;
        //波次运行设置为true
        waveRunning = true;
        //
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
