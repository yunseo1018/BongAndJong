using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float destroyAfter;

    void Start()
    {
        Destroy(gameObject, destroyAfter);
    }
}
