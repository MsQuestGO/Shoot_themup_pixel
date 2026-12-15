using UnityEngine;

public class MoveBakground : MonoBehaviour
{
    public float backgroundspeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

        transform.position += Vector3.left * Time.deltaTime * backgroundspeed;

    }
}
