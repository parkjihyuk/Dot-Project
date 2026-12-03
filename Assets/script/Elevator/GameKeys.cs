using UnityEngine.InputSystem;

namespace Game.Common
{
    /// <summary>상호작용과 메뉴 조작에 쓰는 키보드 입력을 한곳에서 정의한다.</summary>
    public static class GameKeys
    {
        private const Key InteractKey = Key.A;
        private const Key CancelKey = Key.Escape;

        public static string InteractLabel => InteractKey.ToString();
        public static string CancelLabel => CancelKey.ToString();

        public static bool InteractPressed => WasPressed(InteractKey);
        public static bool CancelPressed => WasPressed(CancelKey);
        public static bool PreviousPressed => WasPressed(Key.UpArrow) || WasPressed(Key.LeftArrow);
        public static bool NextPressed => WasPressed(Key.DownArrow) || WasPressed(Key.RightArrow);

        private static bool WasPressed(Key key)
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard[key].wasPressedThisFrame;
        }
    }
}
