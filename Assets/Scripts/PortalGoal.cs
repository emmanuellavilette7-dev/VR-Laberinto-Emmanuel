using UnityEngine;
using UnityEngine.UI;

public class PortalGoal : MonoBehaviour
{
    public Text winText;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("HAY ALGO QUE ESTA ENTRAL EN LA PUERTA: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("ES EL JUGADOR.");

            if (GameManagerSimple.instance != null)
            {
                Debug.Log("AllCollected = " + GameManagerSimple.instance.AllCollected());

                if (GameManagerSimple.instance.AllCollected())
                {
                    if (winText != null)
                    {
                        winText.text = "¡Ganaste! Espacio VR completado.";
                    }

                    Debug.Log("EL MENSAGE DE LA VECTORIA");
                }
            }
        }
    }
}