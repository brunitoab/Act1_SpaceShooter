using UnityEngine;
using System.Collections;


public class Shooter : MonoBehaviour
{
    [SerializeField] float speed = 0.2f;
    Player player;
    [SerializeField] float limiteIzquierdo;
    [SerializeField] float limiteDerecho;
    [SerializeField] float limiteInferior = 4;

    [SerializeField] float direccion = 1;
    //Acá quiere 1 decir que va a la izquierda y cuando vale -1 a la derecha.
    [SerializeField] GameObject enemyshot;
    [SerializeField] AudioClip sonidoExplosion;
    [SerializeField] GameObject particulas;


    //FUNCION DE APENAS CARGA EL SHOOTER, BUSCA AL PLAYER Y ARRANCA A DISPARAR, CON SU DIRECCION PARA LA IZQUIERDA
    void Start()
    {
        player = FindAnyObjectByType<Player>();     
        StartCoroutine(DisparoEnemigo());
        direccion =1;
    }

    void Update()
    {
        //ACA HAGO QUE SE MUEVA PARA UNA DIRECCIÓN
        transform.position -= Vector3.right * speed * Time.deltaTime*direccion;

        //ACA HAGO QUE CUANDO LLEGA A LOS LIMITES REBOTE, Y CUANDO LLEGA A UNA CIERTA ALTURA EN Y PARA QUE NO QUEDE AFUERA DE CAMARA LO FRENO
        Vector3 dondeEstoy = transform.position;
        if (dondeEstoy.y >= limiteInferior)
        {
            transform.position -= Vector3.up * speed * Time.deltaTime;
        }      
        if (dondeEstoy.x <= limiteIzquierdo)
        {
            transform.position -= Vector3.left * speed * Time.deltaTime;
            direccion = -1;
        }
        else if (dondeEstoy.x >= limiteDerecho )
        {
            transform.position -= Vector3.right * speed * Time.deltaTime;
            direccion = 1;
        }
        
    }

    //METODO QUE HACE LOS GOLPES CON LAS BALAS O LOS CHOQUES CON EL PLAYER, CON EL AUDIO Y LAS PARTICULAS
    void OnTriggerEnter2D(Collider2D other)
    {
        if (player != null)
        {
        player.Puntaje(100);
        }
        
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

    //Enumerador que le da un "delay" al disparo de los enemigos.
    IEnumerator DisparoEnemigo()
        {   
            while(true)
            {
                Vector3 dondeEstoy = transform.position;      
                
                Instantiate(enemyshot,dondeEstoy,Quaternion.identity);

                yield return new WaitForSeconds(1.5F);
            }
        }

    
}


