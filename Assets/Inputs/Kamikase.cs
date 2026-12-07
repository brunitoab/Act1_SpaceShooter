using Unity.VisualScripting;
using UnityEngine;

public class Kamikase : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] float lifetime = 3f;
    [SerializeField] Vector3 direccion;
    Player player;

    void Start()
    {
        Destroy(gameObject, lifetime);
        player = FindAnyObjectByType<Player>();     
        direccion = (player.transform.position - transform.position).normalized;
        transform.up = direccion;
    }

    void Update()
    {
        transform.position += direccion * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        
        if (other.CompareTag("Shot"))
        {
        Destroy(other.gameObject);
        Destroy(gameObject);
        if (player != null)
        {
        player.Puntaje(100);
        }
        }
        if (other.CompareTag("Player"))
        {
        Destroy(gameObject);
        }
        
    }
}
