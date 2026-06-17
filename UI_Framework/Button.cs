using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input; // Added to access MouseState directly

namespace Engine_lib.UI_Framework
{
    public class Button : Widget
    {
        public string Content { get; set; }
        public Color font_color = Color.White;

        // --- NEW: Track previous mouse state to prevent spam clicking ---
        private MouseState previousMouseState;

        public Button(string name, string content, Vector2 pos, int width, int height, GraphicsDevice device)
        {
            this.contain_text = true;
            this._height = height;
            this._width = width;

            this.name = name;
            this.Position = pos;
            this.Content = content;

            Initialize(device);
        }

        public override void Update()
        {
            MouseState currentMouse = Mouse.GetState();

            // --- THE FIX: Force raw screen coordinates ---
            // By getting the raw X/Y from the screen, the camera's world-space
            // math can never detach your mouse hitbox from the visual UI!
            Vector2 rawScreenPosition = new Vector2(currentMouse.X, currentMouse.Y);

            OnMouseOver(rawScreenPosition);
            OnClick(currentMouse);

            // Save the state for the next frame
            previousMouseState = currentMouse;
        }

        private void OnClick(MouseState currentMouse)
        {
            if (Click != null && this.is_mouse_over)
            {
                // --- THE FIX: Single-fire click logic ---
                // Only trigger if the button is DOWN this frame, but was UP the previous frame.
                bool isLeftClicked = currentMouse.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released;
                bool isRightClicked = currentMouse.RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Released;

                if (isLeftClicked || isRightClicked)
                {
                    this.Click.Invoke();
                }
            }
        }

        public override void Draw(SpriteBatch batch, SpriteFont font)
        {
            base.Draw(batch, font);
            if (!string.IsNullOrWhiteSpace(Content))
            {
                batch.DrawString(
                    font,
                    Content,
                    new Vector2(Position.X + 5, Position.Y + 5),
                    font_color,
                    0,
                    Origin,
                    1.0f / Camera2D.main_camera.Zoom,
                    SpriteEffects.None,
                    0.5f
                );
            }
        }

        public override void Draw(bool simple_draw, SpriteBatch batch, Matrix viewport, SpriteFont font)
        {
            base.Draw(true, batch, viewport);
            if (!string.IsNullOrWhiteSpace(Content))
            {
                batch.DrawString(
                    font,
                    Content,
                    Camera2D.ScreenToWorldSpace(new Vector2(Position.X + 5, Position.Y + 5), viewport),
                    font_color,
                    0,
                    Origin,
                    1.0f / Camera2D.main_camera.Zoom,
                    SpriteEffects.None,
                    0.5f
                );
            }
        }
    }
}