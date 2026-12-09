using UnityEngine;

public class RotateMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 20f * Time.deltaTime, 10f * Time.deltaTime);
    }
}
