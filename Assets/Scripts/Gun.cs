using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Prefabs")]
    //存放枪口
    [SerializeField] GameObject muzzle;
    //声明枪口位置的变换
    [SerializeField] Transform muzzlePosition;
    //投射物的游戏对象
    [SerializeField] GameObject projectile;
    [Header("Config")]
    //射击距离
    [SerializeField] float fireDistance = 10;
    //射击速率
    [SerializeField] float fireRate = 0.5f;
    //玩家位置
    Transform player;
    //偏移量
    Vector2 offset;
    //自上次射击过去的时间
    private float timeSinceLastShot = 0f;
    //最近的敌人
    Transform closestEnemy;
    //动画控制器
    Animator anim;

    void Start()
    {//获取组件
        anim = GetComponent<Animator>();
        //确保开局可以射击
        timeSinceLastShot = fireRate;
        player = GameObject.Find("Player").transform;



    }


    void Update()
    {
        transform.position = (Vector2)player.position + offset;
        //每帧调用寻找最近敌人方法
        FindClosestEnemy();
        //瞄准敌人
        AimAtEnemy();
        //开始射击
        Shooting();
    }
    //寻找最近敌人
    void FindClosestEnemy()
    {//清除上一次记录
        closestEnemy = null;
        //声明目前距离主角最近敌人的距离为无穷大方便替换
        float closestDistance = Mathf.Infinity;
        //把整个场景中所有挂了Enemy脚本的物体，塞到一个数组中
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        //遍历数组中的敌人
        foreach (Enemy enemy in enemies)
        {
            //敌人与枪之间的距离
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            //当敌人到达攻击范围，设置最近敌人作为攻击目标并且当前敌人的距离小于记录距离
            if (distance <= fireDistance&& distance<closestDistance)
            {closestDistance = distance;
                closestEnemy = enemy.transform;
            }
        }

    }
    //设置偏移量的方法
    public void SetOffset(Vector2 o)
    {
        offset = o;
    }
    //枪瞄准最近敌人的方法
    void AimAtEnemy()
    {//检查攻击范围内是否有敌人
        if (closestEnemy != null)
        {//计算指向敌人方向向量
            Vector3 direction = closestEnemy.position - transform.position;
            direction.Normalize();
            //计算旋转角度
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            //应用四元数旋转
            transform.rotation = Quaternion.Euler(0, 0, angle);
            transform.position = (Vector2)player.position + offset;
        }

    }
    //准备射击的方法
    void Shooting()
    {
        if (closestEnemy == null)
        {
            return;
        }
        //计时射速
        timeSinceLastShot += Time.deltaTime;
        if (timeSinceLastShot >= fireRate)
        {//射击
            Shoot();
            //重置时间
            timeSinceLastShot = 0;
        }
    }

    //开始射击的方法
    void Shoot()
    {//射击时播放射击动画
        anim.SetTrigger("shoot");
        //实例化枪口火焰
        var muzzleGo = Instantiate(muzzle,muzzlePosition.position,transform.rotation);
        //该脚本的transform来接受实例的枪口火焰
        muzzleGo.transform.SetParent(transform);
        //在0.05秒后销毁枪口火焰,实现闪烁效果
        Destroy(muzzleGo,0.05f);
        //射击时实例化投射物
        var projecrileGo=Instantiate(projectile,muzzlePosition.position,transform.rotation);
        //三秒后销毁子弹
        Destroy(projecrileGo, 3); 
    }
}
