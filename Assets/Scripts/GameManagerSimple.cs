using UnityEngine;
using UnityEngine.UI;

public class GameManagerSimple : MonoBehaviour
{
    public static GameManagerSimple instance;

    public int totalCollectibles = 5;
    private int collected = 0;

    public Text counterText;
    public Text winText;
    public GameObject portal;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (winText != null)
            winText.text = "";

        if (portal != null)
            portal.SetActive(false);

        UpdateUI();
    }

    public void CollectItem()
    {
        collected++;
        Debug.Log("Cristales recogidos: " + collected + "/" + totalCollectibles);

        UpdateUI();

        if (collected >= totalCollectibles)
        {
            Debug.Log("Todos los cristales fueron recogidos.");

            if (winText != null)
                winText.text = "¡Ve al portal final!";

            if (portal != null)
                portal.SetActive(true);
        }
    }

    public bool AllCollected()
    {
        return collected >= totalCollectibles;
    }

    void UpdateUI()
    {
        if (counterText != null)
            counterText.text = "Cristales: " + collected + "/" + totalCollectibles;
    }
}