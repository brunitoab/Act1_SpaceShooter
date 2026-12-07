using UnityEngine;
using System.Collections;


public class EnemyInstantiator : MonoBehaviour
{

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [SerializeField] GameObject[] secuencia;
    [SerializeField] int contador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        contador = 0;
        StartCoroutine(SpawnEnemies());

        //aca elijo que enemigo spawnea, con un array, que está elegido desde el editor. Se puede cambiar del editor y acá no se rompería por el secuencia.lenght.
        IEnumerator SpawnEnemies()
        {   
            while(true)
            {
                float posicionX = Random.Range(topLeft.position.x, bottomRight.position.x);
                float posicionY = Random.Range(topLeft.position.y, bottomRight.position.y);
                Vector3 posicion = new Vector3(posicionX, posicionY, 0f);
                Instantiate(secuencia[contador],posicion,Quaternion.identity);
                if (contador != secuencia.Length - 1)
                {
                    contador += 1;
                }
                else
                {
                    contador =0;
                }
                yield return new WaitForSeconds(0.5F);
            }
        }
    }
}

