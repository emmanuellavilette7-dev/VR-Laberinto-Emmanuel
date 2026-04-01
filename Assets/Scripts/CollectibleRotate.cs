using UnityEngine;

// Script sa fè objè kolektab la vire pou li pi bèl.
public class CollectibleRotate : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(0f, 100f * Time.deltaTime, 0f);
    }
}