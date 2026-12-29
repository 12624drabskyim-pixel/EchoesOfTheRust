using UnityEngine;

public class EnergyCell : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            Debug.Log("Енергоячейку зібрано!");
            Destroy(gameObject);
        }
    }
}
