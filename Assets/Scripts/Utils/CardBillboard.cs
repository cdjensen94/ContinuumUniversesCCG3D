using UnityEngine;
namespace TcgEngine.Utils
{
    public class CardBillboard : MonoBehaviour
    {
        private Camera cam;

        void Start()
        {
            cam = Camera.main;
        }

        void LateUpdate()
        {
            if (cam != null)
            {
                Vector3 dir = cam.transform.position - transform.position;
                dir.y = 0f; // Optional: lock to horizontal plane
                transform.forward = -dir.normalized;
            }
        }
    }
}