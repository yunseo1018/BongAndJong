using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcSoldOut : MonoBehaviour
{

    public void SoldOut()
    {
        Destroy(gameObject);
    }
}
