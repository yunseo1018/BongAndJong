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
        //#.페이드인 페이드아웃 할지말지 고민중
        //textColor.a = 1f;
        //damgeText.color = textColor;
        velocity = new Vector3(Random.Range(-2f, 2f), Random.Range(3f, 7f), 0);

        //#. Damage에 따라 FontSize 변경
        if (damge <= 6)
        {
            damgeText.fontSize = 45; Debug.Log("1");
        }
        else if (damge <= 8)
        {
            damgeText.fontSize = 55; Debug.Log("2");
        }
        else if (damge <= 10)
        {
            damgeText.fontSize = 80; Debug.Log("3");
        }
    }

    void Update()
    {
        velocity.y += gravity * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;

        //#.페이드인 페이드아웃 할지말지 고민중
        //textColor.a -= fadeSpeed * Time.deltaTime;
        //damgeText.color = textColor;

        /*if(textColor.a <= 0f)
        {
            pool.ReturnPopup(this.gameObject);
        }*/
        timer += Time.deltaTime;
        if(timer  >= lifeTime)
        {
            pool.ReturnPopup(this.gameObject);
            timer = 0f;
        }
            
    }
}
