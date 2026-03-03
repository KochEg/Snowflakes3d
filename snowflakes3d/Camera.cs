using Silk.NET.Input;
using System.Drawing;
using System.Numerics;

namespace snowflakes3d
{
	internal class Camera
	{
		private float _x;
		private float _y;
		private float _z;
		private float _xRotation;
		private float _zRotation;

		public float X => _x;
		public float Y => _y;
		public float Z => _z;


		public Camera(float x, float y, float z, float xRotation, float zRotation)
		{
			_x = x;
			_y = y;
			_z = z;
			_xRotation = xRotation;
			_zRotation = zRotation;
		}

		/// <summary>
		/// функция перемещения по направлению
		/// </summary>
		/// <param name="forwardMove">определяет направление оси по которой мы смотрим</param>
		/// <param name="rightMove">тоже самое ,но для направления поперечной оси</param>
		/// <param name="speed">скорость движения</param>
		public void MoveCameraDirection(int forwardMove, int rightMove, float speed)
		{
			if (forwardMove == 0 && rightMove == 0)
				return;

			float cameraAngle = -_zRotation * (float)Math.PI / 180f;

			// Движение вперед/назад
			_x += (float)Math.Sin(cameraAngle) * forwardMove * speed;
			_y += (float)Math.Cos(cameraAngle) * forwardMove * speed;

			// Движение вправо/влево (перпендикулярно)
			_x += (float)Math.Cos(cameraAngle) * rightMove * speed;
			_y += -(float)Math.Sin(cameraAngle) * rightMove * speed;
		}

		public Matrix4x4 ApplyCamera(int sizeWindowX, int sizeWindowY)
		{
			float aspectRatio = sizeWindowX / (float)sizeWindowY; // соотношение сторон
			float nearPlane = 0.1f * 2;
			float farPlane = 100.0f;
			float fieldOfView = GetRadianFieldOfView(45.0f); // Поле зрения

			Matrix4x4 projection = Matrix4x4.CreatePerspectiveFieldOfView(fieldOfView, aspectRatio, nearPlane, farPlane);
			Matrix4x4 view = GetViewMatrix();
			Matrix4x4 model = Matrix4x4.Identity;

			return model * view * projection;
		}

		private float GetRadianFieldOfView(float degree)
		{
			return degree * (float)Math.PI / 180f;
		}

		/// <summary>
		/// функция вращения камеры с помощью мыши
		/// </summary>
		/// <param name="centerX"></param>
		/// <param name="centerY"></param>
		/// <param name="speed"></param>
		/// <param name="mouse"></param>
		public void MoveCameraMouse(int centerX, int centerY, float speed, IMouse mouse) 
		{
			Point _base = new Point(centerX, centerY);
			RotateCamera((_base.Y - mouse.Position.Y) * speed, (_base.X - mouse.Position.X) * speed);/*вычесляем разницу между текущей позицией курсора и точкой base, и на эту разницу поворачиваем камеру*/
			mouse.Position = new Vector2(_base.X, _base.Y);
		}

		/// <summary>
		/// процедура поворачивает камеру вдоль осей Х и Z
		/// </summary>
		/// <param name="xAngel"></param>
		/// <param name="zAngel"></param>
		private void RotateCamera(float xAngel, float zAngel)
		{
			_zRotation += zAngel;
			if (_zRotation < 0) _zRotation += 360;
			if (_zRotation > 360) _zRotation -= 360;
			_xRotation += xAngel;
			if (_xRotation < 0) _xRotation = 0;
			if (_xRotation > 180) _xRotation = 180;
		}

		private Matrix4x4 GetViewMatrix()
		{
			Matrix4x4 view = Matrix4x4.Identity;

			view = Matrix4x4.CreateRotationX(GetRadianFieldOfView(-_xRotation)) * view;
			view = Matrix4x4.CreateRotationZ(GetRadianFieldOfView(-_zRotation)) * view;
			view = Matrix4x4.CreateTranslation(new Vector3(-_x, -_y, -_z)) * view;

			return view;
		}






		//public Matrix4x4 ApplyCamera(int sizeWindowX, int sizeWindowY)
		//{
		//	float k = sizeWindowX / (float)sizeWindowY;
		//	float sizeZ = 0.1f;

		//	Matrix4x4 model = Matrix4x4.Identity;
		//	Matrix4x4 projection = CreateFrustum(-k * sizeZ, k * sizeZ, -sizeZ, sizeZ, sizeZ * 2, 100.0f);
		//	Matrix4x4 view = GetViewMatrix();

		//	return model * view * projection;
		//}
		//private Matrix4x4 CreateFrustum(float left, float right, float bottom, float top, float near, float far)
		//{
		//	Matrix4x4 result = new Matrix4x4();

		//	result.M11 = (2.0f * near) / (right - left);
		//	result.M12 = 0.0f;
		//	result.M13 = 0.0f;
		//	result.M14 = 0.0f;

		//	result.M21 = 0.0f;
		//	result.M22 = (2.0f * near) / (top - bottom);
		//	result.M23 = 0.0f;
		//	result.M24 = 0.0f;

		//	result.M31 = (right + left) / (right - left);
		//	result.M32 = (top + bottom) / (top - bottom);
		//	result.M33 = -(far + near) / (far - near);
		//	result.M34 = -1.0f;

		//	result.M41 = 0.0f;
		//	result.M42 = 0.0f;
		//	result.M43 = -(2.0f * far * near) / (far - near);
		//	result.M44 = 0.0f;

		//	return result;
		//}
	}
}
