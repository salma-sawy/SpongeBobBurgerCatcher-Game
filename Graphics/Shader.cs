using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace SpongeBobBurgerCatcher.Graphics
{
    /// <summary>
    /// Loads, compiles and links GLSL shaders, and sets uniforms.
    /// Owns the GPU program object and frees it in Dispose().
    /// </summary>
    public sealed class Shader : IDisposable
    {
        public int Handle { get; }
        private readonly Dictionary<string, int> _uniformLocations = new();
        private bool _disposed;

        public Shader(string vertexPath, string fragmentPath)
        {
            int vs = Compile(ShaderType.VertexShader, File.ReadAllText(vertexPath));
            int fs = Compile(ShaderType.FragmentShader, File.ReadAllText(fragmentPath));

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vs);
            GL.AttachShader(Handle, fs);
            GL.LinkProgram(Handle);

            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int ok);
            if (ok == 0)
                throw new Exception("Shader link error: " + GL.GetProgramInfoLog(Handle));

            // Shader objects are no longer needed once linked into the program
            GL.DetachShader(Handle, vs);
            GL.DetachShader(Handle, fs);
            GL.DeleteShader(vs);
            GL.DeleteShader(fs);
        }

        private static int Compile(ShaderType type, string source)
        {
            int id = GL.CreateShader(type);
            GL.ShaderSource(id, source);
            GL.CompileShader(id);

            GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
            if (ok == 0)
                throw new Exception($"{type} compile error: " + GL.GetShaderInfoLog(id));
            return id;
        }

        public void Use() => GL.UseProgram(Handle);

        // Uniform locations are cached so we don't query the driver every draw call
        private int Loc(string name)
        {
            if (!_uniformLocations.TryGetValue(name, out int loc))
            {
                loc = GL.GetUniformLocation(Handle, name);
                _uniformLocations[name] = loc;
            }
            return loc;
        }

        public void SetMatrix4(string name, Matrix4 matrix)
        {
            // transpose:false because OpenTK matrices are used with the row-vector
            // convention; see the note in Game.cs about multiplication order.
            GL.UniformMatrix4(Loc(name), false, ref matrix);
        }

        public void SetFloat(string name, float value)
        {
            GL.Uniform1(Loc(name), value);
        }

        public void Dispose()
        {
            if (_disposed) return;
            GL.DeleteProgram(Handle);
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}