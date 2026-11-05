
using UnityEngine;

public class EnemyRandomMovement : MonoBehaviour
{
    
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * 0.2f);
    }
}
