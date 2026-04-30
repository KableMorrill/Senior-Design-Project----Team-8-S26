using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Animator anim;
    private bool _animJumpRequested;

    [Header("Component Data")]
    public PlayerMovementStats MoveStats;
    [SerializeField] public Collider2D _bodyCollider;
    [SerializeField] private Collider2D _feetCollider;
    [SerializeField] private Health _health;
    private Rigidbody2D _rb;

    #region Movement Variables
        /// <summary> The player's current left/right velocity (used with VerticalVelocity)
        public float HorizontalVelocity { get; private set; }
        /// <summary> Shows if the player is currently facing right </summary>
        public bool IsFacingRight { get; private set; }
    #endregion Movement Variables

    #region Collision Check Variables
        /// <summary> Used to determine if the player hit the ground </summary>
        private RaycastHit2D _groundHit;
        /// <summary> Used to determine if the player hit their head </summary>
        private RaycastHit2D _headHit;
        /// <summary> Shows if the player is currently on the ground </summary>
        private bool _isGrounded;
        /// <summary> Shows if the player hit the ceiling this frame </summary>
        public bool BumpedHead { get; private set; }
        /// <summary> Shows if the player is currently touching a wall </summary>
        public bool IsTouchingWall { get; private set; }
        /// <summary> Information about the wall currently next to the player </summary>
        public RaycastHit2D WallHit { get; private set; }
        /// <summary>
        /// Information about the wall previously next to the player </summary>
        private RaycastHit2D _lastWallHit;
    #endregion Collision Check Variables

    #region Jump Variables
        /// <summary> Applied to the player's rigidbody after calculation </summary>
        public float VerticalVelocity { get; private set; }
        /// <summary> Shows if the player is currently midair after a jump </summary>
        public bool IsJumping;
        /// <summary> Shows if the player is fast falling after performing a jump cut </summary>
        public bool IsFastFalling;
        /// <summary> Shows if the player is currently falling (can be true while IsJumping is false) </summary>
        public bool IsFalling { get; private set; }
        /// <summary> Time since the player released the jump button midair </summary>
        private float _fastFallTime;
        /// <summary> The player's upward velocity the moment they perform a jump cut before reaching the apex threshold </summary>
        public float FastFallReleaseSpeed;
        /// <summary> The number of jumps used while the player is in midair </summary>
        public int NumberOfJumpsUsed;
    #endregion Jump Variables

    #region Jump Apex Control Variables
        /// <summary> The "percentage" of the player's jump potential that has been completed </summary>
        private float _apexPoint;
        /// <summary> The time that has passed while the player is in the apex of their jump. Used to determine how long to be in hang time </summary>
        private float _timePastApexThreshold;
        /// <summary> Shows if the player has entered the apex of their jump </summary>
        private bool _isPastApexThreshold;
    #endregion Jump Apex Control Variables

    #region Jump Buffer Variables
        /// <summary> Set to a certain value when the player presses jump, then counts down </summary>
        private float _jumpBufferTimer;
        /// <summary> Shows if the player has both pressed and released the jump button just before hitting the ground </summary>
        public bool JumpReleasedDuringBuffer;
    #endregion Jump Buffer Variables

    #region Coyote Time Variables
        /// <summary> Set to a certain value when the player walks off a ledge, then counts down </summary>
        private float _coyoteTimer;
    #endregion Coyote Time Variables

    #region Wall Slide Variables
        /// <summary> Shows if the player is currently sliding down an adjacent wall </summary>
        public bool IsWallSliding { get; set; }
        /// <summary> Shows if the player is currently falling after moving away from a wall slide </summary>
        public bool IsWallSlideFalling { get; set; }
    #endregion Wall Slide Variables

    #region Wall Jump Variables
        public bool UseWallJumpMoveStats { get; set; }
        public bool IsWallJumping { get; private set; }
        public float WallJumpTime { get; private set; }
        public bool IsWallJumpFastFalling { get; private set; }
        public bool IsWallJumpFalling { get; private set; }
        public float WallJumpFastFallTime { get; private set; }
        public float WallJumpFastFallReleaseSpeed { get; private set; }
        /// <summary> This timer is set when the player touches a wall while airborne, and allows the player to wall jump slightly after leaving a wall </summary>
        public float WallJumpPostBufferTimer { get; set; }
        public float WallJumpApexPoint { get; private set; }
        public float TimePastWallJumpApexThreshold { get; private set; }
        public bool IsPastWallJumpApexThreshold { get; private set; }
    #endregion Wall Jump Variables

    #region Wall Run Variables
        /// <summary> Shows if the player is currently wall running </summary>
        public bool IsWallRunning { get; set; }
    #endregion

    #region Mantle Variables
        public bool IsMantlingUp { get; set; }
        public bool IsMantlingOver { get; set; }
        [SerializeField] private Transform LowerMantleCheck;
        public bool LowerMantlePointIntersecting { get; private set; }
        [SerializeField] private Transform UpperMantleCheck;
        public bool UpperMantlePointIntersecting { get; private set; }
        [field: SerializeField] private float _cornerSnapOffset = 1.1f;
    #endregion

    #region Performance Variables
        public bool CheckCollisionsEveryFrame { get; set; }
    #endregion

    private void Awake()
    {
        //Initialize player direction
        IsFacingRight = true;

        //Only check collisions every frame when necessary (done by corresponding states)
        CheckCollisionsEveryFrame = false;
    }

    private void Start()
    {
        //Initialize all component data
        _rb = GetComponent<Rigidbody2D>();

        // animator now lives on the child model; grab wherever it exists in the hierarchy
        anim = GetComponentInChildren<Animator>();
        if(anim == null)
        {
            Debug.LogWarning("PlayerController: no Animator found in children");
        }

        _health = GetComponent<Health>();
        if(_health != null)
        {
            _health.DeathEvent += Kill;
        }
    }

    private void OnDestroy()
    {
        //Best Practice: Unsubscribe from all events
        if(_health != null)
        {
            _health.DeathEvent -= Kill;
        }
    }

    private void Update()
    {
        JumpTimers();
        WallJumpTimers();
        JumpInputChecks();
        WallJumpChecks();
        CheckForFalling();

        // ---------- animation updates (child model) ----------
        if(anim != null)
        {
            float move = PlayerInputHandler.Movement.x;
            bool running = Mathf.Abs(move) > 0.001f;
            anim.SetBool("isRunning", running);

            bool grounded = _isGrounded;

            //Flag the jump on the press frame (before IsJumping is set by the state machine)
            if(PlayerInputHandler.JumpWasPressed)
            {
                _animJumpRequested = true;
            }

            //Clear the request flag once the physics state confirms the jump
            if(_animJumpRequested && (IsJumping || IsWallJumping))
            {
                _animJumpRequested = false;
            }

            //Clear the request flag if a mantle absorbed the jump input
            bool isMantling = IsMantlingUp || IsMantlingOver;
            if(isMantling)
            {
                _animJumpRequested = false;
            }
            bool animJumping = !isMantling && (_animJumpRequested || IsJumping || IsWallJumping);

            anim.SetBool("isJumping", animJumping);
            anim.SetBool("isGrounded", grounded && !animJumping);
            anim.SetBool("isRunning", running);
            anim.SetBool("isIdle", grounded && !running && !animJumping);
        }

        //Allow collisions to be checked every frame when necessary
        if(CheckCollisionsEveryFrame) {
            CollisionChecks();
        }
    }

    private void FixedUpdate()
    {
        //If we don't need to check collisions every frame, then do it every physics step
        if(!CheckCollisionsEveryFrame)
        {
            CollisionChecks();
        }

        ApplyVelocity();
    }


    #region Velocity

    public void ApplyVelocity()
    {
        //Clamp vertical velocity (don't apply yet)
        ChangeVerticalVelocity(Mathf.Clamp(VerticalVelocity, -MoveStats.MaxFallSpeed, 50f));

        //Apply both horizontal and vertical velocity (horizontal doesn't need to be clamped)
        _rb.linearVelocity = new Vector2(HorizontalVelocity, VerticalVelocity);
    }

    public void ChangeVerticalVelocity(float changeAmount)
    {
        VerticalVelocity = changeAmount;
    }

    public void IncrementVerticalVelocity(float incrementAmount)
    {
        VerticalVelocity += incrementAmount;
    }

    /// <summary>
    /// An alternative to Move() that gives direct control over horizontal velocity
    /// </summary>
    public void ChangeHorizontalVelocity(float changeAmount)
    {
        HorizontalVelocity = changeAmount;
    }
    
    #endregion Velocity


    #region Movement

    /// <summary>
    /// Move left/right based on player input.
    /// </summary>
    public void Move(float acceleration, float deceleration, Vector2 moveInput)
    {
        if (moveInput.x != 0f)
        {
            TurnCheck(moveInput);
            float targetVelocity = moveInput.x * MoveStats.MaxWalkSpeed;
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }

        else
        {
            HorizontalVelocity = Mathf.Lerp(HorizontalVelocity, 0f, deceleration * Time.deltaTime);
        }
    }

    /// <summary>
    /// Decide whether to turn the player left or right based on their current direction and their move input.
    /// </summary>
    private void TurnCheck(Vector2 moveInput)
    {
        if(IsFacingRight && moveInput.x < 0f)
        {
            Turn(false);
        }
        else if(!IsFacingRight && moveInput.x > 0f)
        {
            Turn(true);
        }
    }

    /// <summary>
    /// Perform the actual turn. False for left, true for right.
    /// </summary>
    private void Turn(bool turnRight)
    {
        if(turnRight)
        {
            IsFacingRight = true;
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            IsFacingRight = false;
            transform.Rotate(0f, -180f, 0f);
        }
    }

    #endregion Movement


    #region Landed

    /// <summary>
    /// Determines if the player was midair/falling in any way and has now landed, then takes the necessary actions.
    /// </summary>
    public bool HasLanded()
    {
        //If the player was midair/falling in any way and has now landed
        if((IsJumping || IsFalling || IsWallJumpFalling || IsWallJumping || IsWallSlideFalling || IsWallSliding) && _isGrounded && VerticalVelocity <= 0f)
        {
            ResetJumpValues();
            StopWallSliding();
            IsWallSlideFalling = false;
            ResetWallJumpValues();

            ChangeVerticalVelocity(Physics2D.gravity.y);

            ReplenishJumps();

            NumberOfJumpsUsed = 0;

            return true;
        }
        else { return false; }
    }

    #endregion Landed


    #region Jump

    #region Jump Inputs

    public void JumpInputChecks()
    {
        if(PlayerInputHandler.JumpWasPressed)
        {
            //Cancel the jump if we should jump from a post wall buffer
            if(IsWallSlideFalling && WallJumpPostBufferTimer >= 0f)
            {
                return;
            }

            //Cancel the jump if we are wall sliding or touching a wall in the air
            else if(IsWallSliding || (IsTouchingWall && !_isGrounded))
            {
                return;
            }

            //Register the jump if it has not already been canceled
            JumpWasPressed();
        }
        
        if(PlayerInputHandler.JumpWasReleased)
        {
            JumpWasReleased();
        }
    }

    private void JumpWasPressed()
    {
        //Don't jump yet, just store the input in a buffer
        _jumpBufferTimer = MoveStats.JumpBufferTime;
        JumpReleasedDuringBuffer = false;
    }

    private void JumpWasReleased()
    {
        //Determine if the jump was released during the jump buffer
        if(_jumpBufferTimer > 0f)
        {
            JumpReleasedDuringBuffer = true;
        }

        //Determine if the jump was released before the jump's apex
        if(IsJumping && VerticalVelocity > 0f)
        {
            if(_isPastApexThreshold)
            {
                _isPastApexThreshold = false;
                IsFastFalling = true;
                _fastFallTime = MoveStats.TimeForUpwardsCancel;

                //Set the player's vertical velocity to 0 (don't increment)
                ChangeVerticalVelocity(0f);
            }
            else
            {
                IsFastFalling = true;
                FastFallReleaseSpeed = VerticalVelocity;
            }
        }
    }

    #endregion Jump Inputs

    #region Jump Checks

    /// <summary>
    /// Checks if the player is physically ready to jump, accounting for the jump buffer and coyote time
    /// </summary>
    /// <returns></returns>
    public bool JumpBufferedOrCoyoteTimed()
    {
        if(_jumpBufferTimer > 0f && !IsJumping && (_isGrounded || _coyoteTimer > 0f))
        {
            _jumpBufferTimer = 0f;

            return true;
        }
        return false;
    }

    /// <summary>
    /// Checks if the player is physically ready to jump, accounting for the jump buffer and coyote time
    /// </summary>
    public bool CanJump()
    {
        if(_jumpBufferTimer > 0f && !IsJumping && (_isGrounded || _coyoteTimer > 0f))
        {
            _jumpBufferTimer = 0f;

            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Checks if the player can double jump, accounting for the jump buffer, coyote time, and walking off a ledge
    /// </summary>
    public bool CanAirJump()
    {
        //Handle Double Jump
        if(_jumpBufferTimer > 0f && (IsJumping || IsWallJumping || IsWallSlideFalling) && !IsTouchingWall && NumberOfJumpsUsed < MoveStats.NumberOfJumpsAllowed)
        {
            _jumpBufferTimer = 0f;
            IsFastFalling = false;

            return true;
        }

        //Handle Double Jump after coyote time has passed (don't allow a bonus jump after walking off a ledge)
        else if(_jumpBufferTimer > 0f && IsFalling && !IsWallSlideFalling && NumberOfJumpsUsed < MoveStats.NumberOfJumpsAllowed-1)
        {
            NumberOfJumpsUsed++;
            _jumpBufferTimer = 0f;
            IsFastFalling = false;

            return true;
        }
        else
        {
            return false;
        }
    }

    public void CheckForFalling()
    {
        if(!_isGrounded && !IsJumping && !IsFalling && !IsWallSliding && !IsWallJumping)
        {
            if(!IsFalling)
            {
                IsFalling = true;
                //Anim.ResetTrigger(LAND);
                //Anim.SetTrigger(FALL);
            }
        }
    }

    #endregion Jump Checks

    #region Jump Functions

    /// <summary>
    /// Resets the variables: IsJumping, IsFalling, IsFastFalling, _fastFallTime, and _isPastApexThreshold
    /// </summary>
    public void ResetJumpValues()
    {
        IsJumping = false;
        IsFalling = false;
        IsFastFalling = false;
        _fastFallTime = 0f;
        _isPastApexThreshold = false;
    }

    /// <summary>
    /// Resets the variable: NumberOfJumpsUsed
    /// </summary>
    public void ReplenishJumps()
    {
        NumberOfJumpsUsed = 0;
    }

    public void JumpPhysics()
    {
        if (IsJumping)
        {
            //Hit head
            if(BumpedHead)
            {
                IsFastFalling = true;
            }

            if(VerticalVelocity >= 0)
            {
                //Apex controls
                //Determine what "percentage" of the jump has been completed using initial and final velocity
                _apexPoint = Mathf.InverseLerp(MoveStats.InitialJumpVelocity, 0f, VerticalVelocity);

                //If the jump is close enough to be considered at the apex
                if(_apexPoint > MoveStats.ApexThreshold)
                {
                    //If we weren't past the apex threshold before, we are now
                    if(!_isPastApexThreshold)
                    {
                        //Set the flag and start the timer
                        _isPastApexThreshold = true;
                        _timePastApexThreshold = 0f;
                    }

                    if(_isPastApexThreshold)
                    {
                        //Tick the timer
                        _timePastApexThreshold += Time.fixedDeltaTime;

                        //Float while within the hang time window
                        if(_timePastApexThreshold < MoveStats.ApexHangTime)
                        {
                            ChangeVerticalVelocity(0f);
                        }
                        //Start moving downward after hang time window
                        else
                        {
                            ChangeVerticalVelocity(-0.01f);
                        }
                    }
                }

                //Else the jump is not at the apex
                else if(!IsFastFalling)
                {
                    IncrementVerticalVelocity(MoveStats.Gravity * Time.fixedDeltaTime);

                    if(_isPastApexThreshold)
                    {
                        _isPastApexThreshold = false;
                    }
                }
            }

            //Handle normal gravity
            else if (!IsFastFalling)
            {
                IncrementVerticalVelocity(MoveStats.Gravity * MoveStats.GravityOnReleaseMultiplier * Time.fixedDeltaTime);
            }

            //If we weren't falling, we are now
            else if (VerticalVelocity < 0f)
            {
                if(!IsFalling)
                {
                    IsFalling = true;
                }
            }
        }

        //Handle normal falling (without jumping)
        if(IsFalling && !IsJumping && !_isGrounded)
        {
            IncrementVerticalVelocity(MoveStats.Gravity * Time.fixedDeltaTime);
        }

        //Handle jump cut
        if(IsFastFalling)
        {
            if(_fastFallTime >= MoveStats.TimeForUpwardsCancel)
            {
                IncrementVerticalVelocity(MoveStats.Gravity * MoveStats.GravityOnReleaseMultiplier * Time.fixedDeltaTime);
            }
            else if(_fastFallTime < MoveStats.TimeForUpwardsCancel)
            {
                ChangeVerticalVelocity(Mathf.Lerp(FastFallReleaseSpeed, 0f, _fastFallTime / MoveStats.TimeForUpwardsCancel));
            }

            _fastFallTime += Time.fixedDeltaTime;
        }
    }

    public void InitiateJump()
    {
        ChangeVerticalVelocity(MoveStats.InitialJumpVelocity);

        ResetWallJumpValues();
        IsJumping = true;
        NumberOfJumpsUsed++;

        if(JumpReleasedDuringBuffer)
        {
            IsFastFalling = true;
            FastFallReleaseSpeed = VerticalVelocity;
        }
    }

    #endregion Jump Functions

    #endregion Jump


    #region Wall Slide

    /// <summary>
    /// Determines if the player should start wall sliding (does not take any action)
    /// </summary>
    public bool ShouldWallSlide()
    {
        if(IsTouchingWall && !_isGrounded)
        {
            if(VerticalVelocity < 0f && !IsWallSliding)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines if the player should stop wall sliding due to moving away from the wall (does not take any action)
    /// </summary>
    public bool ShouldStopWallSliding()
    {
        if(IsWallSliding && !IsTouchingWall && !_isGrounded && !IsWallSlideFalling)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Takes the actions required to stop wall sliding
    /// </summary>
    public void StopWallSliding()
    {
        if(IsWallSliding)
        {
            NumberOfJumpsUsed++;

            IsWallSliding = false;
        }
    }

    #endregion Wall Slide


    #region Wall Jump

    /// <summary>
    /// Checks if there is time remaining on the WallJumpPostBufferTimer.
    /// </summary>
    public bool CanWallJumpDueToPostBufferTimer()
    {
        if(WallJumpPostBufferTimer > 0f)
        {
            return true;
        }

        return false;
    }

    public void WallJumpChecks()
    {
        if(ShouldApplyPostWallJumpBuffer())
        {
            WallJumpPostBufferTimer = MoveStats.WallJumpPostBufferTime;
        }

        //Start Fast Falling
        if(PlayerInputHandler.JumpWasReleased)
        {
            WallJumpWasReleased();
        }
    }

    private void WallJumpWasReleased()
    {
        if(!IsWallSliding && !IsTouchingWall && IsWallJumping)
        {
            if(IsWallJumping && VerticalVelocity > 0f)
            {
                if(IsPastWallJumpApexThreshold) //can be true while the player is IN the apex (not just past it)
                {
                    IsPastWallJumpApexThreshold = false;
                    IsWallJumpFastFalling = true;
                    WallJumpFastFallTime = MoveStats.TimeForUpwardsCancel;

                    //Gets rid of floatiness
                    ChangeVerticalVelocity(0f);
                }
                else
                {
                    IsWallJumpFastFalling = true;
                    WallJumpFastFallReleaseSpeed = VerticalVelocity;
                }
            }
        }
    }

    public void WallJumpPhysics()
    {
        //Apply wall jump gravity
        if(IsWallJumping)
        {
            //Take over movement controls while wall jumping
            WallJumpTime += Time.fixedDeltaTime;
            if(WallJumpTime >= MoveStats.TimeTillJumpApex)
            {
                UseWallJumpMoveStats = false;
            }

            //Hit head
            if(BumpedHead)
            {
                IsWallJumpFastFalling = true;
                UseWallJumpMoveStats = false;
            }

            //Gravity while ascending
            if(VerticalVelocity >= 0f)
            {
                //Gravity while ascending and past apex threshold (Apex Controls)
                WallJumpApexPoint = Mathf.InverseLerp(MoveStats.WallJumpDirection.y, 0f, VerticalVelocity);

                if(WallJumpApexPoint > MoveStats.ApexThreshold)
                {
                    if(!IsPastWallJumpApexThreshold)
                    {
                        IsPastWallJumpApexThreshold = true;
                        TimePastWallJumpApexThreshold = 0f;
                    }

                    if(IsPastWallJumpApexThreshold)
                    {
                        TimePastWallJumpApexThreshold += Time.fixedDeltaTime;
                        if(TimePastWallJumpApexThreshold < MoveStats.ApexHangTime)
                        {
                            ChangeVerticalVelocity(0f);
                        }
                        else
                        {
                            ChangeVerticalVelocity(-0.01f);
                        }
                    }
                }

                //Gravity while ascending but not past apex threshold
                else if(!IsWallJumpFastFalling)
                {
                    IncrementVerticalVelocity(MoveStats.WallJumpGravity * Time.fixedDeltaTime);

                    if(IsPastWallJumpApexThreshold)
                    {
                        IsPastWallJumpApexThreshold = false;
                    }
                }
            }

            //Gravity on descending
            else if(!IsWallJumpFastFalling)
            {
                IncrementVerticalVelocity(MoveStats.WallJumpGravity * Time.fixedDeltaTime);
            }

            else if(VerticalVelocity < 0f)
            {
                if(!IsWallJumpFalling)
                {
                    IsWallJumpFalling = true;
                }
            }
        }

        //Wall Jump Fast Falling
        if(IsWallJumpFastFalling)
        {
            if(WallJumpFastFallTime >= MoveStats.TimeForUpwardsCancel)
            {
                IncrementVerticalVelocity(MoveStats.WallJumpGravity * MoveStats.WallJumpGravityOnReleaseMultiplier * Time.fixedDeltaTime);
            }
            else if(WallJumpFastFallTime < MoveStats.TimeForUpwardsCancel)
            {
                ChangeVerticalVelocity(Mathf.Lerp(WallJumpFastFallReleaseSpeed, 0f, WallJumpFastFallTime / MoveStats.TimeForUpwardsCancel));
            }

            WallJumpFastFallTime += Time.fixedDeltaTime;
        }
    }

    public void InitiateWallJump()
    {
        //Reset any lingering wall jump flags from a previous wall jump
        ResetWallJumpValues();

        //Set new wall jump flags
        IsWallJumping = true;
        UseWallJumpMoveStats = true;

        StopWallSliding();

        ResetJumpValues();
        WallJumpTime = 0f;
        ChangeVerticalVelocity(MoveStats.InitialWallJumpVelocity);

        int dirMultiplier = 0;

        //Find the wall's closest point to the player
        Vector2 hitDir = _lastWallHit.collider.ClosestPoint(_bodyCollider.bounds.center);

        //If the wall is to the right of the player, jump to the left
        if(hitDir.x > transform.position.x)
        {
            dirMultiplier = -1;
        }
        //If the wall is to the left of the player, jump to the right
        else { dirMultiplier = 1; }

        //Set the horizontal velocity in the intended direction
        HorizontalVelocity = Mathf.Abs(MoveStats.WallJumpDirection.x) * dirMultiplier;
    }

    /// <summary>
    /// Returns true if the player is airborne and on a wall. Does not take any action
    /// </summary>
    private bool ShouldApplyPostWallJumpBuffer()
    {
        if(!_isGrounded && (IsTouchingWall || IsWallSliding))
        {
            return true;
        }
        else { return false; }
    }

    /// <summary>
    /// Resets the following variables: IsWallSlideFalling, UseWallJumpMoveStats, IsWallJumping, IsWallJumpFastFalling, IsWallJumpFalling, IsPastWallJumpApexThreshold | WallJumpFastFallTime, WallJumpTime, WallJumpPostBufferTimer
    /// </summary>
    public void ResetWallJumpValues()
    {
        IsWallSlideFalling = false;
        UseWallJumpMoveStats = false;
        IsWallJumping = false;
        IsWallJumpFastFalling = false;
        IsWallJumpFalling = false;
        IsPastWallJumpApexThreshold = false;

        WallJumpFastFallTime = 0f;
        WallJumpTime = 0f;
        WallJumpPostBufferTimer = 0f;
    }

    #endregion Wall Jump


    #region Wall Run

    /// <summary>
    /// Determines if the player should start wall sliding (accounts for input; does not take any action)
    /// </summary>
    public bool ShouldWallRun()
    {
        //Version 1 (IsWallSliding should be maintained by its relevant methods)
        if(IsTouchingWall && !_isGrounded && PlayerInputHandler.JumpWasPressed && AboveVerticalInputThreshold()/* && IsWallSliding*/)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool AboveVerticalInputThreshold()
    {
        if(PlayerInputHandler.Movement.y >= MoveStats.VerticalInputThreshold)
        {
            return true;
        }
        else { return false; }
    }

    #endregion Wall Run


    #region Mantle

    /// <summary>
    /// Determines if the player should stop wall running due to reaching the top of the wall
    /// </summary>
    public bool ShouldMantleUp()
    {
        if(IsWallRunning && !UpperMantlePointIntersecting)
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// This method is used during the transition from MantleUp to MantleOver to account for the late transition caused by the infrequent physics step.
    /// </summary>
    public void SnapToCorner()
    {
        //Local Variables
        float ledgeHeight;

        //Detect the surface ahead and below the player
        RaycastHit2D ledge = Physics2D.Raycast(LowerMantleCheck.position, Vector2.down, 1f, MoveStats.GroundLayer);

        if(ledge)
        {
           ledgeHeight = ledge.point.y;

           _rb.position = new Vector2(_rb.position.x, ledgeHeight + _cornerSnapOffset);
        }
    }

    #endregion Mantle

    
    #region Launchpad
    /// <summary>
    /// Launch the player in the direction/speed given as parameters.
    /// </summary>
    public void LaunchPlayer(float horizontalVelocity, float verticalVelocity)
    {
        //Ensure launches aren't affected by pending flags
        ResetWallJumpValues();
        ResetJumpValues();
        IsJumping = true;

        //Set the player's velocity
        ChangeHorizontalVelocity(horizontalVelocity);
        ChangeVerticalVelocity(verticalVelocity);
    }
    #endregion


    #region Death
    public void Kill()
    {
        //Prevent the player from having a velocity upon restarting
        ChangeHorizontalVelocity(0f);
        ChangeVerticalVelocity(0f);

        GameController.Instance.Respawn();
    }
    #endregion Death


    #region Collision Checks
    /// <summary> This method runs every physics update to maintain collision flags </summary>
    public void CollisionChecks()
    {
        CheckForGrounded();
        CheckForBumpedHead();
        CheckForTouchingWall();
        CheckMantlePoints();
    }

    private void CheckForGrounded()
    {
        Vector2 boxCastOrigin = new Vector2(_feetCollider.bounds.center.x, _feetCollider.bounds.min.y);
        Vector2 boxCastSize = new Vector2(_feetCollider.bounds.size.x, MoveStats.GroundDetectionRayLength);

        _groundHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.down, MoveStats.GroundDetectionRayLength, MoveStats.GroundLayer);
        if(_groundHit.collider != null)
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }

        //Visualize the Ground Check
        if(MoveStats.DebugShowIsGroundedBox)
        {
            Color rayColor;
            if (_isGrounded)
            {
                rayColor = Color.green;
            }
            else
            {
                rayColor = Color.red;
            }

            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2, boxCastOrigin.y), Vector2.down * MoveStats.GroundDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x + boxCastSize.x / 2, boxCastOrigin.y), Vector2.down * MoveStats.GroundDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x - boxCastSize.x / 2, boxCastOrigin.y - MoveStats.GroundDetectionRayLength), Vector2.right * boxCastSize.x, rayColor);
        }
    }

    private void CheckForBumpedHead()
    {
        Vector2 boxCastOrigin = new Vector2(_feetCollider.bounds.center.x, _bodyCollider.bounds.max.y);
        Vector2 boxCastSize = new Vector2(_feetCollider.bounds.size.x * MoveStats.HeadWidth, MoveStats.HeadDetectionRayLength);

        _headHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, Vector2.up, MoveStats.HeadDetectionRayLength, MoveStats.GroundLayer);
        if(_headHit.collider != null)
        {
            BumpedHead = true;
        }
        else
        {
            BumpedHead = false;
        }

        //Visualize the Bumped Head Check
        if(MoveStats.DebugShowHeadBumpBox)
        {
            float headWidth = MoveStats.HeadWidth;

            Color rayColor;
            if(BumpedHead)
            {
                rayColor = Color.green;
            }
            else
            {
                rayColor = Color.red;
            }

            Debug.DrawRay(new Vector2(boxCastOrigin.x - (boxCastSize.x / 2) * headWidth, boxCastOrigin.y), Vector2.up * MoveStats.HeadDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x + (boxCastSize.x / 2) * headWidth, boxCastOrigin.y), Vector2.up * MoveStats.HeadDetectionRayLength, rayColor);
            Debug.DrawRay(new Vector2(boxCastOrigin.x - (boxCastSize.x / 2) * headWidth, boxCastOrigin.y + MoveStats.HeadDetectionRayLength), Vector2.right * boxCastSize * headWidth, rayColor);
        }
    }

    private void CheckForTouchingWall()
    {
        float originEndPoint = 0f;

        if(IsFacingRight)
        {
            originEndPoint = _bodyCollider.bounds.max.x;
        }
        else { originEndPoint = _bodyCollider.bounds.min.x; }

        float adjustedHeight = _bodyCollider.bounds.size.y * MoveStats.WallDetectionRayHeightMultiplier;
        Vector2 boxCastOrigin = new Vector2(originEndPoint, _bodyCollider.bounds.center.y);
        Vector2 boxCastSize = new Vector2(MoveStats.WallDetectionRayLength, adjustedHeight);

        WallHit = Physics2D.BoxCast(boxCastOrigin, boxCastSize, 0f, transform.right, MoveStats.WallDetectionRayLength, MoveStats.GroundLayer);
        if(WallHit.collider != null)
        {
            _lastWallHit = WallHit;
            IsTouchingWall = true;
        }
        else { IsTouchingWall = false; }

        //Visualize the wall check box
        if(MoveStats.DebugShowWallHitBox)
        {
            Color rayColor;
            if(IsTouchingWall)
            {
                rayColor = Color.green;
            }
            else { rayColor = Color.red; }

            //Find the 4 corners of the box
            Vector2 boxBottomLeft = new Vector2(boxCastOrigin.x - boxCastSize.x/2, boxCastOrigin.y - boxCastSize.y/2);
            Vector2 boxBottomRight = new Vector2(boxCastOrigin.x + boxCastSize.x/2, boxCastOrigin.y - boxCastSize.y/2);
            Vector2 boxTopLeft = new Vector2(boxCastOrigin.x - boxCastSize.x/2, boxCastOrigin.y + boxCastSize.y/2);
            Vector2 boxTopRight = new Vector2(boxCastOrigin.x + boxCastSize.x/2, boxCastOrigin.y + boxCastSize.y/2);

            //Draw the 4 sides of the box
            Debug.DrawLine(boxBottomLeft, boxBottomRight, rayColor);    //bottom
            Debug.DrawLine(boxBottomRight, boxTopRight, rayColor);      //right
            Debug.DrawLine(boxTopLeft, boxTopRight, rayColor);          //top
            Debug.DrawLine(boxBottomLeft, boxTopLeft, rayColor);        //left
        }
    }

    public void CheckMantlePoints()
    {
        //Check the lower mantle point for an intersecting wall
        Collider2D lowerOverlap = Physics2D.OverlapPoint(LowerMantleCheck.position, MoveStats.GroundLayer);
        if(lowerOverlap != null)
        {
            LowerMantlePointIntersecting = true;
        }
        else
        {
            LowerMantlePointIntersecting = false;
        }

        //Check the upper mantle point for an intersecting wall
        Collider2D upperOverlap = Physics2D.OverlapPoint(UpperMantleCheck.position, MoveStats.GroundLayer);
        if(upperOverlap != null)
        {
            UpperMantlePointIntersecting = true;
        }
        else
        {
            UpperMantlePointIntersecting = false;
        }

    }
    
    #endregion Collision Checks


    #region Timers
    private void JumpTimers()
    {
        _jumpBufferTimer -= Time.deltaTime;

        if(!_isGrounded)
        {
            _coyoteTimer -= Time.deltaTime;
        }
        else
        {
            _coyoteTimer = MoveStats.JumpCoyoteTime;
        }
    }

    public void WallJumpTimers()
    {
        //Handle wall jump buffer timer
        if(!ShouldApplyPostWallJumpBuffer())
        {
            WallJumpPostBufferTimer -= Time.deltaTime;
            WallJumpPostBufferTimer = Mathf.Clamp(WallJumpPostBufferTimer, 0, MoveStats.WallJumpPostBufferTime);
        }
    }

    #endregion Timers

    #region Jump Visualization Tool

    private void OnDrawGizmos()
    {
        if (MoveStats.ShowWalkJumpArc)
        {
            DrawJumpArc(MoveStats.MaxWalkSpeed, Color.white);
        }
    }

    private void DrawJumpArc(float moveSpeed, Color gizmoColor)
    {
        Vector2 startPosition = new Vector2(_feetCollider.bounds.center.x, _feetCollider.bounds.min.y);
        Vector2 previousPosition = startPosition;
        float speed = 0f;
        if (MoveStats.DrawRight)
        {
            speed = moveSpeed;
        }
        else { speed = -moveSpeed; }
        Vector2 velocity = new Vector2(speed, MoveStats.InitialJumpVelocity);

        Gizmos.color = gizmoColor;

        float timeStep = 2 * MoveStats.TimeTillJumpApex / MoveStats.ArcResolution;

        for (int i = 0; i < MoveStats.VisualizationSteps; i++)
        {
            float simulationTime = i * timeStep;
            Vector2 displacement;
            Vector2 drawPoint;
            float downTime = MoveStats.Gravity * MoveStats.GravityOnReleaseMultiplier;

            //ascending
            if (simulationTime < MoveStats.TimeTillJumpApex)
            {
                displacement = velocity * simulationTime + 0.5f * new Vector2(0, MoveStats.Gravity) * simulationTime * simulationTime;
            }

            //apex hang time
            else if (simulationTime < MoveStats.TimeTillJumpApex + MoveStats.ApexHangTime)
            {
                float apexTime = simulationTime - MoveStats.TimeTillJumpApex;
                displacement = velocity * MoveStats.TimeTillJumpApex + 0.5f * new Vector2(0, MoveStats.Gravity) * MoveStats.TimeTillJumpApex * MoveStats.TimeTillJumpApex;
                displacement += new Vector2(speed, 0) * apexTime;
            }

            //descending
            else
            {
                float descendTime = simulationTime - (MoveStats.TimeTillJumpApex + MoveStats.ApexHangTime);
                displacement = velocity * MoveStats.TimeTillJumpApex + 0.5f * new Vector2(0, MoveStats.Gravity) * MoveStats.TimeTillJumpApex * MoveStats.TimeTillJumpApex;
                displacement += new Vector2(speed, 0) * MoveStats.ApexHangTime;

                downTime *= descendTime * descendTime;


                displacement += new Vector2(speed, 0) * descendTime + 0.5f * new Vector2(0, downTime);
            }

            drawPoint = startPosition + displacement;

            if (MoveStats.StopOnCollision)
            {
                RaycastHit2D hit = Physics2D.Raycast(previousPosition, drawPoint - previousPosition, Vector2.Distance(previousPosition, drawPoint), MoveStats.GroundLayer);
                if (hit.collider != null)
                {
                    // If a hit is detected, stop drawing the arc at the hit point
                    Gizmos.DrawLine(previousPosition, hit.point);
                    break;
                }
            }

            Gizmos.DrawLine(previousPosition, drawPoint);
            previousPosition = drawPoint;
        }
    }

    #endregion Jump Visualization Tool
}