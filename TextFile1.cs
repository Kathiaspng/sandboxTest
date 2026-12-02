using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10;
    [SerializeField] private float _rotationSpeed = 10;
    [SerializeField] private Transform _headTransform;
    
    private Rigidbody _rb;
    private Animator _animator;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {

        float run = Input.GetKey("left shift");
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0, vertical);
        transform.Translate(movement * (Time.deltaTime * _moveSpeed * run), Space.Self);
        
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        transform.Rotate(Vector3.up * (mouseX * (Time.deltaTime * _rotationSpeed)));
        _headTransform.Rotate(Vector3.right * (-mouseY * (Time.deltaTime * _rotationSpeed)));
        
        _animator.SetFloat("Right", Input.GetAxis("Horizontal"));
        _animator.SetFloat("Forward", Input.GetAxis("Vertical"));

    }
}
