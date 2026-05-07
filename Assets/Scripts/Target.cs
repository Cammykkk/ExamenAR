using UnityEngine;

/// <summary>
/// Controla el comportamiento de los objetos destino en la escena AR.
/// Detecta colisiones con balas y pelotas, y comunica la puntuación al GameManager.
/// </summary>
public class Target : MonoBehaviour
{
    [Header("Referencias")]
    /// <summary>Referencia al ARGameManager para notificar colisiones y puntuación.</summary>
    public ARGameManager gameManager;

    [Header("Ajustes de Puntuación")]
    /// <summary>Valor de puntuación que este target otorga al ser golpeado (por defecto 10).</summary>
    public int hitValue = 10;

    /// <summary>
    /// Se ejecuta al iniciar el target. Busca automáticamente el GameManager si no fue asignado en el Inspector.
    /// </summary>
    void Start()
    {
        /// <summary>Verifica si la referencia al GameManager está vacía para asignarla automáticamente.</summary>
        if (gameManager == null)
        {
            /// <summary>Busca en la escena el primer objeto con componente ARGameManager y lo asigna.</summary>
            gameManager = Object.FindFirstObjectByType<ARGameManager>();
        }
    }

    /// <summary>
    /// Se ejecuta cuando otro collider con trigger entra en contacto con este target.
    /// Evalúa la etiqueta del objeto entrante para sumar o restar puntos y destruye el proyectil.
    /// </summary>
    /// <param name="other">Referencia al Collider del objeto que ha entrado en el trigger.</param>
    private void OnTriggerEnter(Collider other)
    {
        /// <summary>Si no hay GameManager asignado, sale del método para evitar errores de referencia nula.</summary>
        if (gameManager == null) return;

        /// <summary>Verifica si el objeto que colisionó tiene la etiqueta "Bullet" (bala enemiga).</summary>
        if (other.CompareTag("Bullet"))
        {
            /// <summary>Resta puntos llamando a CountColissions con valor negativo (hitValue * -1).</summary>
            gameManager.CountColissions(-hitValue);
            /// <summary>Destruye el objeto de la bala que colisionó para eliminarlo de la escena.</summary>
            Destroy(other.gameObject);
        }
        /// <summary>Si no es bala, verifica si el objeto tiene la etiqueta "Ball" (pelota amiga).</summary>
        else if (other.CompareTag("Ball"))
        {
            /// <summary>Suma puntos llamando a CountColissions con el valor positivo de hitValue.</summary>
            gameManager.CountColissions(hitValue);
            /// <summary>Destruye el objeto de la pelota que colisionó para eliminarlo de la escena.</summary>
            Destroy(other.gameObject);
        }
    }
}
