using UnityEngine;

public class EndGameScript : MonoBehaviour
{
    public GameObject EndGamePanel;
    
    void Start()
    {
        EndGamePanel.SetActive(false);
    }
    // Cette fonction s'exécute quand quelque chose entre dans le Trigger
    private void OnTriggerEnter(Collider other)
    {
        // On vérifie si l'objet qui entre a bien le tag "Player"
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Le joueur est entré dans la zone !");
            EffectuerAction();
        }
    }

    /*private void OnTriggerExit(Collider other)
    {
        // On vérifie si l'objet qui entre a bien le tag "Player"
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Le joueur est entré dans la zone !");
            TutorialMessage.SetActive(false);
        }
    }*/

    void EffectuerAction()
    {
        EndGamePanel.SetActive(true);
        // Insère ici le code de ce que tu veux faire
        // Exemple : désactiver un objet, changer une couleur, etc.
    }
}