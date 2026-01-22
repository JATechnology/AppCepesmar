using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantillaDesktopAppAndroidIOS.Data
{
    public class DataController
    {



        // Modelo que se recibe de la API si el login es exitoso
        public partial class UsuarioAutenticado
        {
            public bool Exito { get; set; }
            public int IdUsuario { get; set; }
            public string Token { get; set; } // Clave para futuras llamadas API
            public string Mensaje { get; set; } // Mensaje de éxito o error
        }




        /*Modelo de datos de los banners en BD obtenidas directamente de la API*/
        public partial class BannerModel
        {

            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }

            public string RutaDestino { get; set; }
            public byte[] DatosImagen { get; set; } // Los bytes de la API

            // Esta es la propiedad que usaremos en el Binding del XAML
            [SQLite.Ignore]
            public ImageSource ImagenSource
            {
                get
                {
                    if (DatosImagen == null || DatosImagen.Length == 0) return null;
                    // Usamos FromStream para que el motor de renderizado sea más eficiente
                    return ImageSource.FromStream(() => new MemoryStream(DatosImagen));
                }
            }
        }




        /*Ubicacion obtenida de registro de usuario */
        public partial class UbicacionUser
        {
            public string Latitude { get; set; }
            public string Longitude { get; set; }

        }

        /*Información obtenida de registro de usuario */
        public partial class InfoUsuarioModel
        {
            public string Nombre { get; set; }
            public int Rol { get; set; }
            public string Usuario { get; set; }
            public string pass { get; set; }

            public string Ubicacion { get; set; }
            public string Apellidos { get; set; }
            public string Correo { get; set; }
            public string Telefono { get; set; }
            public string CodigoPromocion { get; set; }
            public Nullable<System.DateTime> FechaNacimiento { get; set; }
            public bool TerminosCondiciones { get; set; }
            public Nullable<bool> UsuarioValidado { get; set; }
        }




        /*Modelo de datos de las imagenes en BD obtenidas directamente de la API*/
        public partial class Cat_Imagenes
        {
            [PrimaryKey] // Esto evita que SQLite cree dos registros con el mismo ID
            public int ImgID { get; set; }
            public byte[] Imagen { get; set; }
            public string TitutoImagen { get; set; }
            public string DestinoImagen { get; set; }
            public string CheckSum { get; set; }

        }

        /*Modelo de datos de las categorias en BD usado en API para obtención de datos */
        public partial class Cat_Categorias
        {
            [PrimaryKey] // Esto evita que SQLite cree dos registros con el mismo ID
            public int Cat_ID { get; set; }
            public string NombreCategoria { get; set; }
            public Nullable<System.DateTime> UltimaActualizacion { get; set; }
            public Nullable<int> ProductosID { get; set; }
        }


        // Modelo de resultado del procedimiento almacenado para generar token de registro
        public partial class sp_GenerarTokenRegistro_Result
        {
            public int mailitem_id { get; set; }
            public string recipients { get; set; }
            public string subject { get; set; }
            public string sent_status { get; set; }
            public Nullable<System.DateTime> sent_date { get; set; }
            public string error_description { get; set; }
        }

        // Modelo de resultado del procedimiento almacenado para validar token de registro
        public partial class sp_ValidarToken_Result
        {
            public string Resultado { get; set; }
            public string Mensaje { get; set; }
        }


        /*Modelo de notificaciones leidas*/
        public class NotificacionModel
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }
            public string Titulo { get; set; }
            public string Mensaje { get; set; }
            public bool Leido { get; set; } // Este es el campo clave
            public DateTime Fecha { get; set; }
        }

        /*Modelo de datos de los productos del catalogo*/
        public class CategoriaModel
        {
            [PrimaryKey]
            public int Id { get; set; }
            public string NombreCategoria { get; set; }
            public string UltimaActualizacion { get; set; } // El "detector" de cambios

            [Ignore] // No se guarda directamente en la tabla de Categoria
            public List<ProductoModel> Productos { get; set; }
        }

        /*Union de la tabla de categorias y la tabla de imagenes  */
        public class GrupoCategoria
        {
            public string NombreSeccion { get; set; }
            public List<Cat_Imagenes> Imagenes { get; set; }
        }

        // Modelo de datos de los productos por categoría
        public class ProductoModel
        {
            [PrimaryKey, AutoIncrement]
            public int LocalId { get; set; }
            public int CategoriaId { get; set; } // Llave foránea
            public byte[] ImagenUrl { get; set; }
            public string Titulo { get; set; }

            [Ignore]
            public ImageSource ImagenSource => ImagenUrl != null
              ? ImageSource.FromStream(() => new MemoryStream(ImagenUrl)) : null;
        }
    }
}
