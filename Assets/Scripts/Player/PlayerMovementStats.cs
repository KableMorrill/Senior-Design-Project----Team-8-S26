using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Player Movement")]
public class PlayerMovementStats : ScriptableObject
{
    [Header("Walk")]
    [Range(0f, 1f)] public float MoveThreshold = 0.25f;             //The minimum player input required to be considered moving
    [Range(1f, 100f)] public float MaxWalkSpeed = 12.5f;            //Maximum left/right movement
    [Range(0.25f, 50f)] public float GroundAcceleration = 5f;       //Left/right acceleration while grounded
    [Range(0.25f, 50f)] public float GroundDeceleration = 20f;      //Left/right deceleration while grounded
    [Range(0.25f, 50f)] public float AirAcceleration = 5f;          //Left/right acceleration while in midair
    [Range(0.25f, 50f)] public float AirDeceleration = 5f;          //Left/right deceleration while in midair
    [Range(0.25f, 50f)] public float WallJumpMoveAcceleration = 5f; //Horizontal acceleration while wall jumping (set to near 0 to prevent being able to keep wall jumping on same wall)
    [Range(0.25f, 50f)] public float WallJumpMoveDeceleration = 5f; //Horizontal deceleration while wall jumping

    [Header("Grounded/Collision Checks")]
    public LayerMask GroundLayer;                                               //Configured in the editor to only contain terrain
    public float GroundDetectionRayLength = 0.02f;                              //The required distance between the player and the ground to be considered grounded
    public float HeadDetectionRayLength = 0.02f;                                //The required distance between the player's head and the ceiling
    [Range(0f, 1f)] public float HeadWidth = 0.75f;                             //The width of the player's head (used for ceiling/bumped head detection)
    public float WallDetectionRayLength = 0.125f;                               //How close the player must be to be considered next to a wall
    [Range(0.01f, 2f)] public float WallDetectionRayHeightMultiplier = 0.9f;    //Used to modify the height of the player's body collider (used for wall detection)

    [Header("Jump")]
    public float JumpHeight = 6.5f;                                         //Used to set an exact jump height instead of guessing jump force
    [Range(1f, 1.1f)] public float JumpHeightCompensationFactor = 1.054f;   //Used to move the calculated jump height to a more accurate number
    public float TimeTillJumpApex = 0.35f;                                  //Used to make jumps faster (even if they have the same jump height)
    [Range(0.01f, 5f)] public float GravityOnReleaseMultiplier = 2f;        //The multiplier applied to the player's gravity when jumping with the jump button released
    public float MaxFallSpeed = 26f;                                        //Used to "clamp" fall speed and prevent infinite acceleration
    [Range(1,5)] public int NumberOfJumpsAllowed = 2;                       //The maximum number of jumps in a single airtime (2 = allow double jump)

    [Header("Reset Jump Options")]
    public bool ResetJumpsOnWallSlide = false;                          //Used to replenish the player's jumps when they touch a wall (as if they hit the ground)

    [Header("Jump Cut")]
    [Range(0.02f, 0.3f)] public float TimeForUpwardsCancel = 0.027f;    //The amount of time after the player starts jumping before they can cancel their jump by releasing the button

    [Header("Jump Apex/Hang Time")]
    [Range(0.5f, 1f)] public float ApexThreshold = 0.97f;   //The percentage of jump height required to be considered at the apex
    [Range(0.01f, 1f)] public float ApexHangTime = 0.075f;  //The amount of time at the jump's peak where the player is more "floaty"

    [Header("Jump Buffer")]
    [Range(0f, 1f)] public float JumpBufferTime = 0.125f;   //How early before hitting the ground that the player can press jump and still jump when they hit the ground
    
    [Header("Jump Coyote Time")]
    [Range(0f, 1f)] public float JumpCoyoteTime = 0.1f;     //The amount of time after walking off a ledge where the player is still allowed to jump

    [Header("Wall Slide")]
    [Min(0.1f)] public float WallSlideSpeed = 5f;                       //The speed at which the player slides down the wall
    [Range(0.25f, 50f)] public float WallSlideDecelerationSpeed = 50f;  //The rate that the player decelerates from their falling speed

