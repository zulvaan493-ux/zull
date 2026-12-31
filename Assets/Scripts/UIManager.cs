using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

public class UIManager : MonoBehaviour
{
    GameObject menuPanel, gameOverPanel;
    Text scoreText, finalText;
    Font font;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        scoreText = MakeText(canvas.transform, "", 40, 310);

        menuPanel = MakePanel(canvas.transform);
        MakeText(menuPanel.transform, "COIN RUNNER 3D", 72, 130);
        MakeText(menuPanel.transform, "A/D atau panah kiri/kanan untuk bergerak", 30, 40);
        MakeButton(menuPanel.transform, "START GAME", -70, () => GameManager.Instance.StartGame());

        gameOverPanel = MakePanel(canvas.transform);
        MakeText(gameOverPanel.transform, "GAME OVER", 72, 130);
        finalText = MakeText(gameOverPanel.transform, "", 36, 40);
        MakeButton(gameOverPanel.transform, "RESTART", -60, () => GameManager.Instance.Restart());
        MakeButton(gameOverPanel.transform, "MAIN MENU", -150, () => GameManager.Instance.BackToMenu());
    }

    void Update()
    {
        // Enter sebagai jalan pintas Start / Restart
#if ENABLE_INPUT_SYSTEM
        bool enter = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
#else
        bool enter = Input.GetKeyDown(KeyCode.Return);
#endif
        if (!enter) return;
        if (GameManager.Instance.IsGameOver) GameManager.Instance.Restart();
        else if (!GameManager.Instance.IsPlaying) GameManager.Instance.StartGame();
    }

    public void ShowMenu() { Show(true, false, false); }
    public void ShowGame() { Show(false, false, true); }
    public void SetScore(int score) { scoreText.text = "Koin: " + score; }

    public void ShowGameOver(int score)
    {
        finalText.text = "Skor akhir: " + score;
        Show(false, true, false);
    }

    void Show(bool menu, bool over, bool hud)
    {
        menuPanel.SetActive(menu);
        gameOverPanel.SetActive(over);
        scoreText.gameObject.SetActive(hud);
    }

    GameObject MakePanel(Transform parent)
    {
        GameObject panel = new GameObject("Panel", typeof(Image));
        panel.transform.SetParent(parent, false);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
        RectTransform r = panel.GetComponent<RectTransform>();
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
        return panel;
    }

    Text MakeText(Transform parent, string content, int size, float y)
    {
        Text t = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        t.transform.SetParent(parent, false);
        t.font = font;
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.text = content;
        t.rectTransform.sizeDelta = new Vector2(900, 90);
        t.rectTransform.anchoredPosition = new Vector2(0, y);
        return t;
    }

    void MakeButton(Transform parent, string label, float y, UnityAction action)
    {
        GameObject b = new GameObject(label, typeof(Image), typeof(Button));
        b.transform.SetParent(parent, false);
        b.GetComponent<Image>().color = new Color(1f, 0.5f, 0f);
        RectTransform r = b.GetComponent<RectTransform>();
        r.sizeDelta = new Vector2(300, 70);
        r.anchoredPosition = new Vector2(0, y);
        b.GetComponent<Button>().onClick.AddListener(action);
        MakeText(b.transform, label, 30, 0);
    }
}
