using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeView : MonoBehaviour
{
    [SerializeField] private InputAction leftAction;
    [SerializeField] private InputAction rightAction;

    [SerializeField] private CinemachineCamera leftCam;
    [SerializeField] private CinemachineCamera rightCam;

    [SerializeField] private GameObject rightArrow;
    [SerializeField] private GameObject leftArrow;

    private void OnEnable()
    {
        leftAction.Enable();
        rightAction.Enable();
    }

    private void OnDisable()
    {
        leftAction.Disable();
        rightAction.Disable();
    }

    private void Start()
    {
        leftArrow.SetActive(false);
        rightArrow.SetActive(true);
    }

    void Update()
    {
        if (GameManager.GameIsRunning)
        {
            if (leftAction.triggered)
            {
                //Debug.Log("Move left!");
                SoundEffectManager.Play("Move");
                leftCam.Priority = 11;
                rightCam.Priority = 10;
                leftArrow.SetActive(false);
                rightArrow.SetActive(true);
            }
            if (rightAction.triggered)
            {
                //Debug.Log("Move right!");
                SoundEffectManager.Play("Move");
                leftCam.Priority = 10;
                rightCam.Priority = 11;
                rightArrow.SetActive(false);
                leftArrow.SetActive(true);
            }
        }
    }
}
