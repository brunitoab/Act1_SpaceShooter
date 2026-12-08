using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject botonSalir;

    //Metodo del botón salir
    public void Salir()
    {
        Application.Quit();
    }

    //Metodo del botón jugar para cambiar de escena
    public void Jugar()
    {
        SceneManager.LoadScene("SampleScene");
    }

    void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            botonSalir.SetActive(false);
        }
    }

}
