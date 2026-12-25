using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    //敌人生成的间隔时间
    [SerializeField] float timeBetweenSpawns = 0.5f;
    //控制敌人生成的频率
    float currentTimeBetweenSpans;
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
        if (!WaveManager.instance.WaveRunning()) {
            return;
        }
        //怪物生成的倒计时器
        currentTimeBetweenSpans-= Time.deltaTime;
        //到时间了，生成怪物
        if (currentTimeBetweenSpans <= 0)
        {
            SpawnEnemy();
            //重置倒计时
            currentTimeBetweenSpans = timeBetweenSpawns;
        }
        
    }
    //随机的敌人生成位置
    Vector2 RandomPosition()
    {
        return new Vector2(Random.Range(-16, 16), Random.Range(-8, 8)); 
    }
    //敌人生成逻辑
    void SpawnEnemy()
    {
        //克隆指令，Instantiate(克隆模板，坐标，旋转)
        var e = Instantiate(enemyPrefab, RandomPosition(), Quaternion.identity);
        //将生成的敌人挂载在enemiesParent下
        e.transform.SetParent(enemiesParent); }
    //清空所有敌人
    public void DestroyAllEnemies()
    {foreach(Transform e in enemiesParent)
            Destroy(e.gameObject);
        
    }
}

