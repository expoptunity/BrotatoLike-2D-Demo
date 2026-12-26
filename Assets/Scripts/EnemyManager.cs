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
    //敌人生成的间隔时间
    [SerializeField] float timeBetweenSpawns = 0.5f;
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

            //重置倒计时
            currentTimeBetweenSpanws = timeBetweenSpawns;
          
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
