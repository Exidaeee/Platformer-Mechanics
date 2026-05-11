using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Vector3 _target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _target = pointB.position;
    
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target, speed * Time.deltaTime);
        if (Vector3.Distance(_target, transform.position) < 0.05f) _target = _target == pointB.position ? pointA.position: pointB.position ;
    }
}
