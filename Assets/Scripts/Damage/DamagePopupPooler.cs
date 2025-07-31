using System.Collections.Generic;
using UnityEngine;

public class DamagePopupPooler : MonoBehaviour
{
    public GameObject popupPrefab;
    public int poolSize = 20;
    private Queue<GameObject> pool = new Queue<GameObject>();
    public Transform popupParent; //#. 컨버스 자식 지정용

    void Start()
    {
        for(int i = 0; i < poolSize; i++)
        {
            GameObject popup = Instantiate(popupPrefab, transform);
            popup.transform.SetParent(popupParent, false);//#. 자식으로 설정
            popup.SetActive(false);
            pool.Enqueue(popup);
        }
    }

    public GameObject GetPopup()
    {
        if(pool.Count > 0)
        {
            var popup = pool.Dequeue();
            popup.SetActive(true);
            return popup;
        }
        else
        {
            GameObject extra = Instantiate(popupPrefab);
            extra.transform.SetParent(popupParent, false);
            return extra;
        }
    }

    public void ReturnPopup(GameObject popup)
    {
        popup.SetActive(false);
        pool.Enqueue(popup);
    }
}
