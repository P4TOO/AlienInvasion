using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TopDown.Movement;

public class PlayerAwarenessController : MonoBehaviour
{
    public bool AwareofPlayer { get; private set;  }

    public Vector2 DirectionToPlayer { get; private set; }

    [SerializeField]
    private float _playerAwarenessDistance;

    private Transform _player;

    private void Awake()
    {
        _player = FindFirstObjectByType<PlayerMovement>().transform;

    }

    // Update is called once per frame
    void Update()
    {
        Vector2 enemyToPlayerVector = _player.position - transform.position;
        DirectionToPlayer = enemyToPlayerVector.normalized;

        if (enemyToPlayerVector.magnitude <= _playerAwarenessDistance)
        {
            AwareofPlayer = true;
        }
        else
        {
            AwareofPlayer = false;
        }
    }
}
