using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterControllerFPS : MonoBehaviour
{
    //Assingables
    public Transform playerCam;
    public Transform orientation;
    public Transform wandOrientation;
    public Transform rayCastOrientation;

    //Other
    private Rigidbody rb;

    //Rotation and look
    private float xRotation;
    private float sensitivity = 50f;
    private float sensMultiplier = 1f;

    //Movement
    public float moveSpeed = 4500;
    public float maxSpeed = 20;
    public bool grounded;
    public LayerMask whatIsGround;

    public float counterMovement = 0.175f;
    private float threshold = 0.01f;
    public float maxSlopeAngle = 35f;

    //Crouch & Slide
    private Vector3 crouchScale = new Vector3(1, 0.5f, 1);
    private Vector3 playerScale;
    public float slideForce = 400;
    public float slideCounterMovement = 0.2f;

    //Jumping
    private bool readyToJump = true;
    private float jumpCooldown = 0.25f;
    public float jumpForce = 550f;

    //Input
    float x, y;
    bool jumping, sprinting, crouching;

    //Sliding
    private Vector3 normalVector = Vector3.up;
    private Vector3 wallNormalVector;

    //Wallrunning
    public LayerMask whatIsWall;
    public float wallRunForce = 200f;
    public float maxWallRunTime = 2f;
    public float wallRunTimer;
    public float wallJumpForce = 550f;
    public float wallCheckDistance = 0.6f;
    public float minWallRunHeight = 1.0f;
    private bool wallRunning = false;
    private bool wallRight = false;
    private bool wallLeft = false;
    private string currentWallType = ""; // Type du mur détecté (RedWall ou BlueWall)

    //UI
    public bool levelSelectorOpen = false;

    //Wands
    public WandUpdater WandOptions;
    public GameObject activeWand; //IceWand by default
    public GameObject iceWand;
    public GameObject fireWand;
    public GameObject windWand;

    //SwingShot
    public SwingShot swingShotScript;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        playerScale = transform.localScale;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        EnsureWandUpdater();
        EnsureCamera();
    }

    private void FixedUpdate()
    {
        Movement();
        WallRunningMovement();
    }

    private void Update()
    {
        if (playerCam == null)
            EnsureCamera();
        if (WandOptions == null)
            EnsureWandUpdater();

        HandleWandSwitch();
        MyInput();
        Look();
        CheckForWall();
        WallRunInput();
        DisableMouse();
    }

    /// <summary>
    /// Find user input. Should put this in its own class but im lazy
    /// </summary>
    private void MyInput()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        jumping = Input.GetButton("Jump");
        crouching = Input.GetKey(KeyCode.LeftControl);

        //Crouching
        if (Input.GetKeyDown(KeyCode.LeftControl))
            StartCrouch();
        if (Input.GetKeyUp(KeyCode.LeftControl))
            StopCrouch();
    }

    private void StartCrouch()
    {
        transform.localScale = crouchScale;
        transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
        if (rb.linearVelocity.magnitude > 0.5f)
        {
            if (grounded)
            {
                rb.AddForce(orientation.transform.forward * slideForce);
            }
        }
    }

    private void StopCrouch()
    {
        transform.localScale = playerScale;
        transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
    }

    private void Movement()
    {
        if (swingShotScript != null && swingShotScript.IsSwinging())
            return;

        //Extra gravity
        rb.AddForce(Vector3.down * Time.deltaTime * 10);

        //Find actual velocity relative to where player is looking
        Vector2 mag = FindVelRelativeToLook();
        float xMag = mag.x, yMag = mag.y;

        //Counteract sliding and sloppy movement
        CounterMovement(x, y, mag);

        //If holding jump && ready to jump, then jump
        if (readyToJump && jumping) Jump();

        //Set max speed
        float maxSpeed = this.maxSpeed;

        //If sliding down a ramp, add force down so player stays grounded and also builds speed
        if (crouching && grounded && readyToJump)
        {
            rb.AddForce(Vector3.down * Time.deltaTime * 3000);
            return;
        }

        //If speed is larger than maxspeed, cancel out the input so you don't go over max speed
        if (x > 0 && xMag > maxSpeed) x = 0;
        if (x < 0 && xMag < -maxSpeed) x = 0;
        if (y > 0 && yMag > maxSpeed) y = 0;
        if (y < 0 && yMag < -maxSpeed) y = 0;

        //Some multipliers
        float multiplier = 1f, multiplierV = 1f;

        // Movement in air
        if (!grounded)
        {
            multiplier = 0.5f;
            multiplierV = 0.5f;
        }

        // Movement while sliding
        if (grounded && crouching) multiplierV = 0f;

        //Apply forces to move player
        rb.AddForce(orientation.transform.forward * y * moveSpeed * Time.deltaTime * multiplier * multiplierV);
        rb.AddForce(orientation.transform.right * x * moveSpeed * Time.deltaTime * multiplier);
    }

    private void Jump()
    {
        if (grounded && readyToJump)
        {
            readyToJump = false;

            //Add jump forces
            rb.AddForce(Vector2.up * jumpForce * 1.5f);
            rb.AddForce(normalVector * jumpForce * 0.5f);

            //If jumping while falling, reset y velocity.
            Vector3 vel = rb.linearVelocity;
            if (rb.linearVelocity.y < 0.5f)
                rb.linearVelocity = new Vector3(vel.x, 0, vel.z);
            else if (rb.linearVelocity.y > 0)
                rb.linearVelocity = new Vector3(vel.x, vel.y / 2, vel.z);

            Invoke(nameof(ResetJump), jumpCooldown);
        }
        // Wall jump
        else if (wallRunning && readyToJump)
        {
            readyToJump = false;

            // Wall jump direction
            Vector3 wallJumpDirection = Vector3.up + (wallRight ? -orientation.right : orientation.right) * 0.5f;

            // Add jump forces
            rb.AddForce(Vector2.up * jumpForce * 1.5f);
            rb.AddForce(wallJumpDirection * wallJumpForce * 1.5f);

            // Reset velocity and add wall jump force
            Vector3 vel = rb.linearVelocity;
            rb.linearVelocity = new Vector3(vel.x, 0, vel.z);

            wallRunning = false;

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private float desiredX;
    private void Look()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.fixedDeltaTime * sensMultiplier;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.fixedDeltaTime * sensMultiplier;

        // Find current look rotation
        Vector3 camRotation = playerCam.transform.localRotation.eulerAngles;
        desiredX = camRotation.y + mouseX;

        // Rotate camera along X (up/down) and Y (left/right)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Perform the camera rotation
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);

        // Update the orientation X rotation to match the player's camera Y rotation
        orientation.transform.localRotation = Quaternion.Euler(0, desiredX, 0);
        wandOrientation.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        rayCastOrientation.rotation = playerCam.rotation;

        // Tilt camera when wallrunning
        if (wallRunning)
        {
            float tilt = wallRight ? 5f : -5f;
            playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, tilt);
        }
    }

    private void CounterMovement(float x, float y, Vector2 mag)
    {
        if (!grounded || jumping) return;

        //Slow down sliding
        if (crouching)
        {
            rb.AddForce(moveSpeed * Time.deltaTime * -rb.linearVelocity.normalized * slideCounterMovement);
            return;
        }

        //Counter movement
        if (Mathf.Abs(mag.x) > threshold && Mathf.Abs(x) < 0.05f || (mag.x < -threshold && x > 0) || (mag.x > threshold && x < 0))
        {
            rb.AddForce(moveSpeed * orientation.transform.right * Time.deltaTime * -mag.x * counterMovement);
        }
        if (Mathf.Abs(mag.y) > threshold && Mathf.Abs(y) < 0.05f || (mag.y < -threshold && y > 0) || (mag.y > threshold && y < 0))
        {
            rb.AddForce(moveSpeed * orientation.transform.forward * Time.deltaTime * -mag.y * counterMovement);
        }

        //Limit diagonal running. This will also cause a full stop if sliding fast and un-crouching, so not optimal.
        if (Mathf.Sqrt((Mathf.Pow(rb.linearVelocity.x, 2) + Mathf.Pow(rb.linearVelocity.z, 2))) > maxSpeed)
        {
            float fallspeed = rb.linearVelocity.y;
            Vector3 n = rb.linearVelocity.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(n.x, fallspeed, n.z);
        }
    }

    /// <summary>
    /// Find the velocity relative to where the player is looking
    /// Useful for vectors calculations regarding movement and limiting movement
    /// </summary>
    /// <returns></returns>
    public Vector2 FindVelRelativeToLook()
    {
        float lookAngle = orientation.transform.eulerAngles.y;
        float moveAngle = Mathf.Atan2(rb.linearVelocity.x, rb.linearVelocity.z) * Mathf.Rad2Deg;

        float u = Mathf.DeltaAngle(lookAngle, moveAngle);
        float v = 90 - u;

        float magnitue = rb.linearVelocity.magnitude;
        float yMag = magnitue * Mathf.Cos(u * Mathf.Deg2Rad);
        float xMag = magnitue * Mathf.Cos(v * Mathf.Deg2Rad);

        return new Vector2(xMag, yMag);
    }

    private bool IsFloor(Vector3 v)
    {
        float angle = Vector3.Angle(Vector3.up, v);
        return angle < maxSlopeAngle;
    }

    private bool cancellingGrounded;

    /// <summary>
    /// Handle ground detection
    /// </summary>
    private void OnCollisionStay(Collision other)
    {
        //Make sure we are only checking for walkable layers
        int layer = other.gameObject.layer;
        if (whatIsGround != (whatIsGround | (1 << layer))) return;

        //Iterate through every collision in a physics update
        for (int i = 0; i < other.contactCount; i++)
        {
            Vector3 normal = other.contacts[i].normal;
            //FLOOR
            if (IsFloor(normal))
            {
                grounded = true;
                cancellingGrounded = false;
                normalVector = normal;
                CancelInvoke(nameof(StopGrounded));
            }
        }

        //Invoke ground/wall cancel, since we can't check normals with CollisionExit
        float delay = 3f;
        if (!cancellingGrounded)
        {
            cancellingGrounded = true;
            Invoke(nameof(StopGrounded), Time.deltaTime * delay);
        }
    }

    private void StopGrounded()
    {
        grounded = false;
    }

    /// <summary>
    /// Wallrunning functions
    /// </summary>
    private void CheckForWall()
    {
        RaycastHit hitRight;
        RaycastHit hitLeft;

        wallRight = Physics.Raycast(transform.position, orientation.right, out hitRight, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out hitLeft, wallCheckDistance, whatIsWall);

        // Déterminer le type de mur touché
        if (wallRight)
        {
            currentWallType = hitRight.collider.gameObject.tag;
        }
        else if (wallLeft)
        {
            currentWallType = hitLeft.collider.gameObject.tag;
        }
        else
        {
            currentWallType = "";
        }

        // Stop wallrunning if grounded
        if (grounded && wallRunning)
        {
            StopWallRun();
        }
    }

    private void WallRunInput()
    {
        // Check if we can start wallrunning
        if ((wallLeft || wallRight) && y > 0 && AboveGround() && !grounded)
        {
            // Vérifier si le joueur a la bonne baguette pour ce mur
            if (CanWallRunOnCurrentWall())
            {
                if (!wallRunning)
                    StartWallRun();
            }
            else
            {
                // Arrêter le wallrun si la mauvaise baguette est équipée
                if (wallRunning)
                    StopWallRun();
            }
        }
        else
        {
            if (wallRunning)
                StopWallRun();
        }
    }

    /// <summary>
    /// Vérifie si le joueur peut faire du wallrun sur le mur actuel selon la baguette équipée
    /// </summary>
    /// <returns>True si la bonne baguette est équipée pour ce mur</returns>
    private bool CanWallRunOnCurrentWall()
    {
        // Vérifier selon le tag du mur
        if (currentWallType == "RedWall")
        {
            // Mur rouge = baguette de feu requise
            return activeWand == fireWand;
        }
        else if (currentWallType == "BlueWall")
        {
            // Mur bleu = baguette de glace requise
            return activeWand == iceWand;
        }

        // Si le mur n'a pas de tag spécifique, autoriser le wallrun par défaut
        return true;
    }

    private void StartWallRun()
    {
        wallRunning = true;
        wallRunTimer = maxWallRunTime;

        // Reset y velocity for smooth wallrun start

    }

    private void StopWallRun()
    {
        wallRunning = false;

        // Reset camera tilt
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);
    }

    private void WallRunningMovement()
    {
        if (!wallRunning) return;

        // Reset y velocity to stay on wall
        rb.AddForce(Vector3.down * Time.deltaTime * 50); // Small downward force to stick to wall

        // Forward force
        if (y > 0)
            rb.AddForce(orientation.forward * y * wallRunForce * Time.deltaTime);

        // Push player towards wall
        Vector3 wallPush = wallRight ? -orientation.right : orientation.right;
        rb.AddForce(wallPush * wallRunForce * 0.5f * Time.deltaTime);

        // Decrease wallrun timer
        wallRunTimer -= Time.deltaTime;

        // Stop wallrun if timer runs out
        if (wallRunTimer <= 0)
        {
            StopWallRun();
        }
    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minWallRunHeight, whatIsGround);
    }

    private void EnsureCamera()
    {
        // Already has a camera? Great.
        if (playerCam != null)
            return;

        // Try to find one in the scene
        Camera foundCam = Camera.main; // This finds the camera tagged "MainCamera"
        if (foundCam != null)
        {
            playerCam = foundCam.transform;
            return;
        }
    }

    private void EnsureWandUpdater()
    {
        if (WandOptions != null)
            return;

        var findWandOptions = GameObject.FindGameObjectWithTag("WandInventoryManager").GetComponent<WandUpdater>();
        if (findWandOptions != null)
        {
            WandOptions = findWandOptions;
            return;
        }
    }

    private void DisableMouse()
    {

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            levelSelectorOpen = !levelSelectorOpen;
            if (levelSelectorOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                SceneManager.LoadScene("LevelSelector", LoadSceneMode.Additive);
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                SceneManager.UnloadSceneAsync("LevelSelector");
            }
        }
    }

    private void WandSwap(int wand)
    {
        if (WandOptions.wands[wand] == true)
        {
            switch (wand)
            {
                case 0:
                    activeWand.gameObject.SetActive(false);
                    iceWand.gameObject.SetActive(true);
                    activeWand = iceWand;
                    // Synchroniser avec SwingShot
                    if (swingShotScript != null)
                        swingShotScript.activeWand = activeWand;
                    break;
                case 1:
                    activeWand.gameObject.SetActive(false);
                    fireWand.gameObject.SetActive(true);
                    activeWand = fireWand;
                    // Synchroniser avec SwingShot
                    if (swingShotScript != null)
                        swingShotScript.activeWand = activeWand;
                    break;
                case 2:
                    //activeWand.gameObject.SetActive(false);
                    //activeWand = windWand;
                    //windWand.gameObject.SetActive(true);
                    // Synchroniser avec SwingShot
                    //if (swingShotScript != null)
                    //    swingShotScript.activeWand = activeWand;
                    break;
                default:
                    break;
            }
        }
    }

    private void HandleWandSwitch()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            WandSwap(0);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            WandSwap(1);
        }
        else if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            WandSwap(2);
        }
    }
}