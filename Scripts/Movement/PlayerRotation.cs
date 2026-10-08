using UnityEngine;
using UnityEngine.InputSystem;


namespace TopDown.Movement
{
    //Determine mouse position and look that way
    public class PlayerRotation : Rotator
    {
        [Header("Torso & Legs")]
        [SerializeField] private Transform torso;
        [SerializeField] private Transform legs;

        [Header("Mover Reference")]
        [SerializeField] private Mover playerMover;
        private void OnLook(InputValue value)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(value.Get<Vector2>());
            LookAt(torso, mousePosition);
        }

        // private void Update()
        // {
        //     //Rotate legs to face the movement direction
        //     Vector3 legsLookPoint = transform.position + new Vector3(playerMover.CurrentInput.x, playerMover.CurrentInput.y);
        //     LookAt(legs, Vector3.zero);
        // }
        [SerializeField] private bool lockLegsToTorso = true;

        private void Update()
        {
            if (lockLegsToTorso)
            {
                legs.rotation = torso.rotation;
            }
            else
            {
                Vector3 legsLookPoint = transform.position + new Vector3(playerMover.CurrentInput.x, playerMover.CurrentInput.y);
                LookAt(legs, legsLookPoint);
            }
        }

    }
}
