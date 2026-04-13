using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Paramètres du Joueur")]
    public float moveSpeed = 8f;      // Vitesse de déplacement
    public float jumpForce = 15f;     // Force du saut

    [Header("Composants OBLIGATOIRES")]
    public Rigidbody2D rb;            // Glisse ton joueur ici
    public Transform groundCheck;     // Glisse ton objet vide (pieds) ici
    public LayerMask groundLayer;     // Choisis le calque "Sol" ici

    [Header("Infos (Regarde cette case en jouant)")]
    public bool isGrounded;           // Si coché = le joueur touche le sol
    public float groundCheckRadius = 0.2f; // Taille du détecteur de sol

    private float horizontalInput;

    void Update()
    {
        // 1. Touches de déplacement (Q/D ou Flèches)
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // 2. Détection du sol (Vérifie d'abord si tu as bien assigné le groundCheck)
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
        else
        {
            Debug.LogWarning("Attention : La case GroundCheck est vide dans l'Inspecteur !");
        }

        // 3. Saut (Touche Espace)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // On propulse le joueur vers le haut
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            Debug.Log("Saut activé !");
        }
    }

    void FixedUpdate()
    {
        // 4. Déplacement physique
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            Debug.LogWarning("Attention : La case Rb est vide dans l'Inspecteur !");
        }
    }

    // 5. Bonus : Dessine un cercle rouge dans Unity pour t'aider à placer le GroundCheck
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}