using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float VelocidadInput = 5f; // Velocidad de movimiento del jugador

    [Header("Referencia al personaje")]
    public Transform personaje; // Referencia al transform del personaje

    [HideInInspector] public Vector2 direccionMovimiento; // Dirección de movimiento del jugador

    private Rigidbody2D rb; // Referencia al Rigidbody2D del jugador
    private InputAction moveAction; // Acción de movimiento del jugador

    // Control de red para no saturar la red
    private Vector2 ultimaPosicionEnviada = new Vector2(-9999f, -9999f);
    private float umbralMovimiento = 0.01f; // Distancia mínima para enviar actualización

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Configuración del nuevo Input System de Unity
        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Start()
    {
        // Transmitir posición inicial al arrancar
        TransmitirMovimientoRed(forzar: true);
    }

    private void Update()
    {
        // Obtener la dirección de movimiento desde el Input System
        direccionMovimiento = moveAction.ReadValue<Vector2>();

        // Fallback si no hay Rigidbody2D
        if (rb == null && direccionMovimiento != Vector2.zero)
        {
            transform.Translate((Vector3)direccionMovimiento * VelocidadInput * Time.deltaTime);
        }

        // Transmitir posición por red si el jugador se ha movido
        TransmitirMovimientoRed();
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            // Mover el personaje usando Rigidbody2D (compatible con Unity 6 y versiones anteriores)
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = direccionMovimiento * VelocidadInput;
#else
            rb.velocity = direccionMovimiento * VelocidadInput;
#endif
        }
    }

    /// <summary>
    /// Envía las coordenadas actuales a SignalR solo si el personaje se movió
    /// </summary>
    private async void TransmitirMovimientoRed(bool forzar = false)
    {
        Vector2 posicionActual = rb != null ? rb.position : (Vector2)transform.position;

        if (forzar || Vector2.Distance(posicionActual, ultimaPosicionEnviada) > umbralMovimiento)
        {
            ultimaPosicionEnviada = posicionActual;
            string direccionTexto = ObtenerDireccionTexto(direccionMovimiento);

            if (NetworkManager.Instance != null)
            {
                await NetworkManager.Instance.SendMovement(posicionActual, direccionTexto);
            }
        }
    }

    private string ObtenerDireccionTexto(Vector2 dir)
    {
        if (dir.y > 0.1f) return "up";
        if (dir.y < -0.1f) return "down";
        if (dir.x < -0.1f) return "left";
        if (dir.x > 0.1f) return "right";
        return "down";
    }
}