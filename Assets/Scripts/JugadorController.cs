using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class JugadorController : MonoBehaviour {

    private Rigidbody rb;
    private int contador;
    public Text textoContador, textoGanar, textoTimer;
    public float velocidad;
    private float tiempoRestante = 120f;
    private bool juegoTerminado = false;

    void Start () {
        rb = GetComponent<Rigidbody>();
        contador = 0;
        setTextoContador();
        textoGanar.text = "";
    }

    void Update() {
        if (juegoTerminado) return;

        
        if (transform.position.y < -2f) {
            FinalizarPartida("¡CAÍSTE AL VACÍO! PERDISTE", true);
        }

        if (tiempoRestante > 0) {
            tiempoRestante -= Time.deltaTime;
            textoTimer.text = "Tiempo: " + Mathf.Round(tiempoRestante).ToString();
        } else {
            FinalizarPartida("¡TIEMPO AGOTADO! PERDISTE", true);
        }
    }

    void FixedUpdate () {
        if (juegoTerminado) return;
        float movimientoH = Input.GetAxis("Horizontal");
        float movimientoV = Input.GetAxis("Vertical");
        Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);
        rb.AddForce(movimiento * velocidad);
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Coleccionable")) {
            other.gameObject.SetActive (false);
            contador++;
            setTextoContador();
        }
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.CompareTag("Peligro")) {
            FinalizarPartida("¡CHOCASTE! PERDISTE", true);
        }
    }

    void setTextoContador(){
        textoContador.text = "Contador: " + contador.ToString();
        if (contador >= 12){
            FinalizarPartida("¡NIVEL COMPLETADO!", false);
        }
    }

    
    void FinalizarPartida(string mensaje, bool volverAlMenu) {
        juegoTerminado = true;
        textoGanar.text = mensaje;
        rb.velocity = Vector3.zero;
        
        if (volverAlMenu) {
            Invoke("CargarMenuPrincipal", 5f);
        } else {
            Invoke("CargarSiguienteNivel", 5f);
        }
    }

    void CargarMenuPrincipal() {
        SceneManager.LoadScene("MenuPrincipal");
    }

    void CargarSiguienteNivel() {
        int indiceActual = SceneManager.GetActiveScene().buildIndex;
        
        
        if (indiceActual == 5) {
            SceneManager.LoadScene("MenuPrincipal");
        } else {
            
            SceneManager.LoadScene(indiceActual + 1);
        }
    }
}