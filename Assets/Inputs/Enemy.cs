using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = 0.2f;
    [SerializeField] float lifetime = 10f;
    [SerializeField] GameObject particulas;
    Player player;
    Shot shot;

    [SerializeField] AudioClip sonidoExplosion;

    void Start()
    {
        Destroy(gameObject, lifetime);
        player = FindAnyObjectByType<Player>();     
        shot =FindAnyObjectByType<Shot>();
    }

    void Update()
    {
        transform.position -= Vector3.up * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        
        if (other.CompareTag("Shot"))
        {
        Destroy(other.gameObject);
        Destroy(gameObject);
        AudioSource.PlayClipAtPoint(sonidoExplosion,transform.position, 1.5F);
        Instantiate(particulas, transform.position, Quaternion.identity);
        if (player != null)
        {
        player.Puntaje(100);
        }
        }
        if (other.CompareTag("Player"))
        {
        AudioSource.PlayClipAtPoint(sonidoExplosion,transform.position, 1.5F);
        Instantiate(particulas, transform.position, Quaternion.identity);
        Destroy(gameObject);
        }    
    }
}
