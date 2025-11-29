using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class UnitMovement : MonoBehaviour
{
    private Camera cam;
    private NavMeshAgent agent;

    public LayerMask ground;
    public bool isCommandToMove;

    private void Start()
    {
        cam = Camera.main;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        HandleMovementCommand();

        // Check if agent has reached destination
        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance)
        {
            isCommandToMove = false;
        }
        else
        {
            isCommandToMove = true;
        }
    }

    private void HandleMovementCommand()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
            {
                isCommandToMove = true;
                agent.SetDestination(hit.point);
            }
        }
    }

    // Optional: Allow other scripts to move the unit
    public void MoveToPosition(Vector3 position)
    {
        isCommandToMove = true;
        agent.SetDestination(position);
    }
}