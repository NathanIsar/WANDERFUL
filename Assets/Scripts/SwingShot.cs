using UnityEngine;
using UnityEngine.InputSystem;

public class SwingShot : MonoBehaviour
{
    [Header("References")]
    public Transform playerCam;
    public Transform orientation;
    public LineRenderer ropeRenderer;
    public Transform ropeOrigin; 

    [Header("Detection")]
    public LayerMask swingSphereLayers;
    public float maxSwingDistance = 30f;
    public float minSwingDistance = 3f;

    [Header("Swing Physics")]
    private float swingForce = 1200f;
    private float jumpReleaseForce = 10f;
    private float ropeDrag = 0.3f;
    private float upwardSwingForce = 800f;
    private bool disableGroundCollisionDetach = true;

    [Header("Rope Settings")]
    [Range(0.5f, 2.0f)]
    public float ropeLengthMultiplier = 0.5f; //1.0 = longueur exacte, < 1.0 = plus court, > 1.0 = plus long

    [Header("Wand System")]
    public GameObject activeWand;
    public GameObject iceWand;
    public GameObject fireWand;

    // Private variables
    private Rigidbody rb;
    private SpringJoint springJoint;
    private Vector3 swingPoint;
    private bool isSwinging = false;
    private float originalDrag;
    private GameObject currentSwingSphere;

    [Header("UI Feedback")]
    [SerializeField] private HitmarkerController hitmarkerControllerRef;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        originalDrag = rb.linearDamping;

        EnsureHitmarker();

        if (ropeOrigin == null)
            ropeOrigin = playerCam;

