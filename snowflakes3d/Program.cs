using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System.Numerics;

namespace snowflakes3d
{
    internal class Program
    {
		private static IWindow _window;
		private static GL _gl;
		private static WindowOptions _options;
		private static Rectangle _rectangle;
		private static Snowflakes _snowflakes;
		private static Camera _camera;
		private static IKeyboard _primaryKeyboard;
		private static float _yOffset = 0;

		static void Main(string[] args)
        {
			_options = WindowOptions.Default;
			_options.API = new GraphicsAPI
			{
				API = ContextAPI.OpenGL,                    // Используем OpenGL
				Profile = ContextProfile.Core,               // Используем Core Profile (современный OpenGL)
				Version = new APIVersion(3, 3),              // Запрашиваем OpenGL 3.3 (можно изменить)
				Flags = ContextFlags.ForwardCompatible       // Forward compatibility
			};
			_options.Size = new Vector2D<int>(1920, 1080);
			_options.Title = "Snowflakes3D";
			_options.WindowBorder = WindowBorder.Fixed;       // Фиксированные границы окна (опционально)
			_options.WindowState = WindowState.Fullscreen; // Полноэкранный режим
			//options.WindowBorder = WindowBorder.Hidden; // Скрываем границы окна в полноэкранном режиме

			_window = Window.Create(_options);
			_window.Load += OnLoad;
			_window.Update += OnUpdate;
			_window.Render += OnRender;
			_window.Closing += OnClose;
			_window.FramebufferResize += OnFramebufferResize;


			_window.Run();

			_window.Dispose();
		}

		private static void OnLoad()
		{
			IInputContext input = _window.CreateInput();
			_primaryKeyboard = input.Keyboards.FirstOrDefault();
			if (_primaryKeyboard != null)
			{
				_primaryKeyboard.KeyDown += KeyDown;
			}
			for (int i = 0; i < input.Mice.Count; i++)
			{
				input.Mice[i].Cursor.CursorMode = CursorMode.Raw;
				input.Mice[i].MouseMove += OnMouseMove;
			}
			_gl = _window.CreateOpenGL();
			_gl.ClearColor(0.0f, 0.0f, 0.0f, 0.0f);
			_gl.Enable(EnableCap.DepthTest);

			_rectangle = new Rectangle(_gl);
			_snowflakes = new Snowflakes(_gl);
			_camera = new Camera(0.0f, 0.0f, 1.7f, 0.0f, 0.0f);
		}

		private static unsafe void OnUpdate(double deltaTime)
		{
			_camera.MoveCameraDirection(_primaryKeyboard.IsKeyPressed(Key.W) ? 1 : (_primaryKeyboard.IsKeyPressed(Key.S) ? -1 : 0),
									_primaryKeyboard.IsKeyPressed(Key.D) ? 1 : (_primaryKeyboard.IsKeyPressed(Key.A) ? -1 : 0), (float)(3.0f * deltaTime));
		}

		private static unsafe void OnRender(double deltaTime)
		{
			_gl.Clear((uint)(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit));
			Matrix4x4 mvp = _camera.ApplyCamera(_window.FramebufferSize.X, _window.FramebufferSize.Y);


			_rectangle.Shader.Use();
			_rectangle.Shader.SetUniform("mvp", mvp);
			_rectangle.Render();

			_yOffset -= 0.005f * (float)deltaTime * 60; // Учитываем deltaTime для независимости от FPS
			if (_yOffset < -2.0f)
				_yOffset = 0;
			_snowflakes.Shader.Use();
			_snowflakes.Shader.SetUniform("cameraPosition", new Vector4(_camera.X, _camera.Y, _camera.Z, _yOffset));
			_snowflakes.Shader.SetUniform("mvp", mvp);
			_snowflakes.Render(); 
		}

		private static void OnClose()
		{
			_rectangle.Dispose();
			_gl.Dispose();
		}

		private static void KeyDown(IKeyboard keyboard, Key key, int code)
		{			
			// Выход по нажатию ESC
			if (key == Key.F10)
			{
				_window.Close();
			}
		}

		private static unsafe void OnMouseMove(IMouse mouse, Vector2 position)
		{
			_camera.MoveCameraMouse(100, 100, 0.3f, mouse);	
		}

		private static void OnFramebufferResize(Vector2D<int> newSize)
		{
			_gl.Viewport(0, 0, (uint)newSize.X, (uint)newSize.Y);
		}
	}
}
