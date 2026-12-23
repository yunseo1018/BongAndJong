using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPooler : MonoBehaviour
{
    [Header("Skill")]
    [SerializeField] private int magicalCount = 5;
    [SerializeField] private int amuletCount = 15;
    [SerializeField] private GameObject magicalBall;
    [SerializeField] private GameObject amuletObject;

    private Queue<GameObject> magicalBallPool = new Queue<GameObject>();
    private Queue<GameObject> amuletPool = new Queue<GameObject>();

    void Awake()
    {
        for (int i = 0; i < magicalCount; i++)
        {
            //#. 付过备
            GameObject magic = Instantiate(magicalBall, gameObject.transform);
            magic.SetActive(false);
            magicalBallPool.Enqueue(magic);
        }

        for (int i = 0; i < amuletCount; i++)
        {
            //#. 何利
            GameObject amulet = Instantiate(amuletObject, gameObject.transform);
            amulet.SetActive(false);
            amuletPool.Enqueue(amulet);
        }
    }

    public void UseMagicBall(Transform transform, Transform playerDir, float x)
    {
        GameObject magic;

        if (magicalBallPool.Count > 0)
            magic = magicalBallPool.Dequeue();
        else
            magic = Instantiate(magicalBall, gameObject.transform);

        magic.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        magic.gameObject.transform.localScale = new Vector3(x, 1 , 1);
        magic.SetActive(true);
        magic.GetComponent<MagicalBall>().Fire(playerDir);
        magic.transform.position = transform.position;
    }

    public void UseAmulet(Transform transform, Transform playerDir)
    {
        GameObject amulet;

        if (amuletPool.Count > 0)
            amulet = amuletPool.Dequeue();
        else
            amulet = Instantiate(amuletObject, gameObject.transform);

        amulet.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        amulet.SetActive(true);
        amulet.GetComponent<Amulet>().Fire(playerDir);
        amulet.transform.position = transform.position;
    }

    public void ReturnMagicBall(GameObject magic)
    {
        magic.SetActive(false);
        magicalBallPool.Enqueue(magic);
    }

    public void ReturnAmulet(GameObject amulet)
    {
        amulet.SetActive(false);
        amuletPool.Enqueue(amulet);
    }
}
