using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using Unity.Collections;

public class EnemyInstantiator : MonoBehaviour
{

    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(SpawnEnemies());

        IEnumerator SpawnEnemies()
        {   
            while(true)
            {
                float posicionX = Random.Range(topLeft.position.x, bottomRight.position.x);
                float posicionY = Random.Range(topLeft.position.y, bottomRight.position.y);
                Vector3 posicion = new Vector3(posicionX, posicionY, 0f);
                
                
                Instantiate(enemyPrefab,posicion,Quaternion.identity);

                yield return new WaitForSeconds(0.5F);
            }
        }
    }
}

