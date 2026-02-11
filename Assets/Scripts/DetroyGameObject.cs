using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetroyGameObject : MonoBehaviour
{
    public float timeToDestroy = 10f;
    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, timeToDestroy);
    }

}
