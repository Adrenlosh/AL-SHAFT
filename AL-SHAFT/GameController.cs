using MonoGame.Extended.Input;

namespace ALSHAFT
{
    public static class GameController
    {
        private static KeyboardStateExtended GetKeyboardState() => KeyboardExtended.GetState();

        public static bool MoveLeft()
        {
            var keyboardState = GetKeyboardState();
            return keyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A) || keyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Left);
        }

        public static bool MoveRight()
        {
            var keyboardState = GetKeyboardState();
            return keyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D) || keyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Right);
        }
    }
}
