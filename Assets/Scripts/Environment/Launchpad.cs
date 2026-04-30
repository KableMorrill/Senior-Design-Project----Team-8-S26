using UnityEngine;

public class Launchpad : MonoBehaviour
{
    #region Launch Variables
    [SerializeField] float HorizontalLaunchVelocity;
    [SerializeField] float VerticalLaunchVelocity;
    #endregion


    void OnTriggerEnter2D(Collider2D other)
    {
        //If the player hit this checkpoint (not an enemy, etc.)
        if(other.gameObject.name == "Body")
        {
            //Get references to the player's controller and state machine
            PlayerStateMachine playerSM = other.GetComponentInParent<PlayerStateMachine>();
            if(playerSM == null)
            {
                Debug.LogWarning("This launchpad could not find a reference to PlayerStateMachine!");
                return;
            }
            PlayerController playerController = playerSM.PlayerController;
            if(playerController == null)
            {
                Debug.LogWarning("This launchpad could not find a reference to PlayerController!");
                return;
            }

            //If the player is airborne, launch the player
            if(playerSM.GetCurrentParentState() == "PlayerAirborneState")
            {
                playerController.LaunchPlayer(HorizontalLaunchVelocity, VerticalLaunchVelocity);
            }
        }
    }
}
