using UnityEngine;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This script allows you to create a flying game object from one point to another.
    /// </summary>
    /// <remarks>
    /// The original game object also performs a smooth rotation to the target point.
    /// </remarks>
    public class SmoothMovementWithRotation : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float moveSpeed = 2.0f;
        [SerializeField] private float rotationSpeed = 1.75f;

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
            Quaternion direction = Quaternion.LookRotation(target.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, direction, rotationSpeed * Time.deltaTime);
        }
    }
}



/*

How to use:
1. Attach this script to a moving game object.
2. In the 'target' field in the Inspector window, assign the target game object Transform.
3. Regulate the 'moveSpeed' and 'rotationSpeed' fields for your needs.

*/