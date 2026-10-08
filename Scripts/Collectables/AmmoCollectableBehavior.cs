using TopDown.Shooting;
using UnityEngine;

public class AmmoCollectableBehavior : MonoBehaviour, ICollectableBehavior
{
    [SerializeField] private int _ammoAmount;

    public void OnCollected(GameObject player)
    {
        player.GetComponent<GunController>().AddAmmo(_ammoAmount);
    }
}
