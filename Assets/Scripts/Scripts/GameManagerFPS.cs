using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerFPS : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponFPS weapon;

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI targetsText;
    [SerializeField] private GameObject crosshair;

    [Header("End Game Panel")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private Button restartButton;

    private int totalTargets;
    private int destroyedTargets;
    private bool gameEnded;

    private void Awake()
    {
        Time.timeScale = 1f;
        TargetFPS[] targets = FindObjectsByType<TargetFPS>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        totalTargets = targets.Length;

        if (endPanel != null) endPanel.SetActive(false);
        if (crosshair != null) crosshair.SetActive(true);
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
    }

    private void OnEnable()
    {
        TargetFPS.OnTargetDestroyed += HandleTargetDestroyed;
    }

    private void OnDisable()
    {
        TargetFPS.OnTargetDestroyed -= HandleTargetDestroyed;
    }

    private void Start()
    {
        UpdateHUD();
    }

    private void Update()
    {
        if (gameEnded) return;

        UpdateHUD();

        if (weapon != null && !weapon.IsReloading && weapon.TotalAmmo <= 0 && destroyedTargets < totalTargets)
        {
            if (FindObjectsByType<ProjectileFPS>(FindObjectsSortMode.None).Length == 0)
            {
                EndGame(false);
            }
        }
    }

    private void HandleTargetDestroyed(TargetFPS target)
    {
        if (gameEnded) return;

        destroyedTargets++;
        UpdateHUD();

        if (destroyedTargets >= totalTargets)
        {
            EndGame(true);
        }
    }

    private void UpdateHUD()
    {
        if (weapon != null && ammoText != null)
        {
            ammoText.text = weapon.IsReloading
                ? "Recargando..."
                : $"Munición: {weapon.CurrentAmmo}/{weapon.MagazineSize} | Reserva: {weapon.AmmoInMyInventory}";
        }

        if (targetsText != null)
        {
            targetsText.text = $"Dianas: {destroyedTargets}/{totalTargets}";
        }
    }

    private void EndGame(bool victory)
    {
        gameEnded = true;
        UpdateHUD();

        if (crosshair != null) crosshair.SetActive(false);

        if (endPanel != null)
        {
            endPanel.transform.SetAsLastSibling();
            endPanel.SetActive(true);
        }

        if (resultText != null)
        {
            resultText.gameObject.SetActive(true);
            resultText.text = victory ? "¡VICTORIA!" : "DERROTA - Sin munición";
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}