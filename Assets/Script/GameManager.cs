using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    static bool menuShown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { menuShown = false; }

    [Header("UI")]
    [SerializeField] TMP_Text coinText;
    [SerializeField] TMP_Text messageText;
    [SerializeField] GameObject startPanel;
    [SerializeField] TMP_Text promptText;

    [Header("Referensi")]
    [SerializeField] Transform player;
    [SerializeField] LevelGenerator levelGenerator;

    [Header("Pengaturan")]
    [SerializeField] float fallLimit = -15f;
    [SerializeField] int coinsToWin = 100;

    int coins, lastTenth = -1, bossHp, bossMax;
    float timer;
    bool started, ended, bossPhase;

    void Awake()
    {
        Instance = this;
        started = menuShown || startPanel == null;
        if (startPanel != null) startPanel.SetActive(!started);
        Time.timeScale = started ? 1f : 0f;
        if (messageText != null) messageText.text = "";
        UpdateText();
    }

    public void AddCoin() { AddCoins(1); }

    public void AddCoins(int n)
    {
        if (ended || bossPhase) return;
        coins += n;
        UpdateText();
        if (coins >= coinsToWin) StartBossPhase();
    }

    void StartBossPhase()
    {
        if (levelGenerator == null || !levelGenerator.HasBoss)
        {
            Win();
            return;
        }
        bossPhase = true;
        levelGenerator.StartBoss();
        ShowMessage("BOSS MUNCUL DI DEPAN!", 3f);
        UpdateText();
    }

    public void SetBossHp(int hp, int max)
    {
        bossHp = hp;
        bossMax = max;
        UpdateText();
    }

    void ShowMessage(string msg, float seconds)
    {
        if (messageText == null) return;
        messageText.text = msg;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), seconds);
    }

    void ClearMessage()
    {
        if (!ended && messageText != null) messageText.text = "";
    }

    static string FormatTime(float t)
    {
        int m = (int)(t / 60f);
        return m.ToString("00") + ":" + (t % 60f).ToString("00.0");
    }

    void UpdateText()
    {
        string first = bossPhase
            ? "BOSS " + bossHp + "/" + bossMax
            : "Koin: " + coins + " / " + coinsToWin;
        coinText.text = first + "\nWaktu: " + FormatTime(timer);
    }

    public void Win()
    {
        if (ended) return;
        Sfx.PlayWin();
        float best = PlayerPrefs.GetFloat("BestTime", 0f);
        bool record = best <= 0f || timer < best;
        if (record)
        {
            best = timer;
            PlayerPrefs.SetFloat("BestTime", best);
            PlayerPrefs.Save();
        }
        End("MENANG!\nWaktu: " + FormatTime(timer) + (record ? "  (REKOR BARU!)" : "")
            + "\nRekor: " + FormatTime(best) + "\nTekan R untuk main lagi");
    }

    public void GameOver()
    {
        if (ended) return;
        Sfx.PlayHit();
        CameraController.Shake(0.3f, 0.25f);

        int bestCoins = PlayerPrefs.GetInt("BestCoins", 0);
        if (coins > bestCoins)
        {
            bestCoins = coins;
            PlayerPrefs.SetInt("BestCoins", bestCoins);
            PlayerPrefs.Save();
        }
        End("GAME OVER\nKoin: " + coins + "  |  Terbanyak: " + bestCoins + "\nTekan R untuk mengulang");
    }

    void End(string msg)
    {
        if (ended) return;
        ended = true;
        if (messageText != null) messageText.text = msg;
        Time.timeScale = 0f;
    }

    void Update()
    {
        var kb = Keyboard.current;

        if (!started)
        {
            if (promptText != null)
                promptText.alpha = 0.35f + 0.65f * Mathf.PingPong(Time.unscaledTime * 1.5f, 1f);

            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                started = true;
                menuShown = true;
                if (startPanel != null) startPanel.SetActive(false);
                Time.timeScale = 1f;
            }
            return;
        }

        if (!ended)
        {
            timer += Time.deltaTime;
            int tenth = (int)(timer * 10f);
            if (tenth != lastTenth) { lastTenth = tenth; UpdateText(); }

            if (player.position.y < fallLimit) GameOver();
        }
        else if (kb != null && kb.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}