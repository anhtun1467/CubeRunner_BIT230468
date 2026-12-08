using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameInterface : MonoBehaviour
{
    private Canvas canvas;
    private Font font;
    // Dựng HUD theo tỉ lệ màn hình, dùng chung cho PC và điện thoại.
    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var nav = GetComponent<Navigation>();
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            Label("CUBE RUNNER", 76, 95);
            Label("Nhặt hết 6 đồng xu   •   WASD / phím mũi tên / kéo cảm ứng", 23, 8);
            ActionButton("Play", -95, nav.Play);
        }
        else
        {
            var round = GetComponent<RoundController>();
            round.score = Label("", 26, -30);
            var r = round.score.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1);
            round.victory = ActionButton("Đã nhặt hết xu!   •   Về Menu", 0, nav.Menu);
            round.victory.SetActive(false);
        }
    }

    Text Label(string caption, int size, float y)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var t = go.GetComponent<Text>();
        t.rectTransform.SetParent(canvas.transform, false);
        t.rectTransform.sizeDelta = new Vector2(1000, 100);
        t.rectTransform.anchoredPosition = new Vector2(0, y);
        t.font = font;
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.text = caption;
        t.raycastTarget = false;
        return t;
    }

    GameObject ActionButton(string caption, float y, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(canvas.transform, false);
        rect.sizeDelta = new Vector2(420, 70);
        rect.anchoredPosition = new Vector2(0, y);
        go.GetComponent<Image>().color = new Color(0.04f, 0.42f, 0.47f);
        var button = go.GetComponent<Button>();
        button.targetGraphic = go.GetComponent<Image>();
        button.onClick.AddListener(action);
        var t = Label(caption, 28, 0);
        t.rectTransform.SetParent(rect, false);
        t.rectTransform.sizeDelta = rect.sizeDelta;
        return go;
    }
}
