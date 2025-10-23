namespace APIAleatorios.Services
{
    public interface IDiccionarioService
    {
        public string ObtenerPalabraAleatoria();
    }

    public class DiccionarioService : IDiccionarioService
    {
        private readonly string _ruta;

        public DiccionarioService(IWebHostEnvironment env)
        {
            _ruta = Path.Combine(env.ContentRootPath, "Assets", "diccionario.txt");
        }

        public string ObtenerPalabraAleatoria()
        {
            var random = Random.Shared;

            using var stream = new FileStream(_ruta, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var reader = new StreamReader(stream);

            long length = stream.Length;
            long posicion = random.NextInt64(length);

            stream.Seek(posicion, SeekOrigin.Begin);
            _ = reader.ReadLine();
            string? linea = reader.ReadLine();

            if (linea == null)
            {
                stream.Seek(0, SeekOrigin.Begin);
                linea = reader.ReadLine();
            }

            return linea?.Trim() ?? string.Empty;
        }
    }
}
