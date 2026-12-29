using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{//文本渲染,序列化字段
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI HPText;
    Animator anim;
    Rigidbody2D rb;
    [SerializeField] float moveSpeed=6;
    int maxHealth = 100;
    int currentHealth;
    bool dead = false;
    float moveHorizontal, moveVertical;
    //跟踪移动
    Vector2 movement;
    //设置玩家朝向，1=right，-1=left
    int facingDirection = 1;
    private void Start()
    {
        HPText.color = Color.red;
        healthText.color = Color.red;
        anim =GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;//游戏开始初始血量
        healthText.text=maxHealth.ToString();

        
    }
    private void Update()
    {
        

        if (dead) {
            movement = Vector2.zero;
            anim.SetFloat("velocity", 0);
            return;//退出
        }
        //水平移动
        moveHorizontal = Input.GetAxisRaw("Horizontal");
        //垂直移动
        moveVertical = Input.GetAxisRaw("Vertical");
        //从键盘得到移动的向量，并且归一化，防止向量不一致
        movement=new Vector2 (moveHorizontal,moveVertical).normalized;
        //把向量的模（1）传给速度velocity
        anim.SetFloat("velocity", movement.magnitude);
        //玩家水平移动
        if (movement.x != 0)
        {//使方向与人物朝向一致
            facingDirection=movement.x>0?1: -1;

        }
        //设置移动动画的翻转
        transform.localScale = new Vector2(facingDirection,1);

    }
    private void FixedUpdate()
    {//刚体的速度
        rb.velocity = movement * moveSpeed;
    }
    //判断玩家与敌人的碰撞
    private void OnCollisionEnter2D(Collision2D collision)
     {   //尝试从碰撞物体上获取Enemy组件
    Enemy enemy=collision.gameObject.GetComponent<Enemy>();
        //若获取成功，扣血
        if (enemy != null)
        {
            Hit(20);
        }
        
    }
    //玩家受到伤害
    void Hit(int damage)
    {//受击动画
        anim.SetTrigger("hit");
        //扣血
        currentHealth -= damage;
        //输出当前血量在屏幕上，并设置血量范围在0到最大生命值之间
        
        healthText.text = Mathf.Clamp(currentHealth,0,maxHealth).ToString();
        //是否死亡
        if (currentHealth <= 0)
        {
            Die();
            //暂停时间
            Time.timeScale = 0;
        }
        
    }
    void Die()
    {
        dead = true;
        
        GameManager.instance.GameOver();
    }
    //升级时回满血量
    public void HealFull()
    {
        if (dead)
            return;
        currentHealth = maxHealth;
        healthText.text = currentHealth.ToString();
    }
}
