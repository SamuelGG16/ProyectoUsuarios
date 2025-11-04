using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoUsuarios.Models
{
    public class Usuario
    {
        public int? Id { get; set; }
        public string? Nombre { get; set; }
        public int? Cedula { get; set; }
        public string? Usuarionombre { get; set; }
        public string? Correo { get; set; }
        public string? Contraseña { get; set; }

        public Usuario() {}

        public Usuario(int? id, string? nombre, int? cedula, string? usuarionombre, string? correo, string? contraseña){
            Id = id;
            Nombre = nombre;
            Cedula = cedula;
            Usuarionombre = usuarionombre;
            Correo = correo;
            Contraseña = contraseña;
        }
    }
}
