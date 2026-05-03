using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlayerInputManager;

public class Player : MonoBehaviour
{
    private int velocity = 5;
    private Vector2 inputPlayer;

    private void Awake()
    {
        PlayerInputManager.SwitchControlMap(ControlMap.Player);
    }

    void Start()
    {
        
    }

    void Update()
    {
        inputPlayer = PlayerInputManager.Actions.Player.Move.ReadValue<Vector2>();

        Vector3 move = (transform.forward * inputPlayer.y
            + transform.right * inputPlayer.x)
            * velocity * Time.deltaTime;

        transform.position += move;
    }
}
