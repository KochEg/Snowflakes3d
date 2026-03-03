using Silk.NET.OpenGL;
using System;
using System.Numerics;
using System.Reflection;

namespace snowflakes3d
{
	internal class Rectangle : IDisposable
	{
		private GL _gl;
		private BufferObject<float> _vbo;
		private BufferObject<uint> _ebo;
		private VertexArrayObject<float, uint> _vao;
		private Shader _shader;
		private uint _indexCount;
		private Random _random;
		private int _area = 20;
		private Dictionary<(int, int), Vector3> _colors;

		private float[] vertices = new float[]
		{	//position		
			0.0f, 0.0f, 0.0f,  
			1.0f, 0.0f, 0.0f,  
			1.0f, 1.0f, 0.0f,  
			0.0f, 1.0f, 0.0f,  
		};

		private uint[] indices = new uint[]
		{
			0, 1, 2,  // первый треугольник
			2, 3, 0   // второй треугольник
		};

		public Shader Shader => _shader;

		public Rectangle(GL gl)
		{
			_gl = gl;
			_random = new Random();
			_shader = new Shader(gl, "Shaders/rect.vert", "Shaders/rect.frag");
			_vbo = new BufferObject<float>(_gl, vertices, BufferTargetARB.ArrayBuffer);
			_ebo = new BufferObject<uint>(_gl, indices, BufferTargetARB.ElementArrayBuffer);
			_vao = new VertexArrayObject<float, uint>(_gl, _vbo, _ebo);
			_indexCount = (uint)indices.Length;
			_colors = new Dictionary<(int, int), Vector3>();
			PreGenerateColors();

			_vao.Bind();

			// Позиция (location = 0 в шейдере)
			_vao.VertexAttributePointer(
				index: 0,
				count: 3,
				type: VertexAttribPointerType.Float,
				vertexSize: 3,
				offSet: 0
			);
		}
		private void PreGenerateColors()
		{
			for (int i = -1; i < _area; i++)
			{
				for (int j = -_area; j < _area; j++)
				{
					_colors[(i, j)] = GetRandomColor();
				}
			}
		}

		private Vector3 GetRandomColor()
		{
			int rgb = _random.Next(41) + 30;
			float r = ((rgb - 20) + 128) / 255.0f;
			float g = (rgb + 128) / 255.0f;
			float b = (rgb + 128) / 255.0f;
			return new Vector3(r, g, b);
		}

		public unsafe void Render()
		{
			_vao.Bind();
			for(int i = -1; i < _area; i++)
			{
				for(int j = -_area; j < _area; j++)
				{
					_shader.SetUniform("uColor", _colors[(i, j)]);

					Matrix4x4 model = Matrix4x4.CreateTranslation(i, j, 0);
					_shader.SetUniform("uModel", model);
					_gl.DrawElements(PrimitiveType.Triangles, _indexCount, DrawElementsType.UnsignedInt, (void*)0);
				}
			}
		}

		public void Dispose()
		{
			_vao?.Dispose();
			_vbo?.Dispose();
			_ebo?.Dispose();
		}
	}
}
