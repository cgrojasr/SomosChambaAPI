using System;
using SomosChambaAPI.Data;
using SomosChambaAPI.Models;

namespace SomosChambaAPI.Business;

public class PostulanteBusiness
{
    private readonly PostulanteData _postulanteData;
    public PostulanteBusiness(PostulanteData postulanteData)
    {
        _postulanteData = postulanteData;
    }

    
    /// <summary>
    /// Registra un nuevo postulante en la base de datos después de validar la seguridad de la contraseña.
    /// </summary> <param name="postulante_registro_model">Modelo que contiene los datos del postulante a registrar.</param> <returns>El ID del postulante registrado.</returns>
    public int RegistrarPostulante(PostulanteRegistroModel postulante_registro_model)
    {
        // Validar seguridad de la contraseña antes de registrar
        postulante_registro_model.fechaRegistro = DateTime.Now; // Establecer fecha de registro al momento de la creación
        SeguridadBusiness seguridadBusiness = new();
        seguridadBusiness.ValidarSeguridad_Contrasena(postulante_registro_model.contrasena);
        return _postulanteData.RegistrarPostulante(postulante_registro_model);
    }

    /// <summary>
    /// Verifica si un correo electrónico ya está registrado en la base de datos.
    /// </summary> <param name="correo">El correo electrónico a verificar.</param> <returns>True si el correo ya existe, false en caso contrario.</returns>
    public bool VerificarCorreoExistente(string correo)
    {        return _postulanteData.VerificarCorreoExistente(correo);
    }
}
