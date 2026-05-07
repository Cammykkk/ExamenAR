using TMPro;
using UnityEngine;

/// <summary>
/// Controlador principal del juego en realidad aumentada.
/// Gestiona el spawn de objetos lanzables, la puntuación y la lógica de juego.
/// </summary>
public class ARGameManager : MonoBehaviour
{
    [Header("Prefabs")]
    /// <summary>Prefab de la bala que se instanciará al disparar.</summary>
    public GameObject bullet;
    /// <summary>Prefab de la pelota que se instanciará al lanzar.</summary>
    public GameObject ball;

    [Header("UI")]
    /// <summary>Texto en pantalla que muestra la puntuación actual del jugador.</summary>
    public TextMeshProUGUI counterText;
    /// <summary>Botón de la interfaz para disparar una bala.</summary>
    public GameObject btnBullet;
    /// <summary>Botón de la interfaz para lanzar una pelota.</summary>
    public GameObject btnBall;
    /// <summary>Botón de la interfaz para reiniciar la puntuación.</summary>
    public GameObject btnRefresh;

    /// <summary>Fuerza inicial aplicada a los objetos lanzables (bala/pelota).</summary>
    public float bulletForce = 10f;

    /// <summary>Referencia a la cámara principal de la escena (cámara AR).</summary>
    private Camera arCamera;

    /// <summary>Contador interno que acumula la puntuación del jugador.</summary>
    private int counter = 0;

    /// <summary>Referencia al objeto lanzable actualmente activo en la escena.</summary>
    private GameObject currentThrowable;

    /// <summary>
    /// Se ejecuta al iniciar el juego. Obtiene la cámara AR y actualiza el texto de puntuación inicial.
    /// </summary>
    private void Start()
    {
        /// <summary>Asigna la cámara principal del juego a la variable arCamera.</summary>
        arCamera = Camera.main;

        /// <summary>Verifica que el texto de puntuación exista para evitar errores de referencia nula.</summary>
        if(counterText != null)
            /// <summary>Establece el texto inicial de puntuación en "Puntuacion: 0".</summary>
            counterText.text = "Puntuacion: 0";
    }

    /// <summary>
    /// Suma o resta puntos al contador según el valor recibido y actualiza la UI.
    /// </summary>
    /// <param name="hitValue">Valor entero a añadir (positivo suma, negativo resta).</param>
    public void CountColissions(int hitValue)
    {
        /// <summary>Acumula el valor recibido en el contador de puntuación.</summary>
        counter = counter + hitValue;

        /// <summary>Refresca el texto de la UI para reflejar la nueva puntuación.</summary>
        UpdateCounterText();
    }

    /// <summary>
    /// Actualiza el texto en pantalla con la puntuación actual formateada.
    /// </summary>
    public void UpdateCounterText()
    {
        /// <summary>Verifica que el componente de texto exista antes de modificarlo.</summary>
        if (counterText != null)
            /// <summary>Asigna el texto con el formato "Puntuacion: [valor]" usando interpolación de cadenas.</summary>
            counterText.text = $"Puntuacion: {counter.ToString()}";
    }

    /// <summary>
    /// Reinicia el contador de puntuación a cero.
    /// </summary>
    public void ResetCounter()
    {
        /// <summary>Establece el contador en 0 para reiniciar la partida.</summary>
        counter = 0;
    }

    /// <summary>
    /// Instancia una bala delante de la cámara y la impulsa hacia adelante.
    /// Si ya existe un objeto lanzable, lo destruye primero.
    /// </summary>
    public void SpawnBullet()
    {
        /// <summary>Verifica si ya hay un objeto lanzable activo para evitar duplicados.</summary>
        if (currentThrowable != null)
        {
            /// <summary>Destruye el objeto lanzable actual antes de crear uno nuevo.</summary>
            DestroyBullet();
        }

        /// <summary>Crea un rayo desde el centro exacto de la vista de la cámara (0.5, 0.5) hacia adelante.</summary>
        Ray ray = arCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, -0.5f));

        /// <summary>La posición de spawn será el origen del rayo (justo delante de la cámara).</summary>
        Vector3 spawnPosition = ray.origin;

        /// <summary>Instancia el prefab de la bala en la posición calculada sin rotación.</summary>
        currentThrowable = Instantiate(bullet, spawnPosition, Quaternion.identity);

        /// <summary>Obtiene el componente Rigidbody de la bala recién instanciada para aplicar física.</summary>
        Rigidbody rb = currentThrowable.GetComponent<Rigidbody>();

        /// <summary>Aplica una velocidad lineal en la dirección del rayo multiplicada por la fuerza configurada.</summary>
        rb.linearVelocity = ray.direction * bulletForce;
    }

    /// <summary>
    /// Destruye el objeto lanzable actual (bala) y limpia la referencia.
    /// </summary>
    public void DestroyBullet()
    {
        /// <summary>Elimina el objeto currentThrowable de la escena usando el motor de Unity.</summary>
        Destroy(currentThrowable);

        /// <summary>Establece la referencia a null para indicar que ya no hay objeto activo.</summary>
        currentThrowable = null;
    }

    /// <summary>
    /// Instancia una pelota delante de la cámara y la impulsa hacia adelante.
    /// Si ya existe un objeto lanzable, lo destruye primero.
    /// </summary>
    public void SpawnBall()
    {
        /// <summary>Verifica si ya hay un objeto lanzable activo para evitar duplicados.</summary>
        if (currentThrowable != null)
        {
            /// <summary>Destruye el objeto lanzable actual antes de crear uno nuevo.</summary>
            DestroyBall();
        }

        /// <summary>Crea un rayo desde el centro exacto de la vista de la cámara hacia adelante.</summary>
        Ray ray = arCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, -0.5f));

        /// <summary>La posición de spawn será el origen del rayo.</summary>
        Vector3 spawnPosition = ray.origin;

        /// <summary>Instancia el prefab de la pelota en la posición calculada sin rotación.</summary>
        currentThrowable = Instantiate(ball, spawnPosition, Quaternion.identity);

        /// <summary>Obtiene el componente Rigidbody de la pelota recién instanciada.</summary>
        Rigidbody rb = currentThrowable.GetComponent<Rigidbody>();

        /// <summary>Aplica velocidad lineal en la dirección del rayo multiplicada por la fuerza configurada.</summary>
        rb.linearVelocity = ray.direction * bulletForce;
    }

    /// <summary>
    /// Destruye el objeto lanzable actual (pelota) y limpia la referencia.
    /// </summary>
    public void DestroyBall()
    {
        /// <summary>Elimina el objeto currentThrowable de la escena.</summary>
        Destroy(currentThrowable);

        /// <summary>Establece la referencia a null para indicar que ya no hay objeto activo.</summary>
        currentThrowable = null;
    }
}