        if (ropeRenderer != null)
        {
            ropeRenderer.positionCount = 0;
        }
    }

    void Update()
    {
        HandleSwingShooting();
        HandleSwingRelease();

        if (isSwinging)
        {
            DrawRope();
            HandleSwingingMovement();
        }
        EnsureHitmarker();
    }

    void HandleSwingShooting()
    {

        if (isSwinging)
            return;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Ray ray = new Ray(playerCam.position, playerCam.forward);
            Debug.DrawRay(playerCam.position, playerCam.forward * maxSwingDistance, Color.red, 2f);
            Debug.Log("Tentative de swing - LayerMask: " + swingSphereLayers.value);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxSwingDistance, swingSphereLayers))
            {
                float distanceToTarget = Vector3.Distance(ropeOrigin.position, hit.point);

                if (distanceToTarget < minSwingDistance)
                {
                    Debug.Log("Trop proche pour swinger!");
                    return;
                }

                string sphereTag = hit.collider.gameObject.tag;
                if (!CanSwingOnSphere(sphereTag))
                {
                    Debug.Log("Mauvaise baguette pour cette sphère!");
                    return;
                }

                swingPoint = hit.point;
                currentSwingSphere = hit.collider.gameObject;
                AttachSwing(swingPoint);
                Debug.Log("Swing attaché à " + sphereTag);
            }
        }
    }

    void AttachSwing(Vector3 attachPoint)
    {
        springJoint = gameObject.AddComponent<SpringJoint>();
        springJoint.autoConfigureConnectedAnchor = false;
        springJoint.connectedAnchor = attachPoint;

        float distanceFromPoint = Vector3.Distance(transform.position, attachPoint);

        springJoint.maxDistance = distanceFromPoint * ropeLengthMultiplier;
        springJoint.minDistance = distanceFromPoint * 0.1f;

        if (hitmarkerControllerRef != null)
            hitmarkerControllerRef.ShowHitmarker();

        springJoint.spring = 10f;     
        springJoint.damper = 2f;      
        springJoint.massScale = 2.5f; 

        springJoint.enableCollision = true;
        springJoint.breakForce = Mathf.Infinity;
        rb.useGravity = true;

        isSwinging = true;
        rb.linearDamping = ropeDrag;

        Vector3 initialPush = rb.linearVelocity.magnitude > 1f ? rb.linearVelocity.normalized : playerCam.forward;
        initialPush.y = 0;
        rb.AddForce(initialPush * 20f, ForceMode.Impulse); 

        if (ropeRenderer != null)
        {
            ropeRenderer.positionCount = 2;
        }
    }

    void HandleSwingingMovement()
    {
        if (springJoint == null) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        float currentDistance = Vector3.Distance(transform.position, swingPoint);
        float ropeStretch = currentDistance / springJoint.maxDistance;

        Vector3 horizontalDirection = orientation.right * horizontal;

        Vector3 forwardDirection = orientation.forward * vertical;

        Vector3 moveDirection = horizontalDirection + forwardDirection;
        moveDirection.y = 0;

        if (moveDirection.magnitude > 0.1f)
        {
            rb.AddForce(moveDirection.normalized * swingForce * Time.deltaTime, ForceMode.Force);
        }

        if (vertical > 0.1f)
        {
            Vector3 upwardDirection = Vector3.up;
            float baseUpwardForce = upwardSwingForce * vertical;

            if (ropeStretch > 0.5f)
            {
                float stretchBonus = (ropeStretch - 0.7f) / 0.3f; 
                baseUpwardForce *= (1f + stretchBonus * 2f);

                Vector3 towardsAttachPoint = (swingPoint - transform.position).normalized;
                rb.AddForce(towardsAttachPoint * upwardSwingForce * 0.5f * vertical * Time.deltaTime, ForceMode.Force);
            }

            rb.AddForce(upwardDirection * baseUpwardForce * Time.deltaTime, ForceMode.Force);
        }

        Vector3 perpDirection = Vector3.Cross(orientation.forward, Vector3.up).normalized;
        if (horizontal != 0)
        {
            rb.AddForce(perpDirection * horizontal * swingForce * 0.5f * Time.deltaTime, ForceMode.Force);
        }
    }

    void HandleSwingRelease()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && springJoint != null)
        {
            DetachSwing();
        }
    }

    void DetachSwing()
    {
        if (springJoint != null)
        {
            Destroy(springJoint);
        }

        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 releaseDirection = currentVelocity.normalized;

        releaseDirection.y = Mathf.Max(releaseDirection.y, 0.5f);
        releaseDirection = releaseDirection.normalized;

        float currentSpeed = currentVelocity.magnitude;
        float jumpMultiplier = Mathf.Clamp(currentSpeed / 10f, 1f, 2f)*2f; 

        rb.AddForce(releaseDirection * jumpReleaseForce * jumpMultiplier, ForceMode.Impulse);

        isSwinging = false;
        rb.linearDamping = originalDrag;
        currentSwingSphere = null;

        if (ropeRenderer != null)
        {
            ropeRenderer.positionCount = 0;
        }

        Debug.Log($"Swing détaché avec vitesse {currentSpeed:F2} et multiplicateur {jumpMultiplier:F2}");
    }

    void DrawRope()
    {
        if (ropeRenderer == null || !isSwinging) return;
        ropeRenderer.SetPosition(0, ropeOrigin.position);
        ropeRenderer.SetPosition(1, swingPoint);
    }

    bool CanSwingOnSphere(string sphereTag)
    {
        if (sphereTag == "RedSwingSphere" || sphereTag == "RedWall")
        {
            return activeWand == fireWand;
        }
        else if (sphereTag == "BlueSwingSphere" || sphereTag == "BlueWall")
        {
            return activeWand == iceWand;
        }

        return true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (disableGroundCollisionDetach)
            return;

        if (isSwinging)
        {
            DetachSwing();
        }
    }

    public bool IsSwinging()
    {
        return isSwinging;
    }

    public void ForceStopSwing()
    {
        if (isSwinging)
        {
            if (springJoint != null)
            {
                Destroy(springJoint);
            }

            isSwinging = false;
            rb.linearDamping = originalDrag;
            currentSwingSphere = null;

            if (ropeRenderer != null)
            {
                ropeRenderer.positionCount = 0;
            }
        }
    }


    private void EnsureHitmarker()
    {
        if (hitmarkerControllerRef != null)
            return;

        var hitmarkerController = GameObject.FindGameObjectWithTag("HitMarker").GetComponent<HitmarkerController>();
        if (hitmarkerController != null)
        {
            hitmarkerControllerRef = hitmarkerController;
            return;
        }
    }
}