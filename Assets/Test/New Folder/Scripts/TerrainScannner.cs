using UnityEngine;

public class TerrainScannner : MonoBehaviour
{
    public GameObject terrianScannerPrefab;
    public float duration = 10f;
    public float size = 500f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SphereTerrianScanner();
        }
    }

    private void SphereTerrianScanner()
    {
        GameObject terrianScanner = Instantiate(terrianScannerPrefab, gameObject.transform.position, Quaternion.identity) as GameObject;
        ParticleSystem terrianScannerPS = terrianScanner.transform.GetChild(0).GetComponent<ParticleSystem>();

        if (terrianScanner != null)
        {
            var main = terrianScannerPS.main;
            main.startLifetime = duration;
            main.startSize = size;
        }
        else
        {
            Debug.Log("First child dosn't have PS");
        }

        Destroy(terrianScanner, duration + 1);
    }
}
