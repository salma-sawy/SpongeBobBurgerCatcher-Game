using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>
    /// Owns one VAO + one dynamic VBO and draws any list of vertices with any
    /// primitive type. Each vertex = 6 floats: x, y, r, g, b, a.
    /// </summary>
    public sealed class Renderer : IDisposable
    {
        private const int FloatsPerVertex = 6;          // 2 position + 4 color
        private readonly int _vao;
        private readonly int _vbo;
        private readonly Shader _shader;
        private int _bufferCapacityBytes;

        /// <summary>Screen pixels per world unit. Keeps GL_POINTS thickness proportional on resize.</summary>
        public float PixelsPerUnit { get; set; } = 1f;

        public Renderer(Shader shader)
        {
            _shader = shader;

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();

            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

            int stride = FloatsPerVertex * sizeof(float);

            // location 0 -> aPosition (vec2)
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);

            // location 1 -> aColor (vec4)
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            GL.BindVertexArray(0);
        }

        public void SetProjection(Matrix4 projection)
        {
            _shader.Use();
            _shader.SetMatrix4("uProjection", projection);
        }

        /// <summary>
        /// Uploads the vertices and issues one draw call.
        /// <paramref name="model"/> is applied in the vertex shader.
        /// <paramref name="pointSize"/> (world units) is only used for PrimitiveType.Points.
        /// </summary>
        public void Draw(PrimitiveType primitive, float[] vertices, int vertexCount,
                         Matrix4 model, float pointSize = 1f)
        {
            if (vertexCount == 0) return;

            _shader.Use();
            _shader.SetMatrix4("uModel", model);
            _shader.SetFloat("uPointSize", MathF.Max(1f, pointSize * PixelsPerUnit));

            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

            int bytes = vertexCount * FloatsPerVertex * sizeof(float);
            if (bytes > _bufferCapacityBytes)
            {
                GL.BufferData(BufferTarget.ArrayBuffer, bytes, vertices, BufferUsageHint.DynamicDraw);
                _bufferCapacityBytes = bytes;
            }
            else
            {
                GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, bytes, vertices);
            }

            GL.DrawArrays(primitive, 0, vertexCount);
            GL.BindVertexArray(0);
        }

        public void Dispose()
        {
            GL.DeleteBuffer(_vbo);
            GL.DeleteVertexArray(_vao);
        }
    }
}