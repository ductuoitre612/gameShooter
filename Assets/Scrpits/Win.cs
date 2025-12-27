using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinManager : MonoBehaviour
{
    public static WinManager Instance;

    [SerializeField] private int enemyKillsToWin = 10;
    private int currentKills = 0;

    [SerializeField] private GameObject winMenu;
    [SerializeField] private TextMeshProUGUI killCountText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateKillText();
    }

    public void AddKill()
    {
        currentKills++;
        UpdateKillText();

        if (currentKills >= enemyKillsToWin)
        {
            Win();
        }
    }

    private void Win()
    {
        if (winMenu != null)
            winMenu.SetActive(true);

        Time.timeScale = 0f;
    }

    private void UpdateKillText()
    {
        if (killCountText != null)
        {
            killCountText.text = "Kills: " + currentKills + "/" + enemyKillsToWin;
        }
    }

    public void ResetKills()
    {
        currentKills = 0;
        UpdateKillText();
    }
}