using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace WpfLab5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private string connectionString = "Data Source=LAB1502-013\\SQLEXPRESS;Initial Catalog=Neptuno;User Id=kenny;Password=kenny123;TrustServerCertificate=true";

        // LISTAR: usar tablas productos y categorias, mostrando solo nombreproducto, nombrecategoria y preciounidad
        private void BtnListar_Click(object sender, RoutedEventArgs e) => ListarProductos();

        private void ListarProductos()
        {
            try
            {
                using SqlConnection conn = new(connectionString);
                string sql = @"SELECT p.idproducto AS Id,
                                      p.nombreproducto,
                                      c.nombrecategoria,
                                      p.preciounidad,
                                      p.stock AS stock
                               FROM productos p
                               LEFT JOIN categorias c ON p.idcategoria = c.idcategoria
                               ORDER BY p.nombreproducto";
                using SqlCommand cmd = new(sql, conn);
                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new();
                dt.Load(reader);
                dataGridProductos.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al listar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // INSERTAR (mantiene SP)
        private void BtnInsertar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarCampos(requiereId:false)) return;
            try
            {
                using SqlConnection conn = new(connectionString);
                using SqlCommand cmd = new("KPC_InsertarProductos", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text.Trim()));
                cmd.Parameters.AddWithValue("@Stock", int.Parse(txtStock.Text.Trim()));
                conn.Open();
                cmd.ExecuteNonQuery();
                ListarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ACTUALIZAR
        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarCampos(requiereId:true)) return;
            try
            {
                using SqlConnection conn = new(connectionString);
                using SqlCommand cmd = new("KPC_ActualizarProductos", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text.Trim()));
                cmd.Parameters.AddWithValue("@Stock", int.Parse(txtStock.Text.Trim()));
                conn.Open();
                cmd.ExecuteNonQuery();
                ListarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ELIMINAR
        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }
            if (MessageBox.Show("¿Eliminar producto?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            try
            {
                using SqlConnection conn = new(connectionString);
                using SqlCommand cmd = new("KPC_EliminarProductos", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Id", int.Parse(txtId.Text));
                conn.Open();
                cmd.ExecuteNonQuery();
                ListarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e) => LimpiarCampos();

        private void LimpiarCampos()
        {
            txtId.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            txtStock.Text = string.Empty;
            dataGridProductos.SelectedItem = null;
        }

        private bool ValidarCampos(bool requiereId)
        {
            if (requiereId && string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Seleccione un producto.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Complete todos los campos.");
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                MessageBox.Show("Precio inválido.");
                return false;
            }
            if (!int.TryParse(txtStock.Text, out _))
            {
                MessageBox.Show("Stock inválido.");
                return false;
            }
            return true;
        }

        private void DataGridProductos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridProductos.SelectedItem is DataRowView row)
            {
                if (row.DataView.Table.Columns.Contains("Id"))
                    txtId.Text = row["Id"].ToString();
                if (row.DataView.Table.Columns.Contains("nombreproducto"))
                    txtNombre.Text = row["nombreproducto"].ToString();
                if (row.DataView.Table.Columns.Contains("preciounidad"))
                    txtPrecio.Text = row["preciounidad"].ToString();
                if (row.DataView.Table.Columns.Contains("stock"))
                    txtStock.Text = row["stock"].ToString();
            }
        }
    }
}