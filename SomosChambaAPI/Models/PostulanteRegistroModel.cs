using System;

namespace SomosChambaAPI.Models;

public class PostulanteRegistroModel
{
    public int id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string correo { get; set; } = string.Empty;
    public string contrasena { get; set; } = string.Empty;
    public string distrito { get; set; } = string.Empty;
    public DateTime? fechaRegistro { get; set; }
}
