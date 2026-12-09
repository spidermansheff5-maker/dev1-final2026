
using UnityEngine;

public class BlockMovement : MonoBehaviour
{
    public Vector2[] spots = new Vector2[6];

    void Start()
    {
        InvokeRepeating("MoveBlock", 0f, 3f);
    }

    void MoveBlock()
    {
        int randomSpot = Random.Range(0, spots.Length);

        transform.position = spots[randomSpot];
    }

}