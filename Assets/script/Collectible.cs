using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Paramètres de l'objet")]
    public int valeur = 1; // Utile plus tard si tu veux compter les pièces ou les points

    // Cette fonction s'active automatiquement quand un objet rentre dans la zone
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // On vérifie si l'objet qui nous touche a le Tag "Player" (le Joueur)
        if (collision.CompareTag("Player"))
        {
            // Affiche un message dans la console pour vérifier que ça marche
            Debug.Log("J'ai ramassé un objet !");

            // Détruit l'objet de la scène (il disparaît)
            Destroy(gameObject);
            
            // Plus tard, c'est ici que tu pourras rajouter du code pour 
            // augmenter un score, jouer un son, ou ouvrir une porte !
        }
    }
}