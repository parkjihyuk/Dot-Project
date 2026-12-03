using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Elevator
{
    /// <summary>코드로 UI를 만들어 층 선택 목록과 안내 메시지를 표시하고 키 입력을 처리한다.</summary>
    public sealed class ElevatorMenuUI : MonoBehaviour
    {
        private const string SelectedColor = "#FFFFFF";
        private const string NormalColor = "#7A7A7A";

        // 폰트 원본 도트 크기이며 Galmuri9는 9, Galmuri11은 11이다.
        private const float FontPixelSize = 9f;

        // 글자 크기는 폰트 원본 크기의 정수배로 맞춰야 번지지 않는다.
        private const float TitleSize = FontPixelSize * 4f;
        private const float BodySize = FontPixelSize * 3f;
        private const float HintSize = FontPixelSize * 3f;

        // 글자 사이를 도트 1칸만큼 띄우는 값이며 2칸이 필요하면 2를 곱한다.
        private const float CharacterSpacing = 100f / FontPixelSize;
        private const float ListLineSpacing = 12f;
        // 안내 메시지 박스의 크기이며 글자가 박스 안에 들어오도록 조절한다.
        private static readonly Vector2 MessageBoxSize = new Vector2(650f, 72f);
        // 안내 글자를 박스 안에서 위로 올리는 값이며 글자 도트 한 칸의 정수배여야 선명하다.
        private const float MessageTextOffsetY = BodySize / FontPixelSize * 3f;

        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private int sortingOrder = 100;

        private readonly StringBuilder builder = new StringBuilder();
        private GameObject panel;
        private GameObject messageBox;
        private TextMeshProUGUI titleText;
        private TextMeshProUGUI listText;
        private TextMeshProUGUI messageText;
        private IReadOnlyList<FloorData> destinations;
        private Action<FloorData> onSelected;
        private Action onCancelled;
        private int index;
        private int openedFrame;
        private float messageTimer;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (font == null)
            {
                Debug.LogWarning("ElevatorMenuUI: 한글을 표시할 TMP 폰트 에셋이 지정되지 않았다.", this);
            }

            ApplyPointFilter();
            BuildUI();
        }

        private void Update()
        {
            TickMessage();

            // 열린 프레임에는 같은 키 입력이 확정으로 처리되지 않도록 건너뛴다.
            if (!IsOpen || Time.frameCount == openedFrame)
            {
                return;
            }

            if (GameKeys.CancelPressed)
            {
                Hide();
                onCancelled?.Invoke();
            }
            else if (GameKeys.InteractPressed)
            {
                FloorData selected = destinations[index];
                Hide();
                onSelected?.Invoke(selected);
            }
            else if (GameKeys.PreviousPressed)
            {
                Move(-1);
            }
            else if (GameKeys.NextPressed)
            {
                Move(1);
            }
        }

        /// <summary>이동 가능한 층 목록을 열고 선택 또는 취소 결과를 콜백으로 전달한다.</summary>
        public void Open(string title, IReadOnlyList<FloorData> floors, Action<FloorData> selected, Action cancelled)
        {
            if (floors == null || floors.Count == 0)
            {
                return;
            }

            destinations = floors;
            onSelected = selected;
            onCancelled = cancelled;
            index = 0;
            openedFrame = Time.frameCount;
            titleText.text = title;
            RefreshList();
            panel.SetActive(true);
            IsOpen = true;
        }

        /// <summary>화면 중앙에 안내 문구를 지정한 시간 동안 표시한다.</summary>
        public void ShowMessage(string message, float seconds)
        {
            messageText.text = message;
            messageBox.SetActive(true);
            messageTimer = seconds;
        }

        /// <summary>도트 폰트가 번지지 않도록 아틀라스 텍스처를 Point 필터로 바꾼다.</summary>
        private void ApplyPointFilter()
        {
            if (font == null)
            {
                return;
            }

            foreach (Texture2D atlas in font.atlasTextures)
            {
                atlas.filterMode = FilterMode.Point;
            }
        }

        private void Hide()
        {
            IsOpen = false;
            panel.SetActive(false);
        }

        private void Move(int step)
        {
            index = (index + step + destinations.Count) % destinations.Count;
            RefreshList();
        }

        private void TickMessage()
        {
            if (messageTimer <= 0f)
            {
                return;
            }

            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f)
            {
                messageBox.SetActive(false);
            }
        }

        private void RefreshList()
        {
            builder.Clear();
            for (int i = 0; i < destinations.Count; i++)
            {
                bool selected = i == index;
                if (i > 0)
                {
                    builder.Append('\n');
                }

                builder.Append("<color=").Append(selected ? SelectedColor : NormalColor).Append('>')
                    .Append(selected ? "> " : "  ")
                    .Append(destinations[i].DisplayName)
                    .Append("</color>");
            }

            listText.text = builder.ToString();
        }

        private void BuildUI()
        {
            var canvasObject = new GameObject("ElevatorMenuCanvas", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960f, 540f);
            scaler.matchWidthOrHeight = 0.5f;

            panel = CreateImage("Panel", canvasObject.transform, new Color(0f, 0f, 0f, 0.8f));
            Stretch((RectTransform)panel.transform);

            titleText = CreateText("Title", panel.transform, TitleSize, TextAlignmentOptions.TopLeft);
            Place((RectTransform)titleText.transform, new Vector2(0f, 1f), new Vector2(60f, -50f), new Vector2(800f, 60f));

            listText = CreateText("List", panel.transform, BodySize, TextAlignmentOptions.TopLeft);
            listText.lineSpacing = ListLineSpacing;
            Place((RectTransform)listText.transform, new Vector2(0f, 1f), new Vector2(60f, -130f), new Vector2(800f, 360f));

            TextMeshProUGUI hintText = CreateText("Hint", panel.transform, HintSize, TextAlignmentOptions.BottomRight);
            hintText.text = $"이동 [{GameKeys.InteractLabel}]    취소 [{GameKeys.CancelLabel}]";
            Place((RectTransform)hintText.transform, new Vector2(1f, 0f), new Vector2(-60f, 40f), new Vector2(600f, 50f));

            messageBox = CreateImage("MessageBox", canvasObject.transform, new Color(0f, 0f, 0f, 0.75f));
            Place((RectTransform)messageBox.transform, new Vector2(0.5f, 0.5f), Vector2.zero, MessageBoxSize);
            messageText = CreateText("Message", messageBox.transform, BodySize, TextAlignmentOptions.Center);
            Stretch((RectTransform)messageText.transform);
            ((RectTransform)messageText.transform).anchoredPosition = new Vector2(0f, MessageTextOffsetY);

            panel.SetActive(false);
            messageBox.SetActive(false);
        }

        private static GameObject CreateImage(string objectName, Transform parent, Color color)
        {
            var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return go;
        }

        private TextMeshProUGUI CreateText(string objectName, Transform parent, float size, TextAlignmentOptions alignment)
        {
            var go = new GameObject(objectName, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            if (font != null)
            {
                text.font = font;
            }

            text.fontSize = size;
            text.characterSpacing = CharacterSpacing;
            text.alignment = alignment;
            text.color = Color.white;
            text.richText = true;
            text.raycastTarget = false;
            return text;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}