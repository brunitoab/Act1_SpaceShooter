using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = 0.2f;
    [SerializeField] float lifetime = 10f;
    Player player;

    void Start()
    {
        Destroy(gameObject, lifetime);
        player = FindAnyObjectByType<Player>();     
        
    }

    void Update()
    {
        transform.position -= Vector3.up * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (player != null)
        {
        player.Puntaje(100);
        }
        Destroy(gameObject);
        
    }
}
