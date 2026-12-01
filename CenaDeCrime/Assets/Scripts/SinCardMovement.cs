using UnityEngine;

public class SinCardMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float amplitude = 0.5f;
    void Start()
    {
        
    }
    void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y + Mathf.Sin(Time.time * speed) * amplitude, transform.position.z);
    }
}
