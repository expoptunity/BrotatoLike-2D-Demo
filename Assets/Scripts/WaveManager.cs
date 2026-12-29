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
        timeText.text = "30";
        waveText.text = "Wave:1";
    }
    //检测波次是否运行
    public bool WaveRunning() => waveRunning;
    //获取当前波次
    public int GetCurrentWave()
    {
        return currentWave;
    }
    public void StartNewWave()
    {//开始新波次时停止所有协程
        StopAllCoroutines();
        //设置字体颜色
        timeText.color= Color.white;
        //波次加一
        currentWave++;
        //波次运行设置为true
        waveRunning = true;
        //当前波次时间设为30
        currentWaveTime = 30;
        //显示波次文本
        waveText.text = "Wave"+currentWave;
        //波次的协同程序启动方法
        StartCoroutine(WaveTimer());
        
        //波次运行方法
       IEnumerator WaveTimer()
        {
            while (waveRunning)
            {//每秒等待一秒，波次时间递减
                yield return new WaitForSeconds(1f);
                currentWaveTime--;
                //把时间转化为字符串赋值给文本
                timeText.text=currentWaveTime.ToString();
                //当时间结束，调用波次完成
                if (currentWaveTime <=0)
                {
                    WaveComplete();
                }
                //返还资源
                yield return null;

            }
        }
        void WaveComplete()
        {//终止当前脚本上运行的所有协程
            StopAllCoroutines();
            //关闭波次
            waveRunning = false;
            //清空战场，敌人
            EnemyManager.Instance.DestroyAllEnemies();
           
            //重置倒计时,赋值给时间文本
            currentWaveTime = 30;
            timeText.text=currentWaveTime.ToString();
            //改变UI颜色
            timeText.color= Color.red;
            // 清空场上未拾取的材料
            foreach (Pickup p in FindObjectsOfType<Pickup>())
            {
                Destroy(p.gameObject);
            }
            //有升级就先弹升级面板，选完再开始下一波
            if (GameManager.instance != null && GameManager.instance.HasPendingUpgrades())
            {
                if (GameManager.instance.ShowUpgradePanel())
                    return;
            }
            //没有升级则直接进入下一波
            StartNewWave();
        }

    }
}
