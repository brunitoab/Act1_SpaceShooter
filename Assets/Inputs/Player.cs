using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;


public class Player : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;
    [SerializeField] InputActionReference reiniciar;
    [SerializeField] InputActionReference menuPrincipal;

    [Header("Shot")]
    [SerializeField] GameObject shotprefab;
    [SerializeField] Transform shotPosition;

    [Header("Limites del personaje")]
    [SerializeField] float limiteInferior;
    [SerializeField] float limiteSuperior;
    [SerializeField] float limiteIzquierdo;
    [SerializeField] float limiteDerecho;
    [SerializeField] int vidas = 3;

    [Header("Invulnerabilidad del player")]
    [SerializeField]bool puedoRecibirDaño =true;
    [SerializeField] SpriteRenderer dañado;

    [Header("Puntaje")]
    [SerializeField] int sumarPuntos =0;
    [SerializeField] TextMeshProUGUI textoVidas;
    [SerializeField] TextMeshProUGUI textoPuntos;

    [Header("GameOver")]
    [SerializeField] GameObject cartelGameOver;
    [SerializeField] bool finDelJuego = false;

    [Header("Sonidos y explosiones")]
    [SerializeField] AudioSource fuenteDisparo;
    [SerializeField] AudioClip sonidoDisparo;

    [SerializeField] AudioClip sonidoExplosion;
    [SerializeField] AudioClip sonidoMuerte;

    [SerializeField] GameObject particulas;


    Vector2 rawmovement;

    bool mustShot =false;


    void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();
        reiniciar.action.Enable();
        shot.action.started += OnShot;
        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        menuPrincipal.action.Enable();
        
    }

    void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();
        reiniciar.action.Disable();
        menuPrincipal.action.Disable();
        shot.action.started -= OnShot;
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }

    void OnShot(InputAction.CallbackContext ctx)
    {
        mustShot = true;
    }

    void Update()
    {
        //metodo que actualiza todo el tiempo, lo uso para moverme, el clamp es para que frene en los limites
        transform.position += (Vector3)rawmovement * 10f * Time.deltaTime;
        if (mustShot && !finDelJuego)        
        {
            mustShot =false;
            Instantiate(shotprefab, shotPosition.position, Quaternion.identity);
            fuenteDisparo.PlayOneShot(sonidoDisparo);
        }
        Vector3 dondeEstoy = transform.position;                               
        dondeEstoy.x = Mathf.Clamp(dondeEstoy.x, limiteIzquierdo, limiteDerecho);        
        dondeEstoy.y = Mathf.Clamp(dondeEstoy.y, limiteInferior, limiteSuperior);        
        transform.position = dondeEstoy;

        //metodo de fin de juego, que con R recarga la escena
        if (finDelJuego && reiniciar.action.WasPressedThisFrame())
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            
        }
         if (finDelJuego && menuPrincipal.action.WasPressedThisFrame())
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("MenuScene");
            
        }

    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        rawmovement = ctx.ReadValue<Vector2>();
    }

//FUNCION DE DAÑO
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") )
        {
            if (puedoRecibirDaño == true)
            {
                StartCoroutine(Invulnerabilidad());
                vidas--;
                ActualizarTextos();
             }
            if (vidas <= 0)
            {
                finDelJuego = true;
                Time.timeScale=0;
                cartelGameOver.SetActive(true);
                //metodo de record de puntos para mostrar en el menu.
                int record = PlayerPrefs.GetInt("Record", 0);
                if (sumarPuntos > record )
                {
                PlayerPrefs.SetInt("Record", sumarPuntos);
                PlayerPrefs.Save();
                }
            }
        }
        if (other.CompareTag("EnemyShot"))
        {
            if (puedoRecibirDaño == true)
            {
                vidas--;
                ActualizarTextos();
                Destroy(other.gameObject);
                AudioSource.PlayClipAtPoint(sonidoExplosion,transform.position, 1.5F);
                Instantiate(particulas, transform.position, Quaternion.identity);
                StartCoroutine(Invulnerabilidad());
             }
            if (vidas <= 0)
            {
                AudioSource.PlayClipAtPoint(sonidoExplosion,transform.position, 1.5F);                
                Instantiate(particulas, transform.position, Quaternion.identity);
                finDelJuego = true;
                Time.timeScale=0;
                cartelGameOver.SetActive(true);
                //metodo donde calculo el record y lo guardo.
                int record = PlayerPrefs.GetInt("Record", 0);
                if (sumarPuntos > record )
                {
                PlayerPrefs.SetInt("Record", sumarPuntos);
                PlayerPrefs.Save();
                }
            }
        }
    }


//CORRUTINA PARA QUE PARPADEE EL PLAYER
IEnumerator Invulnerabilidad()
{
    puedoRecibirDaño = false;

    for (int i = 0; i < 10; i++)
    {
        dañado.enabled = false;
        yield return new WaitForSeconds(0.1f);
        dañado.enabled = true;
        yield return new WaitForSeconds(0.1f);
    }

    puedoRecibirDaño = true;
}

//METODO PUBLICO PARA PUNTOS

public void Puntaje(int cantidad)
{
    sumarPuntos += cantidad;
    ActualizarTextos();
}


//METODO PARA SUMAR 10 PUNTOS POR SEGUNDO REUTILIZO PUNTAJE
IEnumerator PuntosPorTiempo()
{
    while (true)
    {
        yield return new WaitForSeconds(1F);
        Puntaje(10);
    }
}

//METODO DESDE EL START PARA SUMAR Y QUE CUANDO TERMINE NO SUME MÁS.
void Start()
{
    StartCoroutine(PuntosPorTiempo());
    ActualizarTextos();
    move.action.Enable();
    shot.action.Enable();
    bomb.action.Enable();
    reiniciar.action.Enable();
}

//METODO DE ACTUALIZACION DE TEXTOS
void ActualizarTextos()
{
    textoVidas.text = "Vidas: " + vidas;
    textoPuntos.text = "Puntos: " + sumarPuntos;
}


}