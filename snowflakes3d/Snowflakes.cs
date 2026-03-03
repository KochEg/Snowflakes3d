using Silk.NET.OpenGL;
using System.Numerics;

namespace snowflakes3d
{
	public struct flakes
	{
		public float x, y, z;
		public float r, g, b, a;       // цвет/дополнительные данные (ветер и смещение)

		public flakes(float x, float y, float z, float r, float g, float b, float a)
		{
			this.x = x;
			this.y = y;
			this.z = z;
			this.r = r;
			this.g = g;
			this.b = b;
			this.a = a;
		}
	}

	internal class Snowflakes : IDisposable
	{
		private GL _gl;
		private List<flakes> flakes = new List<flakes>();
		private Random rnd = new Random();
		private Shader _shader;
		private BufferObject<flakes> _vbo;
		private VertexArrayObject<flakes, uint> _vao;
		private int flakesVertCnt = 60000;

		public Shader Shader => _shader;

		public Snowflakes(GL gl)
		{
			_gl = gl;
			_shader = new Shader(_gl, "Shaders/snowflakes.vert", "Shaders/snowflakes.frag");
			_gl.Enable(EnableCap.ProgramPointSize);
			InitilizeSnowflakes();
			_vbo = new BufferObject<flakes>(_gl, flakes.ToArray(), BufferTargetARB.ArrayBuffer);
			_vao = new VertexArrayObject<flakes, uint>(_gl, _vbo);

			_vao.Bind();

			// Позиция (location = 0)
			_vao.VertexAttributePointer(
				index: 0,
				count: 3,
				type: VertexAttribPointerType.Float,
				vertexSize: 7,
				offSet: 0
			);

			// Цвет (location = 1)
			_vao.VertexAttributePointer(
				index: 1,
				count: 4,
				type: VertexAttribPointerType.Float,
				vertexSize: 7,
				offSet: 3
			);
		}


		public unsafe void Render()
		{
			_vao.Bind();
			_gl.DrawArrays(PrimitiveType.Points, 0, (uint)flakes.Count);
		}

		private void InitilizeSnowflakes()
		{
			for (int i = 0; i < flakesVertCnt; i++)
			{
				flakes.Add(new flakes(
						   (float)(rnd.Next(2001) * 0.001) - 1,
						   (float)(rnd.Next(2001) * 0.001) - 1,
						   (float)(rnd.Next(2001) * 0.001) - 1,/*кордината z чтобы каждая снежинка имела свое случайное число*/
						   0.0f,
						   (float)rnd.NextDouble(), // случайная сила ветра
						   (float)rnd.NextDouble(), // случайное смещение
						   0.0f));
			}
		}

		public void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
		}
	}
}
