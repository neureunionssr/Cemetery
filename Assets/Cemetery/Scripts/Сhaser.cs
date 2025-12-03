using Unity.VisualScripting;
using UnityEngine;

public class Сhaser : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float _speed = 3f;
    private bool _is_chasing = false;
    // Update is called once per frame
    void Update()
    {
        Debug.Log("Distance=" + Vector3.Distance(transform.position, target.position));
        if (_is_chasing)
        {
            Chasing();
        }
        else
        {
            Idle();
        }
    }

    void Idle()
    {
        
        if (Vector3.Distance(transform.position, target.position) > 5)
        {
            _is_chasing = true;  
        }
    }

    void Chasing()
    {
        if (Vector3.Distance(transform.position, target.position) < 0.5)
        {
            _is_chasing = false;
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, target.position, _speed * Time.deltaTime);
        }
    }
}
