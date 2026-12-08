/*
 * Created by SharpDevelop.
 * User: CC1_PC24
 * Date: 30/11/2026
 * Time: 08:10 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace programa33
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Sistema.mdb;";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{					
			//1. Validar que los cambios no estén vaciós
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor ingrese usuario o contraseña.","AMENAZA",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			//2. Conectar y consultar en Access
			using(OleDbConnection conn=new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND clave=?";
						using (OleDbCommand cmd=new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Usuario",txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave",txtContraseña.Text.Trim());
						//ExecuteScalarevalue el numero de coincidencias encontradas
						int coincidencias=Convert.ToInt32(cmd.ExecuteScalar());
						 if(coincidencias > 0)
                          {
                              MessageBox.Show("¡Bienvenido al sistema, "+ txtUsuario.Text+" !", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                              frmContenedor menu = new frmContenedor();
                              menu.Show();
                              this.Hide();
                          }
                          else
                          {
                              MessageBox.Show("Usuario o Contraseña incorrecto ", "Acceso Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                          }
                     }
                 }
                 catch (Exception ex)
                 {
                    MessageBox.Show("Error de conexion con la base de datos:\n"+ ex.Message, "Error Crítico",MessageBoxButtons.OK, MessageBoxIcon.Error);
                 }
             }
		
		}
	}
}
