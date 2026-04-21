using UnityEngine;

public class EnemyHover : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float amplitud = 2f;      // Qué tan lejos llega arriba/abajo
    [SerializeField] private float velocidadBase = 3f; // Rapidez del movimiento

    private float tiempo;
    private Vector3 posicionInicial;

    void Start()
    {
        // Guardamos la posición donde pusiste al enemigo en la escena
        posicionInicial = transform.position;
    }

    void Update()
    {
        // Incrementamos el tiempo
        tiempo += Time.deltaTime;

        // Calculamos el desfase usando Seno
        // Mathf.Sin nos devuelve un valor entre -1 y 1
        float desplazamientoY = Mathf.Sin(tiempo * velocidadBase) * amplitud;

        // Aplicamos la nueva posición
        transform.position = posicionInicial + new Vector3(0, desplazamientoY, 0);

        // Opcional: Variación de velocidad sutil
        // Esto hace que la velocidad base cambie un poquito cada segundo
        velocidadBase += Mathf.Sin(tiempo) * 0.001f;
    }
}