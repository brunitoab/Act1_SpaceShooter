using UnityEngine;

public class Kamikase : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] float lifetime = 3f;
    [SerializeField] Vector3 direccion;
    [SerializeField] AudioClip sonidoExplosion;
    [SerializeField] GameObject particulas;

    Player player;

    void Start()
    {
        //una sola vez, aca buscamos la direccion del player para atacarlo directamente
        Destroy(gameObject, lifetime);
        player = FindAnyObjectByType<Player>();     
        direccion = (player.transform.position - transform.position).normalized;
        transform.up = direccion;
    }

    void Update()
    {
        //corre en la dirección a buscarlo al player
        transform.position += direccion * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
        //igual que los otros, comparo con tags si es una bala, si es o no un player, para sumar puntaje. En este si te choca no suma, no como en los otros.
        //esa es una decisión de diseño.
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
