using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float rotation;
    private Quaternion originalRotation;

    private void Start() {
        originalRotation = transform.rotation;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        float finalrotation = Random.Range(-rotation, rotation);
        this.transform.rotation = Quaternion.Euler(new Vector3 (transform.rotation.eulerAngles.x, transform.root.eulerAngles.y, finalrotation));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        this.transform.rotation = originalRotation;
    }
}
