using System.Collections.Generic;
using UnityEngine;

public class ParticleCollission : MonoBehaviour
{
    private void Update()
    {
        CheckWithRayCast();
    }
    void CheckWithRayCast()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        float maxDistance = 100f;

        Collider collider = GamePlayManager.instance.Player.GetComponent<Collider>();

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            if (collider ==hit.collider)
            {
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.green);
                Debug.Log("Player is being hit: " + hit.collider.name);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
            }
        }
        else
        {
            Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);
        }
    }
}
