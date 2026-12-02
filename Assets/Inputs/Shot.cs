using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] float speed = 20f;
    [SerializeField] float lifetime = 5f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }
}