    [Header("Wall Jump")]
    public Vector2 WallJumpDirection = new Vector2(-20f, 6.5f);                 //Controls the distance and direction of the wall jump
    [Range(0f, 1f)] public float WallJumpPostBufferTime = 0.125f;               //The amount of time after leaving a wall where the player can still wall jump
    [Range(0.01f, 5f)] public float WallJumpGravityOnReleaseMultiplier = 1f;    //The multiplier applied to the player's gravity when wall jumping with the jump button released

    [Header("Wall Run")]
    [Range(0f, 1f)] public float WallRunTime = 0.75f;                   //The max duration the player can wall run before jumping off
    [Min(0.1f)] public float WallRunSpeed = 5f;                         //The speed at which the player runs up the wall
    [Range(0.25f, 50f)] public float WallRunAccelerationSpeed = 50f;    //The rate that the player accelerates from their falling speed to their wall run speed

    [Header("Mantle")]
    [Min(0.1f)] public float MantleUpSpeed = 4f;                        //The speed at which the player moves up the wall while mantling
    [Min(0.1f)] public float MantleOverSpeed = 5f;                      //The speed at which the player moves over the wall's upper surface while mantling
    [Range(0.25f, 50f)] public float MantleAccelerationSpeed = 50f;     //The rate that the player accelerates from their falling speed to their wall run speed
    [Range(0.01f, 0.75f)] public float MantleOverTime = 0.5f;           //The amount of time that the player moves over while mantling
    [Range(0.25f, 1f)] public float MaxMantleUpTime = 0.5f;             //The max amount of time that the player can mantle up before falling (used as a fallback to prevent an infinite mantle glitch)

    [Header("Input Thresholds")]
    [Range(0f, 1f)] public float VerticalInputThreshold = 0.75f;    //Vertical input must be above this value to wall run

    [Header("Jump Visualization Tool")]
    public bool ShowWalkJumpArc = false;                    //A toggle to estimate and show the player's trajectory while jumping
    public bool StopOnCollision = true;                     //Cut the trajectory line when it hits the ground
    public bool DrawRight = true;                           //Draw the line as if the player were jumping right
    [Range(5, 100)] public int ArcResolution = 20;          //The resolution/clarity of the drawn line
    [Range(0, 500)] public int VisualizationSteps = 90;     //The number of points drawn in the line; determines line length and clarity

    [Header("Debug Toggles")]
    public bool DebugShowIsGroundedBox = false;         //Box below the player's feet showing ground detection
    public bool DebugShowHeadBumpBox = false;           //Box above the player's head showing ceiling detection
    public bool DebugShowWallHitBox = false;            //Box to the left/right of the player showing wall detection
    public bool DebugShowHeightLogOnLand = false;       //A toggle to show debug height logs
    [Range(0f, 1f)] public float TimeScale = 1f;        //Used to temporarily enter slow motion for testing purposes

    //Calculated Values (Jump)
    public float Gravity { get; private set; }                  //The modified gravity while jumping to achieve a custom jump height
    public float InitialJumpVelocity { get; private set; }      //The player's speed when they start jumping
    public float AdjustedJumpHeight { get; private set; }       //Increases the accuracy of JumpHeight without increasing physics timestep

    //Calculated Values (Wall Jump)
    public float WallJumpGravity { get; private set; }          //The modified gravity while wall jumping to achieve a custom wall jump height
    public float InitialWallJumpVelocity { get; private set; }  //The player's speed when they start wall jumping
    public float AdjustedWallJumpHeight { get; private set; }   //The player's wall jump height after adding a compensation factor for accuracy

    private void OnValidate()
    {
        CalculateJumpStats();

        Time.timeScale = TimeScale;
    }

    private void OnEnable()
    {
        CalculateJumpStats();
    }

    private void CalculateJumpStats()
    {
        //Jump
        AdjustedJumpHeight = JumpHeight * JumpHeightCompensationFactor;
        Gravity = -(2f * AdjustedJumpHeight) / Mathf.Pow(TimeTillJumpApex, 2f);
        InitialJumpVelocity = Mathf.Abs(Gravity) * TimeTillJumpApex;

        //Wall Jump
        AdjustedWallJumpHeight = WallJumpDirection.y * JumpHeightCompensationFactor;
        WallJumpGravity = -(2f * AdjustedWallJumpHeight) / Mathf.Pow(TimeTillJumpApex, 2f);
        InitialWallJumpVelocity = Mathf.Abs(WallJumpGravity) * TimeTillJumpApex;
    }
}
