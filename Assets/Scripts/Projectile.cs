using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{//设置投射物速度
    float speed = 20f;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {//表示一秒位移speed个单位
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }
        //当脚本勾选触发器且所挂载的该物体碰到有Collider的物体就将物体的Collider作为参数
        private void OnTriggerEnter2D(Collider2D collision)
    {//获得敌人组件
        var enemy=collision.gameObject.GetComponent<Enemy>();
        //若是敌人
        if (enemy!=null) {
            //销毁子弹
            Destroy(gameObject);
            //敌人扣血
            enemy.Hit(GameManager.instance.GetBulletDamage());
        }

        
    }
}

