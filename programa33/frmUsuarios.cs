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
	/// <summary>
	/// Description of frmUsuarios.
	/// </summary>
	public partial class frmUsuarios : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=Sistema maistro.mdb;";
		public frmUsuarios()
		{
			
			InitializeComponent();
			CargarDatos(); //carga la tabla de nose que
			
		}
		//1.Read (leer y mostrar la tabla)
		private void CargarDatos()
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					//
					string query = "SELECT Id, Usuario, Clave FROM Usuarios";
					OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
						DataTable dt = new DataTable();
					da.Fill(dt);
					dgvUsuarios.DataSource = dt;        
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al cargar datos\n"+ ex.Message, "Error Crítico",MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		// 2. CREATE (Agrega nuevo usuario)
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
			{
				MessageBox.Show("Completa usuario y contraseña","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using(OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "INSERT INTO Usuarios (Usuario, Clave) VALUES (?, ?)";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario registrado correctamente", "Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
						//LimpiarCampos();
						CargarDatos();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("ERROR al guardar:\n" + ex.Message, "ERROR", MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
			}
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			txtID.ReadOnly=false;
			if(string.IsNullOrWhiteSpace(txtID.Text))
             {
                 MessageBox.Show("Completa usuario y contraseña","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                 return;
             }
             using(OleDbConnection conn = new OleDbConnection(cadenaConexion))
             {
                 try
                 {
                     conn.Open();
                     string query = "UPDATE Usuarios SET Usuario = ?, Clave = ? WHERE Id = ?";
                     using (OleDbCommand cmd = new OleDbCommand(query, conn))
                     {
                         //El orden debe conincidir exactamente con los '?' de arriba
                         cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
                         cmd.Parameters.AddWithValue("@Clave", txtClave.Text.Trim());
                         cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
                         cmd.ExecuteNonQuery();
                         MessageBox.Show("Usuario actualizado", "Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
                         //LimpiarCampos();
                         CargarDatos();
                     }
                 }
                 catch(Exception ex)
                 {
                     MessageBox.Show("ERROR al guardar:\n" + ex.Message, "ERROR", MessageBoxButtons.OK,MessageBoxIcon.Error);
                 }
         	}
		}
		
		private void LimpiarCampos()
		{
			txtID.Clear();
			txtUsuario.Clear();
			txtClave.Clear();
			txtUsuario.Focus();
		}
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			LimpiarCampos();
		}
		//4. DELETE (Elimina usuarios)
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtID.Text))
			{
				MessageBox.Show("Selecciona un usuario de la tabla primero","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			DialogResult confirmacion = MessageBox.Show("¿Seguro que deseas eliminar este usuario?","Conformar",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			if(confirmacion == DialogResult.No)
				return;
			using(OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "DELETE FROM Usuarios WHERE Id = ?";
					using(OleDbCommand cmd = new OleDbCommand(query,conn))
					{
						cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtID.Text));
						cmd.ExecuteNonQuery();
						MessageBox.Show("Usuario eliminado","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al eliminar:\n"+ ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
				}
			}
		}
		
		void DgvUsuariosCellClick(object sender, DataGridViewCellEventArgs e)
		{
			if(e.RowIndex >= 0)
			{
				DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
				txtID.Text = fila.Cells["Id"].Value.ToString();
				txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
				txtClave.Text = fila.Cells["Clave"].Value.ToString();
			}
		}
	}
}
