using UnityEngine;

public class ParticleCollission : MonoBehaviour
{

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("Object Detected: " + other.gameObject.name);
    }
}
