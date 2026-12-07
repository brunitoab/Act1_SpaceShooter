using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float lifetime = 4f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
    }
}
