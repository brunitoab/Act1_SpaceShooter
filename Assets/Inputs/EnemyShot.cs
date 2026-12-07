using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float lifetime = 4f;

    void Start()
    {
        //despues de un tiempo explotar
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        //la bala que cae
        transform.position += Vector3.down * speed * Time.deltaTime;
    }
}
