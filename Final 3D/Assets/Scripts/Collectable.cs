using UnityEngine;

// Add an enum to represent an item's rarity.


public class Collectable : MonoBehaviour
{
    // Add a member varible to represent each collectable's rarity. Make sure
    //      it can be tuned from the Inspector.

    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    private void Start ()
    {
        _gameController = FindFirstObjectByType<GameController>();
        _rigidbody = GetComponent<Rigidbody>();
        _colliders = GetComponentsInChildren<Collider>();

    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Collect(Transform katamari, Vector3 sphereCenter)
    {
        foreach (Collider itemCollider in _colliders)
        {
            itemCollider.enabled = false;
        }
        // Disable all of this object's colliders.

        // This line sets the rigidbody to kinematic so it'll stop using physics.
        // (You don't need to change this.)
        _rigidbody.isKinematic = true;
        transform.SetParent(katamari, true);
        transform.position = sphereCenter;

        // Tell the GameController that we collected this item.
    }

    // ------------------------------------------------------------------------
    // You might want to add parameters to this method.
    public void Drop(Vector3 dropPosition)
    {
        transform.SetParent(null, true);
        transform.position = dropPosition;
        
        foreach (Collider itemCollider in _colliders)
        {
            itemCollider.enabled = true;
        }
        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(Vector3.up * 4f, ForceMode.VelocityChange);

        
    }
}