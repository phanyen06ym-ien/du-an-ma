using DuAnMa.Match;
using UnityEngine;
using UnityEngine.UI;

namespace DuAnMa.UI
{
    [DisallowMultipleComponent, RequireComponent(typeof(MatchManager))]
    public sealed class MatchHud : MonoBehaviour
    {
        private MatchManager _match;
        private RectTransform _canvas;
        private RectTransform _safe;
        private RectTransform _dialog;
        private Rect _lastArea;
        private Vector2 _lastSize;
        private Text _player;
        private Text _opponent;
        private Text _clock;
        private GameObject _overlay;
        private Text _title;
        private Text _action;
        private int _seconds = -1;

        private bool _paused;
        private bool _inBackground;
        private bool _lostFocus;
        private float _previousScale;

        private void OnApplicationPause(bool paused)
        {
            _inBackground = paused;
            if (paused)
            {
                PauseMatch();
            }
        }

        private void OnApplicationFocus(bool focused)
        {
            _lostFocus = !focused;
            if (!focused)
            {
                PauseMatch();
            }
        }

        private void PauseMatch()
        {
            if (_paused || !isActiveAndEnabled || !_match.IsRunning)
            {
                return;
            }

            // FixedUpdate dung ca dong ho, hoi sinh va vat ly. UI van nhan cham.
            _previousScale = Time.timeScale;
            Time.timeScale = 0f;
            _paused = true;
            ShowDialog("Tạm dừng", "Tiếp tục");
        }

        private void ReleasePause()
        {
            if (!_paused)
            {
                return;
            }

            _paused = false;
            Time.timeScale = _previousScale;
            _overlay.SetActive(false);
        }

        private void Awake()
        {
            _match = GetComponent<MatchManager>();
            _canvas = Rect("Match HUD", transform, Vector2.zero, Vector2.one);
            Canvas canvas = _canvas.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            _safe = Rect("Safe Area", _canvas, Vector2.zero, Vector2.one);
            var bar = Rect("Score", _safe, new Vector2(.16f, .87f), new Vector2(.84f, .98f));
            Panel(bar, new Color(.04f, .07f, .14f, .94f));
            _player = Label("Player", bar, 0, .36f, 30, new Color(.4f, .95f, 1));
            _opponent = Label("Opponent", bar, .64f, 1, 30, new Color(1, .65f, .48f));
            _clock = Label("Clock", bar, .36f, .64f, 40, Color.white);

            var shade = Rect("Overlay", _canvas, Vector2.zero, Vector2.one);
            _overlay = shade.gameObject;
            Panel(shade, new Color(.02f, .04f, .1f, .82f)).raycastTarget = true;
            _dialog = Rect("Dialog", shade, Vector2.zero, Vector2.one);
            var heading = Rect("Heading", _dialog, new Vector2(.1f, .5f), new Vector2(.9f, .7f));
            _title = Label("Result", heading, 0, 1, 62, Color.white);
            var button = Rect("Action", _dialog, new Vector2(.34f, .31f), new Vector2(.66f, .45f));
            var background = Panel(button, new Color(.35f, .94f, .86f));
            background.raycastTarget = true;
            var control = button.gameObject.AddComponent<Button>();
            control.targetGraphic = background;
            control.onClick.AddListener(Confirm);
            _action = Label("Caption", button, .05f, .95f, 34, new Color(.04f, .07f, .14f));
            _overlay.SetActive(false);
        }

        private void OnEnable()
        {
            _canvas.gameObject.SetActive(true);
            _match.LivesChanged += ShowLives;
            _match.MatchEnded += ShowResult;
            if (_match.IsRunning || _match.Result != MatchResult.None)
            {
                ShowLives(Side.Player, _match.LivesOf(Side.Player));
                ShowLives(Side.Opponent, _match.LivesOf(Side.Opponent));
                if (_match.Result != MatchResult.None)
                {
                    ShowResult(_match.Result);
                }
            }
        }

        private void OnDisable()
        {
            ReleasePause();
            _match.LivesChanged -= ShowLives;
            _match.MatchEnded -= ShowResult;
            _canvas.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            Rect area = Screen.safeArea;
            Vector2 size = new Vector2(Screen.width, Screen.height);
            if ((area != _lastArea || size != _lastSize) && size.x > 0 && size.y > 0 && area.width > 0 && area.height > 0)
            {
                _lastArea = area;
                _lastSize = size;
                _safe.anchorMin = _dialog.anchorMin = area.min / size;
                _safe.anchorMax = _dialog.anchorMax = area.max / size;
            }

            int seconds = Mathf.CeilToInt(_match.Remaining);
            if (_seconds != seconds)
            {
                _seconds = seconds;
                _clock.text = $"{seconds / 60:00}:{seconds % 60:00}";
            }
        }

        private void ShowLives(Side side, int lives)
        {
            if (side == Side.Player)
            {
                _player.text = $"BẠN   {lives}";
            }
            else
            {
                _opponent.text = $"ĐỐI THỦ   {lives}";
            }

            if (_match.IsRunning && !_paused)
            {
                _overlay.SetActive(false);
            }
        }

        private void ShowResult(MatchResult result)
        {
            ReleasePause();
            string title = result switch
            {
                MatchResult.PlayerWin => "Thắng",
                MatchResult.OpponentWin => "Thua",
                MatchResult.Draw => "Hòa",
                _ => string.Empty
            };
            ShowDialog(title, "Chơi lại");
        }

        private void ShowDialog(string title, string action)
        {
            _title.text = title;
            _action.text = action;
            _overlay.SetActive(true);
        }

        private void Confirm()
        {
            if (_paused)
            {
                if (!_inBackground && !_lostFocus)
                {
                    ReleasePause();
                }
                return;
            }

            if (_match.Result != MatchResult.None)
            {
                _match.StartMatch();
            }
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Image Panel(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(string name, Transform parent, float left, float right, int size, Color color)
        {
            var rect = Rect(name, parent, new Vector2(left, 0), new Vector2(right, 1));
            var label = rect.gameObject.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = size;
            label.resizeTextMinSize = 12;
            label.color = color;
            label.raycastTarget = false;
            return label;
        }
    }
}
