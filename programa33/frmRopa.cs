/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC24
 * Fecha: 01/12/2026
 * Hora: 12:02 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
 
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace programa33
{
	public partial class frmRopa : Form
	{
		private string cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Sistema.mdb;";
		private int idSeleccionado = 0;
		public frmRopa()
		{
			InitializeComponent();
			CargarDatos();
		}

		// 1. READ (Leer y mostrar el inventario de ropa)
		private void CargarDatos()
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT Id, Prenda, Talla, Precio, Stock FROM Productos";
					OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
					DataTable dt = new DataTable();
					da.Fill(dt);
					dgvRopa.DataSource = dt;
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al cargar inventario:\n" + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		// 2. CREATE (Agrega nueva prenda)
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtPrenda.Text) || string.IsNullOrWhiteSpace(txtTalla.Text) ||
			    string.IsNullOrWhiteSpace(txtPrecio.Text) || string.IsNullOrWhiteSpace(txtStock.Text))
			{
				MessageBox.Show("Completa todos los datos de la prenda", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "INSERT INTO Productos (Prenda, Talla, Precio, Stock) VALUES (?, ?, ?, ?)";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Prenda", txtPrenda.Text.Trim());
						cmd.Parameters.AddWithValue("@Talla", txtTalla.Text.Trim());
						cmd.Parameters.AddWithValue("@Precio", Convert.ToDecimal(txtPrecio.Text.Trim()));
						cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text.Trim()));
						
						cmd.ExecuteNonQuery();
						MessageBox.Show("Prenda registrada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos();
					}
				}
				catch (FormatException)
				{
					MessageBox.Show("El Precio y el Stock deben ser valores numéricos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
				catch (Exception ex)
				{
					MessageBox.Show("ERROR al guardar:\n" + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		// 3. UPDATE (Actualiza prenda existente)
		void BtnEditarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTalla.Text))
			{
				MessageBox.Show("Selecciona una prenda de la tabla primero", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "UPDATE Productos SET Prenda = ?, Talla = ?, Precio = ?, Stock = ? WHERE Id = ?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						// El orden coincide exactamente con los '?' de la consulta
						cmd.Parameters.AddWithValue("@Prenda", txtPrenda.Text.Trim());
						cmd.Parameters.AddWithValue("@Talla", txtTalla.Text.Trim());
						cmd.Parameters.AddWithValue("@Precio", Convert.ToDecimal(txtPrecio.Text.Trim()));
						cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text.Trim()));
						cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(idSeleccionado));
						cmd.Parameters.AddWithValue("@Id", idSeleccionado);

						cmd.ExecuteNonQuery();
						MessageBox.Show("Prenda actualizada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos();
					}
				}
				catch (FormatException)
				{
					MessageBox.Show("Verifica que Precio, Stock e ID sean números válidos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
				catch (Exception ex)
				{
					MessageBox.Show("ERROR al actualizar:\n" + ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void LimpiarCampos()
		{
			idSeleccionado = 0;
			txtTalla.Clear();
			txtPrenda.Clear();
			txtTalla.Clear();
			txtPrecio.Clear();
			txtStock.Clear();
			txtPrenda.Focus();
		}

		void BtnLimpiarClick(object sender, EventArgs e)
		{
			LimpiarCampos();
		}

		// 4. DELETE (Elimina prenda)
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtTalla.Text))
			{
				MessageBox.Show("Selecciona una prenda de la tabla primero", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult confirmacion = MessageBox.Show("¿Seguro que deseas eliminar esta prenda del inventario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (confirmacion == DialogResult.No)
				return;

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "DELETE FROM Productos WHERE Id = ?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Id", idSeleccionado);
						cmd.ExecuteNonQuery();
						MessageBox.Show("Prenda eliminada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al eliminar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		// Seleccionar fila de la tabla para cargar en los TextBox
		void DgvRopaCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow fila = dgvRopa.Rows[e.RowIndex];
				idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
				txtTalla.Text = fila.Cells["Id"].Value.ToString();
				txtPrenda.Text = fila.Cells["Prenda"].Value.ToString();
				txtTalla.Text = fila.Cells["Talla"].Value.ToString();
				txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
				txtStock.Text = fila.Cells["Stock"].Value.ToString();
			}
		}
		
		// 5. SEARCH (Busca prendas por nombre o talla)
		void BtnBuscarClick(object sender, EventArgs e)
		{
		    // Si el cuadro de búsqueda está vacío, vuelve a mostrar todo el inventario
		    if (string.IsNullOrWhiteSpace(txtBuscar.Text))
		    {
		        CargarDatos();
		        return;
		    }
		
		    using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
		    {
		        try
		        {
		            conn.Open();
		            // Busca coincidencias parciales en Prenda o Talla
		            string query = "SELECT Id, Prenda, Talla, Precio, Stock FROM Productos WHERE Prenda LIKE ? OR Talla LIKE ?";
		            using (OleDbCommand cmd = new OleDbCommand(query, conn))
		            {
		                string filtro = "%" + txtBuscar.Text.Trim() + "%";
		                cmd.Parameters.AddWithValue("@Prenda", filtro);
		                cmd.Parameters.AddWithValue("@Talla", filtro);
		
		                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
		                DataTable dt = new DataTable();
		                da.Fill(dt);
		                dgvRopa.DataSource = dt;
		
		                if (dt.Rows.Count == 0)
		                {
		                    MessageBox.Show("No se encontraron prendas con ese criterio.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
		                }
		            }
		        }
		        catch (Exception ex)
		        {
		            MessageBox.Show("Error al buscar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		        }
		    }
		}

	}
}
