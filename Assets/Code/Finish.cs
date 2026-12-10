using UnityEngine;

// Na portály (BoxCollider2D s Is Trigger). Každý portál má jiný konec.
// Modrý: "Normální konec", bonus 0 | Zlatý: "Tajný konec", bonus 500 | Červený: "Konec přeživšího", bonus 100
public class Finish : MonoBehaviour
{
    public string endingName = "Normální konec";
    public int bonus = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            GameManager.Instance.Win(endingName, bonus);
    }
}
