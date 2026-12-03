using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    float speed;
    float bounds = 8.268f;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        float xinput = Input.GetAxisRaw("Horizontal");
        float newpositionx = transform.position.x + speed * xinput * Time.deltaTime;
        if (newpositionx <= bounds && newpositionx >= -bounds)
        {
            transform.position += new Vector3(speed * xinput * Time.deltaTime, 0f, 0f);
        }
       
    }
}
