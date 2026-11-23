using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CarSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CarData> availableCars;
    [SerializeField] private Transform previewSpawnPoint;
    [SerializeField] private float rotationSpeed = 25f;

    [SerializeField] private TextMeshProUGUI carNameText;
    [SerializeField] private Slider speedSlider;
    [SerializeField] private Slider handlingSlider;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button startButton;

    [SerializeField] private string gameSceneName = "GameScene";

    [SerializeField] private InputActionReference navigateAction;
    [SerializeField] private InputActionReference submitAction;

    private int _currentIndex = 0;
    private GameObject _currentPreviewInstance;

    public static CarData SelectedCar {  get; private set; }

    private void OnEnable()
    {
        nextButton.onClick.AddListener(NextCar);
        prevButton.onClick.AddListener(PreviousCar);
        startButton.onClick.AddListener(StartGame);

        if(navigateAction != null)
        {
            navigateAction.action.Enable();
            navigateAction.action.performed += OnNavigatePerformed;
        }

        if(submitAction != null)
        {
            submitAction.action.Enable();
            submitAction.action.performed += OnSubmitPerformed;
        }
    }

    private void OnDisable()
    {
        nextButton.onClick.RemoveListener(NextCar);
        prevButton.onClick.RemoveListener(PreviousCar);
        startButton.onClick.RemoveListener(StartGame);

        if (navigateAction != null)
        {
            navigateAction.action.performed -= OnNavigatePerformed;
            navigateAction.action.Disable();
        }

        if (submitAction != null)
        {
            submitAction.action.performed -= OnSubmitPerformed;
            submitAction.action.Disable();
        }
    }

    private void Start()
    {
        if (availableCars == null || availableCars.Count == 0)
        {
            Debug.LogError("Araç listesi boş");
            return;
        }

        _currentIndex = PlayerPrefs.GetInt("SelectedCarIndex", 0);

        if(_currentIndex >= availableCars.Count)_currentIndex = 0;
        UpdateCarDisplay();
    }

    private void Update()
    {
        if(_currentPreviewInstance != null)
        {
            _currentPreviewInstance.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnNavigatePerformed(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        if (input.x > 0.5f) NextCar();
        else if (input.x < -0.5f) PreviousCar();
    }

    private void OnSubmitPerformed(InputAction.CallbackContext context)
    {
        StartGame();
    }

    public void NextCar()
    {
        _currentIndex = (_currentIndex + 1) % availableCars.Count;
        UpdateCarDisplay();
    }

    public void PreviousCar()
    {
        _currentIndex--;
        if (_currentIndex < 0) _currentIndex = availableCars.Count - 1;
        UpdateCarDisplay();
    }

    private void UpdateCarDisplay()
    {
        CarData currentCar = availableCars[_currentIndex];
        SelectedCar = currentCar;

        carNameText.text = currentCar.carName;
        speedSlider.value = currentCar.speedStat / 100f;
        handlingSlider.value = currentCar.handlingStat / 100f;

        if(_currentPreviewInstance != null)
        {
            Destroy(_currentPreviewInstance);
        }

        if(currentCar.menuPreviewPrefab != null)
        {
            _currentPreviewInstance = Instantiate(
                    currentCar.menuPreviewPrefab,
                    previewSpawnPoint.position,
                    previewSpawnPoint.rotation,
                    previewSpawnPoint
                );
        }
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("SelectedCarIndex", _currentIndex);
        PlayerPrefs.Save();

        SceneManager.LoadScene(gameSceneName);
    }


}
