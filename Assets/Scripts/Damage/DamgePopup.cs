using UnityEngine;
using UnityEngine.UI;

public class DamgePopup : MonoBehaviour
{
    public float gravity = -9.8f;
    //#.페이드인 페이드아웃 할지말지 고민중
    //public float fadeSpeed = 2f;
    public float lifeTime = 1f;
    private float timer = 0f;
   
    private Vector3 velocity;
    private Text damgeText;
    private Color textColor;
    private DamagePopupPooler pool;

    [Header("# 폰트 사이즈")]
    [SerializeField] int minFontSize = 35;
    [SerializeField] int maxFontSize = 120;
    [SerializeField] float damageMaxForFull = 30f; // 이 데미지에서 max 폰트 도달

    void Awake()
    {   
        damgeText = GetComponent<Text>();
        textColor = damgeText.color;
    }

    public void Setup(int damge, Vector3 spawnPosition, DamagePopupPooler poolRef, Color textCol)
    {
        this.pool = poolRef;
        damgeText.text = damge.ToString();
        damgeText.color = textCol;
        transform.position = spawnPosition;
        
        velocity = new Vector3(Random.Range(-1f, 2f), Random.Range(3f, 7f), 0);

        float t = Mathf.InverseLerp(0f, damageMaxForFull, damge);
        t = t * t; // 가속(끝으로 갈수록 빠르게 커짐)
        float font = Mathf.Lerp(minFontSize, maxFontSize, t);
        damgeText.fontSize = Mathf.RoundToInt(font);
        //Debug.Log("팝업");
    }

    void Update()
    {
        velocity.y += gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;

        timer += Time.deltaTime;
        if(timer  >= lifeTime)
        {
            pool.ReturnPopup(this.gameObject);
            timer = 0f;
        }
            
    }
}
