using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthAndEndurance : MonoBehaviour
{
    [SerializeField] private EnemyBase enemyParameter;
    
    // ★★★ [新增1] 用来引用实时计算血量的脚本
    private EnemyHealth bossHealthScript; 
    
    private float maxHealth; // 最大生命值
    private float maxEndurance; // 最大耐力值
    
    [SerializeField] private TextMeshProUGUI bossNameText;
    [SerializeField] private Image bossHealthFill;
    [SerializeField] private Image bossHealthBackGround;
    [SerializeField] private Image bossEnduranceFill;
    [SerializeField] private Image bossEnduranceBackGround;
    
    [SerializeField] private float barAppearTime;
    [SerializeField] private float barDisappearTime;
    
    
    [SerializeField] private Image textBackGround;
    [SerializeField] private TextMeshProUGUI text;

    [SerializeField] private float textAppearTime;
    [SerializeField] private float textDisappearTime;
    [SerializeField] private float textTime;
    
    private bool isAppearing = false;
    private bool isDisappearing = false;

    private void Start()
    {
        maxHealth = enemyParameter.health;
        maxEndurance = enemyParameter.endurance;
        
        // ★★★ [新增2] 获取同物体上的 EnemyHealth 脚本 (假设 EnemyBase 和 EnemyHealth 在同一个物体上)
        if (enemyParameter != null)
        {
            bossHealthScript = enemyParameter.GetComponent<EnemyHealth>();
        }
        
        // 如果上面没找到（比如 UI 独立），尝试在场景里找一个 (兜底方案)
        if (bossHealthScript == null)
        {
            bossHealthScript = FindObjectOfType<EnemyHealth>();
        }

        Debug.Log($"[BossHealthAndEndurance] Start name={name} enemyParameter={(enemyParameter != null ? enemyParameter.name : "null")} bossHealthScript={(bossHealthScript != null ? bossHealthScript.name : "null")}");
        DisappearBar();
        text.enabled = false;
        textBackGround.enabled = false;
    }
    
    private void Update()
    {
        // 每帧更新血条和耐力条
        UpdateHealthBar();
        UpdateEnduranceBar();
    }

    private void UpdateHealthBar()
    {
        // ★★★ [修改核心] 使用 EnemyHealth 的实时血量，而不是 EnemyBase 的静态血量
        if (bossHealthScript != null)
        {
            // 使用实时血量 / 最大血量
            float healthRatio = bossHealthScript.CurrentHealth / bossHealthScript.MaxHealth;
            bossHealthFill.fillAmount = healthRatio;
        }
        else
        {
            // 如果没找到脚本，才用原来的旧逻辑（防止报错，但血条不会动）
            float healthRatio = enemyParameter.health / maxHealth;
            bossHealthFill.fillAmount = healthRatio;
        }
    }

    private void UpdateEnduranceBar()
    {
        // 计算当前耐力值的比例
        float enduranceRatio = enemyParameter.endurance / maxEndurance;

        // 更新耐力条的填充比例
        bossEnduranceFill.fillAmount = enduranceRatio;
    }

    public void AppearText()
    {
        Debug.Log($"[BossHealthAndEndurance] AppearText text={(text != null ? text.name : "null")} bg={(textBackGround != null ? textBackGround.name : "null")} textActive={(text != null && text.gameObject.activeInHierarchy)} bgActive={(textBackGround != null && textBackGround.gameObject.activeInHierarchy)}");
        if (isDisappearing)
        {
            StopCoroutine(DisappearTextCoroutine());
            isDisappearing = false;
        }
        StartCoroutine(AppearTextCoroutine());
    }

    private void DisappearText()
    {
        if (isAppearing)
        {
            StopCoroutine(AppearTextCoroutine());
            isAppearing = false;
        }
        StartCoroutine(DisappearTextCoroutine());
    }
    
    private IEnumerator AppearTextCoroutine()
    {
        Debug.Log("Appear Text");
        isAppearing = true;
        
        textBackGround.enabled = true;
        text.enabled = true;
        
        float elapsedTime = 0f;
        Color startColor = new Color(text.color.r, text.color.g, text.color.b, 0f);
        Color endColor = new Color(text.color.r, text.color.g, text.color.b, 1f);
        Color bgStartColor = new Color(textBackGround.color.r, textBackGround.color.g, textBackGround.color.b, 0f);
        Color bgEndColor = new Color(textBackGround.color.r, textBackGround.color.g, textBackGround.color.b, 1f);

        textBackGround.color = bgStartColor;
        text.color = startColor;
        
        while (elapsedTime < textAppearTime)
        {
            float alpha = elapsedTime / textAppearTime;
            text.color = Color.Lerp(startColor, endColor, alpha);
            textBackGround.color = Color.Lerp(bgStartColor, bgEndColor, alpha);
            
            //TEST: 测试代码
            // Debug.Log(text.color + "   " + textBackGround.color);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        text.color = endColor;
        textBackGround.color = bgEndColor;
        isAppearing = false;

        Invoke(nameof(DisappearText), textTime);
    }
    
    private IEnumerator DisappearTextCoroutine()
    {
        isDisappearing = true;
        float elapsedTime = 0f;
        Color startColor = new Color(text.color.r, text.color.g, text.color.b, 1f);
        Color endColor = new Color(text.color.r, text.color.g, text.color.b, 0f);
        Color bgStartColor = new Color(textBackGround.color.r, textBackGround.color.g, textBackGround.color.b, 1f);
        Color bgEndColor = new Color(textBackGround.color.r, textBackGround.color.g, textBackGround.color.b, 0f);

        while (elapsedTime < textDisappearTime)
        {
            float alpha = elapsedTime / textDisappearTime;
            text.color = Color.Lerp(startColor, endColor, alpha);
            textBackGround.color = Color.Lerp(bgStartColor, bgEndColor, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        text.color = endColor;
        textBackGround.color = bgEndColor;
        
        text.enabled = false;
        textBackGround.enabled = false;
        
        isDisappearing = false;
    }

    public void AppearBar()
    {
        Debug.Log($"[BossHealthAndEndurance] AppearBar name={name} bossNameText={(bossNameText != null ? bossNameText.name : "null")}");
        bossNameText.enabled = true;
        bossHealthFill.enabled = true;
        bossHealthBackGround.enabled = true;
        bossEnduranceFill.enabled = true;
        bossEnduranceBackGround.enabled = true;
        //更新血条和耐力条
        UpdateHealthBar();
        UpdateEnduranceBar();
        
    }
    
    public void DisappearBar()
    {
        Debug.Log($"[BossHealthAndEndurance] DisappearBar name={name}");
        bossNameText.enabled = false;
        bossHealthFill.enabled = false;
        bossHealthBackGround.enabled = false;
        bossEnduranceFill.enabled = false;
        bossEnduranceBackGround.enabled = false;
    }
}
