using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] int value = 1;           // 拾取后增加的数量
    [SerializeField] float pickupRange = 3f;  // 磁吸范围
    [SerializeField] float pickupSpeed = 8f;  // 磁吸速度

    private Transform player;

    void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        // 玩家靠近到一定距离时，掉落物自动飞向玩家
        if (Vector2.Distance(transform.position, player.position) < pickupRange)
        {
            transform.position = Vector2.MoveTowards(
                transform.position, player.position, pickupSpeed * Time.deltaTime);
        }
    }

    // 碰到玩家就拾取
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            GameManager.instance.AddMaterial(value);
            Destroy(gameObject);
        }
    }
}
