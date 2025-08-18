using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ArrowMove : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 3.0f;   // ajusta la velocidad aquí
    public bool cameraRelative = true; // mueve según la cámara o en ejes mundo

    [Header("Salto/Gravedad")]
    public float jumpHeight = 0.6f;  // “brinca poquito”
    public float gravity = -9.81f;

    [Header("Opcional")]
    public Transform cam; // arrastra tu Main Camera si usarás cameraRelative

    private CharacterController cc;
    private float yVelocity = 0f;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
    }

    void Update()
    {
        // flechas (y también soporta WASD, pero sin rotar cámara ni personaje)
        float h = 0f, v = 0f;
        if (Input.GetKey(KeyCode.LeftArrow))  h -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) h += 1f;
        if (Input.GetKey(KeyCode.UpArrow))    v += 1f;
        if (Input.GetKey(KeyCode.DownArrow))  v -= 1f;

        Vector3 dir;
        if (cameraRelative && cam != null)
        {
            // mueve en el plano XZ relativo a la cámara (pero sin rotarla)
            Vector3 fwd = cam.forward; fwd.y = 0f; fwd.Normalize();
            Vector3 right = cam.right; right.y = 0f; right.Normalize();
            dir = (right * h + fwd * v);
        }
        else
        {
            // mueve en ejes globales (X/Z)
            dir = new Vector3(h, 0f, v);
        }

        dir = Vector3.ClampMagnitude(dir, 1f) * moveSpeed;

        // salto simple
        if (cc.isGrounded)
        {
            if (yVelocity < 0f) yVelocity = -2f; // pegado al piso
            if (Input.GetKeyDown(KeyCode.Space))
                yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = dir + Vector3.up * yVelocity;
        cc.Move(velocity * Time.deltaTime);
    }
}
