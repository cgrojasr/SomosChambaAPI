using System;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SomosChambaAPI.Models;
namespace SomosChambaAPI.Data;

public class PostulanteData
{
    private readonly string _connectionString = string.Empty;
    public PostulanteData(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("dbSomosChamba") ?? string.Empty;
    }

    public int RegistrarPostulante(PostulanteRegistroModel postulante_registro_model)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            const string query = @"INSERT INTO Postulante (nombre, correo, contrasena, distrito, fecha_registro)
                                   VALUES (@nombre, @correo, @contrasena, @distrito, @fecha_registro);
                                   SELECT CAST(SCOPE_IDENTITY() AS int);";

            return connection.ExecuteScalar<int>(query, new
            {
                nombre = postulante_registro_model.nombre,
                correo = postulante_registro_model.correo,
                contrasena = postulante_registro_model.contrasena,
                distrito = postulante_registro_model.distrito,
                fecha_registro = postulante_registro_model.fechaRegistro ?? DateTime.Now
            });
        }
    }

    public bool VerificarCorreoExistente(string correo)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            const string query = "SELECT COUNT(1) FROM Postulante WHERE correo = @correo";
            int count = connection.ExecuteScalar<int>(query, new { correo });
            return count > 0;
        }
    }
}
