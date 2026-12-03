using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.SceneFlow
{
    /// <summary>씬 이동 중 화면을 검게 가리고 비동기 로딩을 진행하는 상주 오브젝트다.</summary>
    internal sealed class SceneTransitionRunner : MonoBehaviour
    {
        private const float FadeSeconds = 0.35f;
        private const float HoldSeconds = 0.25f;
        private const int SortingOrder = 1000;

        private static SceneTransitionRunner instance;
        private CanvasGroup fade;

        public static SceneTransitionRunner Instance
        {
            get
            {
                if (instance == null)
                {
                    var host = new GameObject("SceneTransitionRunner");
                    DontDestroyOnLoad(host);
                    instance = host.AddComponent<SceneTransitionRunner>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            BuildOverlay();
        }

        /// <summary>지정한 씬으로 페이드 이동을 시작한다.</summary>
        public void Begin(string sceneName)
        {
            StartCoroutine(Transition(sceneName));
        }

        private IEnumerator Transition(string sceneName)
        {
            yield return Fade(0f, 1f);

            AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
            while (!load.isDone)
            {
                yield return null;
            }

            // 새 씬의 Awake가 끝난 뒤에도 도착 식별자가 남았다면 대응하는 엘리베이터가 없는 것이다.
            yield return null;
            if (!string.IsNullOrEmpty(SceneLoader.PendingArrivalId))
            {
                Debug.LogWarning($"SceneTransitionRunner: 도착 지점을 찾지 못했다 - {SceneLoader.PendingArrivalId}");
                SceneLoader.PendingArrivalId = null;
            }

            yield return new WaitForSecondsRealtime(HoldSeconds);
            yield return Fade(1f, 0f);
            SceneLoader.IsLoading = false;
        }

        private IEnumerator Fade(float from, float to)
        {
            for (float elapsed = 0f; elapsed < FadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Lerp(from, to, elapsed / FadeSeconds);
                yield return null;
            }

            fade.alpha = to;
        }

        private void BuildOverlay()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;

            fade = gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.interactable = false;
            fade.blocksRaycasts = false;

            var cover = new GameObject("Cover", typeof(RectTransform), typeof(Image));
            cover.transform.SetParent(transform, false);

            var rect = (RectTransform)cover.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = cover.GetComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;
        }
    }
}
