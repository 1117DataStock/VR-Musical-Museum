using UnityEngine;

public class ReticleFollower : MonoBehaviour
{

    public float distance = 2f;

    void LateUpdate()
    {
        if (Camera.main == null) return; // <- Add this too

        Transform cam = Camera.main.transform;
        transform.position = cam.position + cam.forward * distance;
        transform.rotation = Quaternion.LookRotation(transform.position - cam.position);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
