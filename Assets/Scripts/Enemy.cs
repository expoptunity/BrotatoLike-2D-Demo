using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    Animator anim;
    Rigidbody2D rb;
    [SerializeField] float speed = 6f;
    [SerializeField] int maxHealth = 100;
    private int currentHealth;
    Transform target;
    private void Start()
    {
        currentHealth = maxHealth;
        target = GameObject.Find("Player").transform;
        anim=GetComponent<Animator>();

    }


    // Update is called once per frame
    private void Update()
    {
        //若存在目标
        if (target != null)
        {//确定方向
            Vector3 direction = target.position - transform.position;
            //归一化
            direction.Normalize();
            //跟踪位置，统一速度
            transform.position += direction * speed * Time.deltaTime;
            //判断玩家在敌人的左边还是右边，翻转动画
            bool playToRight = target.position.x > transform.position.x;
            transform.localScale = new Vector2(playToRight ? -1 : 1, 1);
        } 
    }

        public void Hit(int damage)
        {//受击动画
            anim.SetTrigger("hit");
            //扣血
            currentHealth -= damage;
       
          
            //是否死亡
            if (currentHealth <= 0)
                Destroy(gameObject);//销毁自己
        }
}
