/*
 * Created by SharpDevelop.
 * User: CC2_PC09
 * Date: 08/12/2026
 * Time: 07:46 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using programa33;
using System.Drawing;
using System.Windows.Forms;

namespace programa33
{
	/// <summary>
	/// Description of frmContenedor.
	/// </summary>
	public partial class frmContenedor : Form
	{
		public frmContenedor()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{	
			 DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas salir por completo de la aplicación?", "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
             if (respuesta == DialogResult.Yes)
             {
                 Application.Exit();
             }
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
			DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas cerrar sesion?", "Confirmar y cerrar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
             if (respuesta == DialogResult.Yes)
             {
             	MainForm n=new MainForm();
             	n.Show();
             	this.Hide();
             }
		}
		
		void BtnGestionClick(object sender, EventArgs e)
		{
             Form frm = ValidarVentanaAbierta(typeof(programa33.frmUsuarios));
             if(frm == null)
             {
                 programa33.frmUsuarios programa33 = new programa33.frmUsuarios();
                 programa33.MdiParent=this;
                 programa33.WindowState=FormWindowState.Maximized;
                 programa33.Show();
             }
             else
             {
                 frm.Activate();
             }
         }
         private Form ValidarVentanaAbierta(Type tipoFormulario)
         {
             foreach (Form hijoAbierto in this.MdiChildren)
             {
                 if(hijoAbierto.GetType() == tipoFormulario)
                 {
                     return hijoAbierto;
                 }
             }
             return null;
         }
        
		void BtnAcercaDeClick(object sender, EventArgs e)
		{
    		frmacercade frmacerca = new frmacercade();
    		frmacerca.MdiParent = this;
    		frmacerca.Show();
		}
	}
}
