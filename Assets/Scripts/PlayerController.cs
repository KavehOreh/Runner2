using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private int speed = 3;
    private int lineToMove = 1;
    private int lineDistance = 3;
    private float baseX;
    public float jumpHeight = 2f;
    private Vector3 velocity;
    private float gravity = -9.81f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        baseX = transform.position.x;
    }

    void Update()
    {
        // Двигаемся вперед
        controller.Move(Vector3.forward * Time.deltaTime * speed);

        // Переключение линий (влево/вправо)
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (lineToMove < 2)
            {
                lineToMove++;
            }
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (lineToMove > 0)
            {
                lineToMove--;
            }
        }

        // Перемещение по X (на нужную линию)
        float targetX = baseX + (lineToMove - 1) * lineDistance;
        Vector3 moveToLine = new Vector3(targetX - transform.position.x, 0, 0);
        controller.Move(moveToLine);

        // Прыжок
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Гравитация и вертикальное движение
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
