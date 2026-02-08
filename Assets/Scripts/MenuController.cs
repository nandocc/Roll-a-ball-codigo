using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuController : MonoBehaviour {

    public void EmpezarJuego() {
        SceneManager.LoadScene("Nivel1");
    }

    public void VerOpciones() {
        SceneManager.LoadScene("Opciones");
    }

    public void IrAlMenu() {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void SalirDelJuego() {
        Debug.Log("Saliendo..."); 
        Application.Quit();
    }
}