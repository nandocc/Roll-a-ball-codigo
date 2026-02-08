using UnityEngine;

public class MovimientoRandom : MonoBehaviour {
    public float velocidad = 4.0f;
    public float limiteX = 9.5f; 
    public float limiteZ = 9.5f; 
    private Vector3 puntoDestino;

    void Start() {
        CalcularNuevoDestino();
    }

    void Update() {

        Vector3 direccion = (puntoDestino - transform.position).normalized;


        RaycastHit hit;
        if (Physics.Raycast(transform.position, direccion, out hit, 1.0f)) {
            
            if (!hit.collider.CompareTag("Player")) {
                
                CalcularNuevoDestino();
            }
        }

        transform.position = Vector3.MoveTowards(transform.position, puntoDestino, velocidad * Time.deltaTime);


        if (Vector3.Distance(transform.position, puntoDestino) < 0.2f) {
            CalcularNuevoDestino();
        }
    }

void CalcularNuevoDestino() {
    
    if (Random.value > 0.5f) {
        
        float ladoX = (Random.value > 0.5f) ? Random.Range(7f, 9.5f) : Random.Range(-9.5f, -7f);
        float azarZ = Random.Range(-9.5f, 9.5f);
        puntoDestino = new Vector3(ladoX, 0.5f, azarZ);
    } else {
        
        float azarX = Random.Range(-9.5f, 9.5f);
        float ladoZ = (Random.value > 0.5f) ? Random.Range(7f, 9.5f) : Random.Range(-9.5f, -7f);
        puntoDestino = new Vector3(azarX, 0.5f, ladoZ);
    }
}
}