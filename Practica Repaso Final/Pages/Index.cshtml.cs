using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Practica_Repaso_Final.Pages
{
    public class IndexModel : PageModel
    {
        // Conexion Base de Datos
        private string conexion = "Server=localhost\\SQLEXPRESS;Database=PracticaRepasoFinalDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<ProductoAlmacen> Almacen { get; set; } = new List<ProductoAlmacen>();

        public void OnGet()
        {
            CargarInventario();
        }

        // Registro normal de productos
        public IActionResult OnPost(string nombre, string categoria, decimal precio, int existencia)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(categoria) || precio < 0 || existencia < 0)
            {
                return RedirectToPage();
            }

            string tablaDestino = "";
            if (categoria == "Abarrotes") tablaDestino = "Abarrotes";
            else if (categoria == "Lácteos") tablaDestino = "Lacteos";
            else if (categoria == "Frutas y Verduras") tablaDestino = "FrutasVerduras";
            else if (categoria == "Limpieza") tablaDestino = "Limpieza";

            if (tablaDestino != "")
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    string query = $"INSERT INTO {tablaDestino} (Nombre, Precio, Existencia) VALUES (@Nombre, @Precio, @Existencia)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
                        cmd.Parameters.AddWithValue("@Precio", precio);
                        cmd.Parameters.AddWithValue("@Existencia", existencia);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            return RedirectToPage();
        }

        // =========================================================
        // HANDLER PARA ELIMINAR PRODUCTO POR SKU
        // =========================================================
        public IActionResult OnPostEliminar(string skuEliminar)
        {
            if (string.IsNullOrWhiteSpace(skuEliminar) || skuEliminar.Trim().Length < 3)
            {
                return RedirectToPage();
            }

            // Limpia espacios y convierte el SKU a mayúsculas
            skuEliminar = skuEliminar.Trim().ToUpper();
            string prefijo = skuEliminar.Substring(0, 3);

            // Identifica la tabla según las primeras 3 letras del SKU
            string tabla = "";
            if (prefijo == "ABA") tabla = "Abarrotes";
            else if (prefijo == "LCT") tabla = "Lacteos";
            else if (prefijo == "FRU") tabla = "FrutasVerduras";
            else if (prefijo == "LIM") tabla = "Limpieza";

            // Ejecuta el DELETE en la tabla correspondiente
            if (tabla != "")
            {
                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();
                    string query = $"DELETE FROM {tabla} WHERE SKU = @SKU";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SKU", skuEliminar);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            return RedirectToPage();
        }

        // Consulta las 4 tablas para llenar la lista del inventario
        private void CargarInventario()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = @"
                    SELECT SKU, Nombre, 'Abarrotes' AS Categoria, Precio, Existencia FROM Abarrotes
                    UNION ALL
                    SELECT SKU, Nombre, 'Lácteos' AS Categoria, Precio, Existencia FROM Lacteos
                    UNION ALL
                    SELECT SKU, Nombre, 'Frutas y Verduras' AS Categoria, Precio, Existencia FROM FrutasVerduras
                    UNION ALL
                    SELECT SKU, Nombre, 'Limpieza' AS Categoria, Precio, Existencia FROM Limpieza";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Almacen.Add(new ProductoAlmacen
                        {
                            SKU = reader["SKU"].ToString() ?? "",
                            Nombre = reader["Nombre"].ToString() ?? "",
                            Categoria = reader["Categoria"].ToString() ?? "",
                            Precio = Convert.ToDecimal(reader["Precio"]),
                            Existencia = Convert.ToInt32(reader["Existencia"])
                        });
                    }
                }
            }
        }
    }

    public class ProductoAlmacen
    {
        public string SKU { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Existencia { get; set; }
    }
}