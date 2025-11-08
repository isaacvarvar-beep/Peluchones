using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration; // Asegúrate de tener esto

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty]
    public string Nombre { get; set; }

    [BindProperty]
    public string Apellido { get; set; }

    [BindProperty]
    public string Email { get; set; } // Propiedad del formulario

    [BindProperty]
    public string Contrasena { get; set; } // Propiedad del formulario

    [BindProperty]
    public string Telefono { get; set; } // ✅ Agregada

    [BindProperty]
    public string Direccion { get; set; } // ✅ Agregada

    public string Mensaje { get; set; }

    public void OnGet() { }

    public void OnPost()
    {
        // 🚨 La cadena de conexión es 'EmpresaDB' (de appsettings.json)
        string connectionString = _configuration.GetConnectionString("EmpresaDB");

        if (!ModelState.IsValid)
        {
            Mensaje = "Error de validación en el formulario.";
            return;
        }

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // ✅ CONSULTA SQL FINAL Y CORREGIDA
                // Usa los nombres de columna de tu tabla: Nombre, Apellido, Email, Telefono, Direccion, Contrasena, FechaRegistro
                string query = @"INSERT INTO Clientes 
                                 (Nombre, Apellido, Email, Telefono, Direccion, Contrasena, FechaRegistro) 
                                 VALUES (@nombre, @apellido, @email, @telefono, @direccion, @contrasena, NOW())";

                using (var command = new MySqlCommand(query, connection))
                {
                    // Asignación de parámetros
                    command.Parameters.AddWithValue("@nombre", Nombre);
                    command.Parameters.AddWithValue("@apellido", Apellido);
                    command.Parameters.AddWithValue("@email", Email);
                    command.Parameters.AddWithValue("@telefono", Telefono);
                    command.Parameters.AddWithValue("@direccion", Direccion);
                    command.Parameters.AddWithValue("@contrasena", Contrasena);

                    int result = command.ExecuteNonQuery();
                    Mensaje = result > 0 ? "Registro exitoso 🎉" : "Error al registrar (0 filas afectadas).";
                }
            }
        }
        catch (Exception ex)
        {
            Mensaje = "Error de base de datos o conexión. Detalles: " + ex.Message;
        }
    }
}