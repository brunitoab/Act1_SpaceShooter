using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = 0.1f;
    [SerializeField] float lifetime = 15f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position -= Vector3.up * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
        Debug.Log("Me toco: "+ other.name);
    }
}
