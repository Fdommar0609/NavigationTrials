using UnityEngine;

namespace YourNamespaceHere
{
    /// <summary>
    /// Movimiento 3D en tercera persona estilo plataformas PS1 (Crash Bandicoot).
    /// Controla el Animator cambiando de estado por nombre (sin parámetros ni transiciones).
    /// Controles (Input Manager clásico): WASD/flechas, Shift = correr (por defecto camina), Space = saltar, Ctrl izq / clic izq = ataque.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class RobotMovement : MonoBehaviour
    {
        [Header("Movimiento")]
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float walkSpeed = 2.5f;
        [SerializeField] private float acceleration = 45f;
        [SerializeField] private float rotationSpeed = 720f;   // grados por segundo
        [SerializeField, Range(0f, 1f)] private float airControl = 0.7f;

        [Header("Salto (estilo Crash)")]
        [SerializeField] private float jumpHeight = 2.2f;
        [SerializeField] private float gravity = -35f;
        [SerializeField] private float fallMultiplier = 1.5f;      // cae más rápido de lo que sube
        [SerializeField] private float jumpCutMultiplier = 2.5f;   // soltar Space corta el salto
        [SerializeField] private float coyoteTime = 0.1f;          // saltar justo tras salir de una plataforma
        [SerializeField] private float jumpBufferTime = 0.12f;     // pulsar Space un poco antes de aterrizar

        [Header("Ataque / daño")]
        [SerializeField] private float attackDuration = 0.6f;
        [SerializeField, Range(0f, 1f)] private float attackMoveMultiplier = 0.6f;
        [SerializeField] private float hitDuration = 0.5f;

        [Header("Duración de animaciones (segundos)")]
        [SerializeField] private float jumpStartDuration = 0.12f;
        [SerializeField] private float landingDuration = 0.15f;
        [SerializeField] private float crossFadeTime = 0.1f;

        [Header("Nombres de estados del Animator")]
        [SerializeField] private string stateIdle = "StaticIdle";
        [SerializeField] private string stateWalk = "Walk";
        [SerializeField] private string stateRun = "Run";
        [SerializeField] private string stateJumpStart = "Jump_Start";
        [SerializeField] private string stateJumpAir = "Jump_Air";
        [SerializeField] private string stateJumpLanding = "Jump_Landing";
        [SerializeField] private string stateAttack = "BasicAttack";
        [SerializeField] private string stateHit = "GetHit";
        [SerializeField] private string stateDeath = "Death";

        [Header("Referencias (opcional)")]
        [Tooltip("Si se deja vacío usa Camera.main.")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        private CharacterController controller;

        private Vector3 horizontalVelocity;
        private float verticalVelocity;

        private bool wasGrounded;
        private bool isDead;

        private float coyoteCounter;
        private float jumpBufferCounter;
        private float jumpStartTimer;
        private float landingTimer;
        private float attackTimer;
        private float hitTimer;

        private string currentState = "";

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (animator == null) animator = GetComponent<Animator>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (isDead)
            {
                ApplyGravityOnly(dt);
                return;
            }

            bool grounded = controller.isGrounded;

            // Timers
            coyoteCounter = grounded ? coyoteTime : coyoteCounter - dt;
            jumpBufferCounter = Input.GetButtonDown("Jump") ? jumpBufferTime : jumpBufferCounter - dt;
            jumpStartTimer -= dt;
            landingTimer -= dt;
            attackTimer -= dt;
            hitTimer -= dt;

            bool controlLocked = hitTimer > 0f;

            // --- Input de movimiento ---
            Vector3 moveDir = controlLocked ? Vector3.zero : GetCameraRelativeInput();
            bool hasInput = moveDir.sqrMagnitude > 0.01f;
            bool walking = !Input.GetKey(KeyCode.LeftShift); // por defecto camina, Shift = correr
            float targetSpeed = walking ? walkSpeed : runSpeed;
            if (attackTimer > 0f) targetSpeed *= attackMoveMultiplier;

            Vector3 targetVelocity = moveDir * targetSpeed;
            float control = grounded ? 1f : airControl;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * control * dt);

            // Rotar hacia donde se mueve
            if (hasInput)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * dt);
            }

            // --- Ataque ---
            if (!controlLocked && attackTimer <= 0f && Input.GetButtonDown("Fire1"))
            {
                attackTimer = attackDuration;
                Play(stateAttack, true);
            }

            // --- Salto ---
            if (!controlLocked && jumpBufferCounter > 0f && coyoteCounter > 0f)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
                jumpStartTimer = jumpStartDuration;
                landingTimer = 0f;
            }

            // --- Gravedad ---
            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f; // pegado al suelo
            }
            else
            {
                float g = gravity;
                if (verticalVelocity < 0f) g *= fallMultiplier;
                else if (!Input.GetButton("Jump")) g *= jumpCutMultiplier;
                verticalVelocity += g * dt;
            }

            // --- Mover ---
            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * dt);

            // --- Aterrizaje ---
            bool groundedAfter = controller.isGrounded;
            if (groundedAfter && !wasGrounded && jumpStartTimer <= 0f)
            {
                landingTimer = landingDuration;
            }
            wasGrounded = groundedAfter;

            // --- Animación ---
            UpdateAnimation(groundedAfter, hasInput, walking);
        }

        private Vector3 GetCameraRelativeInput()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);

            if (cameraTransform == null) return input;

            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            return forward * input.z + right * input.x;
        }

        private void UpdateAnimation(bool grounded, bool hasInput, bool walking)
        {
            if (hitTimer > 0f) { Play(stateHit); return; }
            if (attackTimer > 0f) { Play(stateAttack); return; }

            if (!grounded)
            {
                Play(jumpStartTimer > 0f ? stateJumpStart : stateJumpAir);
                return;
            }

            if (landingTimer > 0f) { Play(stateJumpLanding); return; }

            if (hasInput) Play(walking ? stateWalk : stateRun);
            else Play(stateIdle);
        }

        private void Play(string stateName, bool force = false)
        {
            if (animator == null) return;
            if (!force && currentState == stateName) return;

            animator.CrossFadeInFixedTime(stateName, crossFadeTime);
            currentState = stateName;
        }

        private void ApplyGravityOnly(float dt)
        {
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            else verticalVelocity += gravity * dt;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, Vector3.zero, acceleration * dt);

            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * dt);
        }

        // ----- Métodos públicos para llamar desde enemigos, trampas, etc. -----

        public void GetHit()
        {
            if (isDead) return;
            hitTimer = hitDuration;
            attackTimer = 0f;
            Play(stateHit, true);
        }

        /// <summary>
        /// Bloquea el control del jugador. Si playAnimation es false (p. ej. al caer a un agujero)
        /// no se reproduce la animación de muerte y se mantiene la pose actual.
        /// </summary>
        public void Die(bool playAnimation = true)
        {
            if (isDead) return;
            isDead = true;
            if (playAnimation) Play(stateDeath, true);
        }

        /// <summary>
        /// Devuelve el control al jugador y reinicia velocidades y temporizadores.
        /// Llamar después de recolocar al personaje.
        /// </summary>
        public void Revive()
        {
            isDead = false;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
            jumpStartTimer = 0f;
            landingTimer = 0f;
            attackTimer = 0f;
            hitTimer = 0f;
            wasGrounded = true; // evita que se reproduzca la animación de aterrizaje
            Play(stateIdle, true);
        }
    }
}
