using UnityEngine;
using UnityEngine.InputSystem;

public class ExInput : MonoBehaviour
{
    InputAction grabAction;

    [SerializeField]
    SpringJoint joint; //because springs are fun

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grabAction = InputSystem.actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        if (grabAction.WasPressedThisFrame())
        {
            Debug.Log("Grab action triggered");
            RaycastHit hit;
            if(Physics.Raycast(transform.position, transform.forward, out hit, 5f))
            {
                Debug.Log("Hit: " + hit.collider.name);
                if (hit.rigidbody != null)
                {
                    hit.transform.position = transform.position;
                    joint.connectedBody = hit.rigidbody;
                }
            }
        }
        if(grabAction.WasReleasedThisFrame())
        {
            joint.connectedBody = null;
        }   

        
    }
}
