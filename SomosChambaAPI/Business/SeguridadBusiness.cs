using System;

namespace SomosChambaAPI.Business;

public class SeguridadBusiness
{
    public SeguridadBusiness()
    {
        
    }

    public void ValidarSeguridad_Contrasena(string contrasena)
    {
        if (string.IsNullOrWhiteSpace(contrasena))
        {
            throw new ArgumentException("La contraseña no puede estar vacía.");
        }

        // Criterio 1: Validar longitud mínima de 8 caracteres
        if (contrasena.Length < 8)
        {
            throw new ArgumentException("La contraseña debe tener mínimo 8 caracteres.");
        }

        // Criterio 2: Validar que contenga mayúscula, minúscula, número y carácter especial
        bool tieneMayuscula = System.Text.RegularExpressions.Regex.IsMatch(contrasena, @"[A-Z]");
        bool tieneMinuscula = System.Text.RegularExpressions.Regex.IsMatch(contrasena, @"[a-z]");
        bool tieneNumero = System.Text.RegularExpressions.Regex.IsMatch(contrasena, @"[0-9]");
        bool tieneCaracterEspecial = System.Text.RegularExpressions.Regex.IsMatch(contrasena, @"[!@#$%^&*()_+\-=\[\]{};':""\|,.<>\/?]");

        if (!tieneMayuscula || !tieneMinuscula || !tieneNumero || !tieneCaracterEspecial)
        {
            throw new ArgumentException(
                "La contraseña debe contener mayúscula, minúscula, número y carácter especial (!@#$%^&*()_+-=[]{};\\':\"|,.<>/?)"
            );
        }
    }
}
