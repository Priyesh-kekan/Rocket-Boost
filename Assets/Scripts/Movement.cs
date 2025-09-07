using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Input actions")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;

    [Header("component refrences")]
    private Rigidbody rb;
    private AudioSource audioSource;
    [SerializeField] private AudioClip sfxThrust;
    [SerializeField] private ParticleSystem vfxThrust;
    [SerializeField] private ParticleSystem vfxLeftThrust;
    [SerializeField] private ParticleSystem vfxRightThrust;


    [Header("Power values")]
    [SerializeField] private float thrustPower;
    [SerializeField] private float RotationPower;
    
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        ProcessThrust();

    }

    private void Update()
    {
        ProcessRotation();

    }

    private void ProcessRotation()
    {
        ;
        float rotationValue = rotation.ReadValue<float>();
        if (rotationValue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationValue * Vector3.forward * RotationPower * Time.deltaTime);
            rb.freezeRotation = false;
        }
        else
        {
            vfxLeftThrust.Stop();
            vfxRightThrust.Stop();
        }
        if (rotationValue == -1)
        {
            vfxRightThrust.Play();
        }
        else if (rotationValue == 1)
        {
            vfxLeftThrust.Play();
        }
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {   
            vfxThrust.Play();
            //Debug.Log("space is pressed");
            if(!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(sfxThrust);
            }
            rb.AddRelativeForce(Vector3.up * thrustPower * Time.deltaTime);
        }
        else
        {
            audioSource.Stop();
            vfxThrust.Stop();
        }
    }

}
