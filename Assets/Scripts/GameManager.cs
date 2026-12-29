using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{//游戏结束面板 
    [SerializeField] GameObject gameOverPanel;
    //重开按钮
    [SerializeField] Button restartButton;
    //材料文本
    [SerializeField] TextMeshProUGUI materialText;
    //等级条填充图
    [SerializeField] Image levelBarFill;
    //等级文本
    [SerializeField] TextMeshProUGUI levelText;
    //每级所需经验（升到 LV1 需要 10，升到 LV2 需要额外 15……）
    [SerializeField] int[] levelRequirements = { 10, 15, 30, 60, 120, 120, 120, 120 };
    //升级面板
    [SerializeField] GameObject upgradePanel;
    //升级选项按钮
    [SerializeField] Button addGunButton;
    [SerializeField] Button bulletUpgradeButton;
    [SerializeField] Button healButton;
    //子弹各等级伤害（0~3级）
    [SerializeField] int[] bulletDamages = { 25, 34, 50, 100 };
    //创建静态单例
    public static GameManager instance;
    //创建游戏运行变量，记录当前游戏是否进行
    private bool gameRunning;
    private void Awake()
    {//单例模式
        if (instance == null)
        {
            instance = this;
        }
    }
    //用于获取游戏运行变量
    public bool IsGameRunning()
    {
        return gameRunning;
    }
    //玩家死亡时调用方法
    public void GameOver()
    {
        //结束游戏运行
        gameRunning = false;
        //显示游戏结束UI面板
        gameOverPanel.SetActive(true);


    }
    void Start()
    {
        if (materialText != null)
            materialText.text = "EXP 0";
        //初始化等级条
        UpdateLevelBar();
        player = FindObjectOfType<Player>();
        //初始化升级面板
        if (upgradePanel != null)
            upgradePanel.SetActive(false);
        if (addGunButton != null)
            addGunButton.onClick.AddListener(OnAddGunSelected);
        if (bulletUpgradeButton != null)
            bulletUpgradeButton.onClick.AddListener(OnBulletUpgradeSelected);
        if (healButton != null)
            healButton.onClick.AddListener(OnHealSelected);
        //监听器，鼠标点击触发
        restartButton.onClick.AddListener(RestartGame);
    }
    void RestartGame()
    {//解除暂停
        Time.timeScale = 1;
        //重新加载场景，0代表生成列表里的第一个场景
        SceneManager.LoadScene(0);
    }
    //声明材料数量
    private int materialCount;
    //当前等级
    private int level = 0;
    //待选择的升级次数
    private int pendingUpgrades = 0;
    //子弹升级等级
    private int bulletLevel = 0;
    //玩家引用
    private Player player;
    //添加材料
    public void AddMaterial(int amount)
    {
        materialCount += amount;
        if (materialText != null)
        {
            materialText.text = "EXP " + materialCount;
            Debug.Log("EXP " + materialCount);
        }
        //每次拾取材料后刷新等级条
        UpdateLevelBar();
    }
    //根据累计材料数刷新等级和等级条
    private void UpdateLevelBar()
    {
        if (levelRequirements == null || levelRequirements.Length == 0)
            return;

        int remaining = materialCount;
        int newLevel = 0;
        //可能一次获得多级所需材料，所以用 while 循环
        while (newLevel < levelRequirements.Length && remaining >= levelRequirements[newLevel])
        {
            remaining -= levelRequirements[newLevel];
            newLevel++;
        }
        //记录这次升级增加的待选次数（可能一次连升多级）
        int gainedLevels = newLevel - level;
        if (gainedLevels > 0)
            pendingUpgrades += gainedLevels;
        level = newLevel;

        if (levelText != null)
            levelText.text = "Lv." + level;

        if (levelBarFill != null)
        {
            if (level >= levelRequirements.Length)
            {
                //已满级，等级条保持填满
                levelBarFill.fillAmount = 1f;
            }
            else
            {
                //剩余材料 / 当前等级所需材料
                levelBarFill.fillAmount = (float)remaining / levelRequirements[level];
            }
        }
    }
    //波次结束时判断是否有待选择的升级
    public bool HasPendingUpgrades()
    {
        return pendingUpgrades > 0;
    }
    //显示升级面板
    public bool ShowUpgradePanel()
    {
        if (upgradePanel == null || addGunButton == null || bulletUpgradeButton == null || healButton == null)
            return false;
        upgradePanel.SetActive(true);
        Time.timeScale = 0f;
        RefreshUpgradePanel();
        return true;
    }
    //刷新升级按钮状态
    private void RefreshUpgradePanel()
    {
        addGunButton.interactable = GunManager.Instance != null && GunManager.Instance.CanAddGun();
        bulletUpgradeButton.interactable = CanUpgradeBullet();
        healButton.interactable = true;
    }
    //选择加枪
    private void OnAddGunSelected()
    {
        if (GunManager.Instance == null || !GunManager.Instance.CanAddGun())
        {
            RefreshUpgradePanel();
            return;
        }
        GunManager.Instance.AddGun();
        AfterUpgradeSelected();
    }
    //选择升级子弹
    private void OnBulletUpgradeSelected()
    {
        if (!CanUpgradeBullet())
        {
            RefreshUpgradePanel();
            return;
        }
        UpgradeBullet();
        AfterUpgradeSelected();
    }
    //选择回满血量
    private void OnHealSelected()
    {
        if (player == null)
            player = FindObjectOfType<Player>();
        if (player != null)
            player.HealFull();
        AfterUpgradeSelected();
    }
    //一次升级选择完成后处理
    private void AfterUpgradeSelected()
    {
        pendingUpgrades--;
        if (pendingUpgrades > 0)
        {
            RefreshUpgradePanel();
        }
        else
        {
            upgradePanel.SetActive(false);
            Time.timeScale = 1f;
            WaveManager.instance.StartNewWave();
        }
    }
    //子弹是否可以升级
    public bool CanUpgradeBullet()
    {
        return bulletLevel < bulletDamages.Length - 1;
    }
    //升级子弹
    public void UpgradeBullet()
    {
        if (CanUpgradeBullet())
            bulletLevel++;
    }
    //获取当前子弹伤害
    public int GetBulletDamage()
    {
        int index = Mathf.Clamp(bulletLevel, 0, bulletDamages.Length - 1);
        return bulletDamages[index];
    }
    // Update is called once per frame
    void Update()
    {

    }
}