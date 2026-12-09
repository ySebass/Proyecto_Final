/*
 * Created by SharpDevelop.
 * User: CC2_PC09
 * Date: 08/12/2026
 * Time: 07:46 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace programa33
{
	partial class frmContenedor
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmContenedor));
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.btnGestion = new System.Windows.Forms.ToolStripButton();
			this.btnAcercaDe = new System.Windows.Forms.ToolStripButton();
			this.btnCerrarSesion = new System.Windows.Forms.ToolStripButton();
			this.btnSalir = new System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// toolStrip1
			// 
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
									this.btnGestion,
									this.btnAcercaDe,
									this.btnCerrarSesion,
									this.btnSalir});
			this.toolStrip1.Location = new System.Drawing.Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(374, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			// 
			// btnGestion
			// 
			this.btnGestion.Image = ((System.Drawing.Image)(resources.GetObject("btnGestion.Image")));
			this.btnGestion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnGestion.Name = "btnGestion";
			this.btnGestion.Size = new System.Drawing.Size(77, 22);
			this.btnGestion.Text = "Gestionar";
			this.btnGestion.Click += new System.EventHandler(this.BtnGestionClick);
			// 
			// btnAcercaDe
			// 
			this.btnAcercaDe.Image = ((System.Drawing.Image)(resources.GetObject("btnAcercaDe.Image")));
			this.btnAcercaDe.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnAcercaDe.Name = "btnAcercaDe";
			this.btnAcercaDe.Size = new System.Drawing.Size(80, 22);
			this.btnAcercaDe.Text = "Acerca De";
			this.btnAcercaDe.Click += new System.EventHandler(this.BtnAcercaDeClick);
			// 
			// btnCerrarSesion
			// 
			this.btnCerrarSesion.Image = ((System.Drawing.Image)(resources.GetObject("btnCerrarSesion.Image")));
			this.btnCerrarSesion.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnCerrarSesion.Name = "btnCerrarSesion";
			this.btnCerrarSesion.Size = new System.Drawing.Size(96, 22);
			this.btnCerrarSesion.Text = "Cerrar Sesion";
			this.btnCerrarSesion.Click += new System.EventHandler(this.ToolStripButton3Click);
			// 
			// btnSalir
			// 
			this.btnSalir.Image = ((System.Drawing.Image)(resources.GetObject("btnSalir.Image")));
			this.btnSalir.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(49, 22);
			this.btnSalir.Text = "Salir";
			this.btnSalir.Click += new System.EventHandler(this.ToolStripButton4Click);
			// 
			// frmContenedor
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(374, 261);
			this.Controls.Add(this.toolStrip1);
			this.IsMdiContainer = true;
			this.Name = "frmContenedor";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Modulo de navegacion";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.ToolStripButton btnSalir;
		private System.Windows.Forms.ToolStripButton btnCerrarSesion;
		private System.Windows.Forms.ToolStripButton btnAcercaDe;
		private System.Windows.Forms.ToolStripButton btnGestion;
		private System.Windows.Forms.ToolStrip toolStrip1;
	}
}
