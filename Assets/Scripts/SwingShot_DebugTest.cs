using UnityEngine;
using UnityEngine.InputSystem;

public class SwingShot_DebugTest : MonoBehaviour
{
    [Header("Config à tester")]
    public Transform playerCam;
    public LayerMask swingSphereLayers;
    public float maxSwingDistance = 25f;

    [Header("Résultats du test (lecture seule)")]
    public bool raycastHitSomething = false;
    public string hitObjectName = "";
    public string hitObjectTag = "";
    public string hitObjectLayer = "";
    public float hitDistance = 0f;

    void Update()
    {
        TestRaycast();

        // Afficher les infos dans la console quand on clique
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Debug.Log("=== TEST DE CLIC ===");
            Debug.Log($"Raycast Hit Something: {raycastHitSomething}");

            if (raycastHitSomething)
            {
                Debug.Log($" Objet touché: {hitObjectName}");
                Debug.Log($"Tag: {hitObjectTag}");
                Debug.Log($" Layer: {hitObjectLayer}");
                Debug.Log($" Distance: {hitDistance:F2}");

                // Vérifier les problèmes courants
                if (hitObjectTag != "RedSwingSphere" && hitObjectTag != "BlueSwingSphere")
                {
                    Debug.LogWarning(" Le tag n'est pas RedSwingSphere ou BlueSwingSphere!");
                }

                if (hitDistance < 3f)
                {
                    Debug.LogWarning(" Trop proche! Distance minimum: 3 unités");
                }

                if (hitDistance > maxSwingDistance)
                {
                    Debug.LogWarning(" Trop loin! Distance maximum: " + maxSwingDistance);
                }
            }
            else
            {
                Debug.LogError(" Rien n'a été touché par le raycast!");
                Debug.LogError("Vérifiez:");
                Debug.LogError("1. Le layer mask inclut bien 'SwingSphere'");
                Debug.LogError("2. Les sphères ont le layer 'SwingSphere'");
                Debug.LogError("3. Vous visez bien une sphère");
                Debug.LogError("4. La distance est < " + maxSwingDistance);
            }

            Debug.Log("===================");
        }
    }

    void TestRaycast()
    {
        if (playerCam == null)
        {
            Debug.LogError("Player Cam n'est pas assigné!");
            return;
        }

        Ray ray = new Ray(playerCam.position, playerCam.forward);
        RaycastHit hit;

        raycastHitSomething = Physics.Raycast(ray, out hit, maxSwingDistance, swingSphereLayers);

        if (raycastHitSomething)
        {
            hitObjectName = hit.collider.gameObject.name;
            hitObjectTag = hit.collider.gameObject.tag;
            hitObjectLayer = LayerMask.LayerToName(hit.collider.gameObject.layer);
            hitDistance = Vector3.Distance(playerCam.position, hit.point);
        }
        else
        {
            hitObjectName = "Rien";
            hitObjectTag = "Rien";
            hitObjectLayer = "Rien";
            hitDistance = 0f;
        }
    }

    // Dessine le rayon dans la Scene view
    void OnDrawGizmos()
    {
        if (playerCam == null) return;

        // Dessiner le rayon
        if (raycastHitSomething)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(playerCam.position, playerCam.forward * hitDistance);
            Gizmos.DrawSphere(playerCam.position + playerCam.forward * hitDistance, 0.3f);
        }
        else
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(playerCam.position, playerCam.forward * maxSwingDistance);
        }
    }
}