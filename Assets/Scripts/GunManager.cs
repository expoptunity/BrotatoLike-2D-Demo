using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] GameObject GunPrefab;
    //声明玩家变换组件
    Transform player;
    //声明枪支位置的二维向量列表
    List<Vector2> gunPosition = new List<Vector2>();
    //已生成的枪支数量
    int spawnedGun = 0;
    //枪管理器单例
    public static GunManager Instance;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {//获取玩家位置
        player = GameObject.Find("Player").transform;
        //设置枪生成的位置
        gunPosition.Add(new Vector2(-0.7f, -0.15f));
        gunPosition.Add(new Vector2(0.7f, -0.15f));
        gunPosition.Add(new Vector2(-0.7f, -0.60f));
        gunPosition.Add(new Vector2(0.7f, -0.60f));
        gunPosition.Add(new Vector2(-0.7f, 0.2f));
        gunPosition.Add(new Vector2(0.7f, 0.2f));
        //添加1把枪
        AddGun();
        
    }
    private void Update()
    {
        
    }

    //添加枪的方法
    public void AddGun()
    {
        //已经到最大数量就不再添加
        if (!CanAddGun())
            return;
        //通过spawnedGuns作为索引，从列表取出对应的坐标
        var pos = gunPosition[spawnedGun];
        //实例化新枪支
        var newGun = Instantiate(GunPrefab, pos, Quaternion.identity);
        //找到新枪支上的组件，设置偏移位置，使得保持在玩家旁边、
        newGun.gameObject.GetComponent<Gun>().SetOffset(pos);
        //计数器增加
        spawnedGun++;
    }
    //是否还可以加枪
    public bool CanAddGun()
    {
        return spawnedGun < gunPosition.Count;
    }
}
