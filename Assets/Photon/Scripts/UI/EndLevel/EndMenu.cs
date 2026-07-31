using UnityEngine;

public class EndMenu : MonoBehaviour
{
    [SerializeField] private Rigidbody Rigidbody;
    public GameObject endMenu;
    public GameObject timerDisplay;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            endMenu.SetActive(true);
            timerDisplay.SetActive(false);
            Time.timeScale = 0f;
        }
    }
}