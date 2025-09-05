using UnityEngine;

public class ThrowableGun : ThrowableWeapon
{
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearDamping = 2f;
        rb.angularDamping = 2f;
    }
}
