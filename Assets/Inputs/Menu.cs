using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject botonSalir;
    [SerializeField] TextMeshProUGUI recordTxt;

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
        int record = PlayerPrefs.GetInt("Record", 0);
        recordTxt.text = "Record: " + record;
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            botonSalir.SetActive(false);
        }
    }

}
