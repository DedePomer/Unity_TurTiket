using UnityEngine;


public class PlayerVisual : MonoBehaviour
{
    private const string IS_RUNNING = "IsRunning";

    private Animator _animator;
    private PlayerController _playerController;



    private void Start()
    {
        _playerController.RunningChanged += OnRunningChanged;
    }
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _playerController = GetComponent<PlayerController>();
    }
    private void OnDestroy()
    {
        _playerController.RunningChanged -= OnRunningChanged;
    }

    private void OnRunningChanged(bool isRunning)
    {
        _animator.SetBool(IS_RUNNING, _playerController.isRunning);
    }

}
