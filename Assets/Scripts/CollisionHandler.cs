using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private AudioClip sfxCrash;
    [SerializeField] private AudioClip sfxFinish;
    [SerializeField] private ParticleSystem vfxCrash;
    [SerializeField] private ParticleSystem vfxFinish;
    

    private AudioSource audioSource;

    [SerializeField] float delayTime = 2f;
    bool isControllable = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (isControllable)
        {
            return;
        }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly object" + collision.gameObject.tag);
                break;

            case "Fuel":
                Debug.Log("Fuel object");
                break;

            case "Finish":
                Debug.Log("Level Complete");
                StartFinishSequence();
                break;
             
            default:
                Debug.Log("Explode");
                StartCrashSequence();
                break;
        }
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("Load next Level");
            LoadNextLevel();
        }
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isControllable = !isControllable;
        }
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

    private void StartCrashSequence()
    {   
        vfxCrash.Play();
        audioSource.PlayOneShot(sfxCrash);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delayTime);
        isControllable = true;
    }

    private void StartFinishSequence()
    {   
        vfxFinish.Play();
        isControllable = true;
        audioSource.Stop();
        audioSource.PlayOneShot(sfxFinish);
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", delayTime);
    }

    private void ReloadScene()
    {   
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }

    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (currentIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            nextIndex = 0;
        }
        SceneManager.LoadScene(nextIndex);
    }
}
