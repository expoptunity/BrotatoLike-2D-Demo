using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{//警示标志
    [SerializeField] GameObject warningPrefab;
    //敌人
    [SerializeField] GameObject enemyPrefab;
    //警示时间
    [SerializeField] float warningTime = 1f;
    //各阶段刷怪间隔（秒）：索引0=第1-2波，1=第3-4波，2=第5-6波，3=第7-8波，4=第9-10波，5=第11波及以后
    [SerializeField] float[] timeBetweenSpawnsByWave = { 0.9f, 0.8f, 0.7f, 0.6f, 0.5f, 0.4f };
    //控制敌人生成的频率
    float currentTimeBetweenSpanws=1f;
    //敌人父对象
    Transform enemiesParent;
    //创建一个敌人管理器的静态实例，其他脚本可以调用
    public static EnemyManager Instance;
    private void Awake()
    {//如果没有EnemyManager的实例，就把这个物体赋值给Instance
        if (Instance == null)
        Instance = this;
    }
   
    // Start is called before the first frame update
    void Start()

    {//这个参数表示设置为SetParent（）中的参数，里面要存放敌人
        enemiesParent = GameObject.Find("Enemies").transform;
        
    }

    // Update is called once per frame
    void Update()
    {//若波次没有运行则不再刷怪
        if (!WaveManager.instance.WaveRunning())
        {
            return;
        }
        //怪物生成的倒计时器
        currentTimeBetweenSpanws -= Time.deltaTime;
        //到时间了，开始生成怪物
        if (currentTimeBetweenSpanws <= 0)
        { Vector2 randomPosition = RandomPosition();
            StartCoroutine(ShowWaning(randomPosition));

            //重置倒计时，按当前波次取对应间隔
            currentTimeBetweenSpanws = GetSpawnInterval();
          
        }

        

        
    }

    IEnumerator ShowWaning(Vector2 pos)
    {
        var e = Instantiate(warningPrefab, pos, Quaternion.identity);
        // 挂到 Enemies 下，波次结束时会被 DestroyAllEnemies 一起销毁
        e.transform.SetParent(enemiesParent);

        yield return new WaitForSeconds(warningTime);

        // 警示标志已经被波次结束清掉了
        if (e == null) yield break;
        if (!WaveManager.instance.WaveRunning()) yield break;

        Destroy(e.gameObject);
        var a = Instantiate(enemyPrefab, pos, Quaternion.identity);
        a.transform.SetParent(enemiesParent);
    }
    //按当前波次获取刷怪间隔（每两波变化一次，第11波及以后使用最后一项）
    float GetSpawnInterval()
    {
        if (timeBetweenSpawnsByWave == null || timeBetweenSpawnsByWave.Length == 0)
            return 0.9f;

        int wave = WaveManager.instance.GetCurrentWave();
        //第1-2波索引为0，第3-4波索引为1，以此类推
        int index = Mathf.Clamp((wave - 1) / 2, 0, timeBetweenSpawnsByWave.Length - 1);
        return timeBetweenSpawnsByWave[index];
    }
    //随机的敌人生成位置
    Vector2 RandomPosition()
    {
        return new Vector2(Random.Range(-16, 16), Random.Range(-8, 8));
    }

    //清空所有敌人
    public void DestroyAllEnemies()
    {foreach(Transform e in enemiesParent)
            Destroy(e.gameObject);
        
    }
}
