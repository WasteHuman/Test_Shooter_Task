using UnityEngine;

namespace Scripts
{
    public class DebugRaycast : MonoBehaviour
    {
        [SerializeField] private float _range = 100f;
        [SerializeField] private LayerMask _impactLayers;

        private void Update()
        {
            if (Input.GetButton("Fire1"))
            {
                if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, _range, _impactLayers))
                {
                    Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.red, 2f);
                    Debug.Log("Hit: " + hit.collider.name);
                }
                else
                    Debug.DrawRay(transform.position, transform.forward * _range, Color.green, 2f);
            }
        }
    }
}