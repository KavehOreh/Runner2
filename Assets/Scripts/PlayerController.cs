using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private int speed = 3;
    private int lineToMove = 1;
    private int lineDistance = 3;
    private float baseX; // Сохраняем начальную X-позицию

    void Start()
    {
        controller = GetComponent<CharacterController>();
        baseX = transform.position.x; // Сохраняем начальную X-координату
    }

    private void FixedUpdate()
    {
        controller.Move(Vector3.forward * Time.deltaTime * speed);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            if (lineToMove < 2)
            {
                lineToMove++;
            }
        }

        if (Input.GetKey(KeyCode.A))
        {
            if (lineToMove > 0)
            {
                lineToMove--;
            }
        }

        // Рассчитываем новую позицию
        Vector3 targetPosition = transform.position; // Сохраняем текущую позицию

        // Меняем только X
        if (lineToMove == 0) targetPosition.x = baseX - lineDistance;
        else if (lineToMove == 2) targetPosition.x = baseX + lineDistance;
        else targetPosition.x = baseX; // lineToMove == 1

        transform.position = targetPosition;
    }
}