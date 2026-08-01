namespace SistemaParqueos.Utilitarios;

public class Respuesta<T>
{
    public bool Exitoso { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public T? Datos { get; set; }
    public List<string> Errores { get; set; } = new();

    public static Respuesta<T> Ok(T datos, string mensaje = "Operación exitosa")
    {
        return new Respuesta<T> { Exitoso = true, Mensaje = mensaje, Datos = datos };
    }

    public static Respuesta<T> Fallo(string mensaje, List<string>? errores = null)
    {
        return new Respuesta<T> { Exitoso = false, Mensaje = mensaje, Errores = errores ?? new List<string>() };
    }
}
