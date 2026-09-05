using UnityEngine;

public class ShoppingGoal : MonoBehaviour
{
    [SerializeField]
    private ShoppingMissionManager missionManager;

    private void OnTriggerEnter(Collider other)
    {
        Cart_moving cart =
            other.GetComponentInParent<Cart_moving>();

        if (cart == null)
        {
            return;
        }

        if (missionManager == null)
        {
            Debug.LogError(
                "ShoppingGoalにShoppingMissionManagerが設定されていません"
            );

            return;
        }

        missionManager.TryCompleteMission();
    }
}