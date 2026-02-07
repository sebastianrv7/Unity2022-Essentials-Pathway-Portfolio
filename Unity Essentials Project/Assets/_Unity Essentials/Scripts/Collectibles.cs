using UnityEngine;

public class Collectibles : MonoBehaviour
{

    public float rotationSpeed;
    public GameObject onColletEffect;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0,rotationSpeed , 0);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);

            Instantiate(onColletEffect, transform.position, transform.rotation);
        }
        
    }
}
