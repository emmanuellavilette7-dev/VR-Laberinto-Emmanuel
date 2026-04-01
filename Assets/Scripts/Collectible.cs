using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManagerSimple.instance != null)
        {
            GameManagerSimple.instance.CollectItem();
            Destroy(gameObject);
        }
    }
}