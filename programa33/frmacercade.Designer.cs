/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC19
 * Fecha: 08/12/2026
 * Hora: 11:53 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace programa33
{
	partial class frmacercade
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmacercade));
			this.picLogo = new System.Windows.Forms.PictureBox();
			this.lblSistema = new System.Windows.Forms.Label();
			this.lblversion = new System.Windows.Forms.Label();
			this.txtSistema = new System.Windows.Forms.TextBox();
			this.txtversion = new System.Windows.Forms.TextBox();
			this.lblSubmodulo = new System.Windows.Forms.Label();
			this.txtSubmodulo = new System.Windows.Forms.TextBox();
			this.lblInstitucion = new System.Windows.Forms.Label();
			this.txtInstitucion = new System.Windows.Forms.TextBox();
			this.gbintegrantes = new System.Windows.Forms.GroupBox();
			this.lblIntegrantes = new System.Windows.Forms.Label();
			this.lblKevinElPintor = new System.Windows.Forms.Label();
			this.lblEdwinElChad = new System.Windows.Forms.Label();
			this.lblIssacElChad = new System.Windows.Forms.Label();
			this.btncerrar = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
			this.gbintegrantes.SuspendLayout();
			this.SuspendLayout();
			// 
			// picLogo
			// 
			this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
			this.picLogo.Location = new System.Drawing.Point(84, 12);
			this.picLogo.Name = "picLogo";
			this.picLogo.Size = new System.Drawing.Size(105, 109);
			this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picLogo.TabIndex = 0;
			this.picLogo.TabStop = false;
			// 
			// lblSistema
			// 
			this.lblSistema.Location = new System.Drawing.Point(11, 138);
			this.lblSistema.Name = "lblSistema";
			this.lblSistema.Size = new System.Drawing.Size(48, 36);
			this.lblSistema.TabIndex = 1;
			this.lblSistema.Text = "sistema";
			// 
			// lblversion
			// 
			this.lblversion.Location = new System.Drawing.Point(12, 174);
			this.lblversion.Name = "lblversion";
			this.lblversion.Size = new System.Drawing.Size(47, 29);
			this.lblversion.TabIndex = 2;
			this.lblversion.Text = "version";
			// 
			// txtSistema
			// 
			this.txtSistema.Location = new System.Drawing.Point(65, 138);
			this.txtSistema.Name = "txtSistema";
			this.txtSistema.Size = new System.Drawing.Size(151, 20);
			this.txtSistema.TabIndex = 3;
			// 
			// txtversion
			// 
			this.txtversion.Location = new System.Drawing.Point(65, 174);
			this.txtversion.Name = "txtversion";
			this.txtversion.Size = new System.Drawing.Size(151, 20);
			this.txtversion.TabIndex = 4;
			// 
			// lblSubmodulo
			// 
			this.lblSubmodulo.Location = new System.Drawing.Point(11, 216);
			this.lblSubmodulo.Name = "lblSubmodulo";
			this.lblSubmodulo.Size = new System.Drawing.Size(58, 37);
			this.lblSubmodulo.TabIndex = 5;
			this.lblSubmodulo.Text = "submodulo";
			// 
			// txtSubmodulo
			// 
			this.txtSubmodulo.Location = new System.Drawing.Point(83, 213);
			this.txtSubmodulo.Name = "txtSubmodulo";
			this.txtSubmodulo.Size = new System.Drawing.Size(133, 20);
			this.txtSubmodulo.TabIndex = 6;
			// 
			// lblInstitucion
			// 
			this.lblInstitucion.Location = new System.Drawing.Point(12, 253);
			this.lblInstitucion.Name = "lblInstitucion";
			this.lblInstitucion.Size = new System.Drawing.Size(64, 37);
			this.lblInstitucion.TabIndex = 7;
			this.lblInstitucion.Text = "institucion";
			// 
			// txtInstitucion
			// 
			this.txtInstitucion.Location = new System.Drawing.Point(82, 253);
			this.txtInstitucion.Name = "txtInstitucion";
			this.txtInstitucion.Size = new System.Drawing.Size(134, 20);
			this.txtInstitucion.TabIndex = 8;
			// 
			// gbintegrantes
			// 
			this.gbintegrantes.Controls.Add(this.lblIssacElChad);
			this.gbintegrantes.Controls.Add(this.lblEdwinElChad);
			this.gbintegrantes.Controls.Add(this.lblKevinElPintor);
			this.gbintegrantes.Controls.Add(this.lblIntegrantes);
			this.gbintegrantes.Location = new System.Drawing.Point(247, 138);
			this.gbintegrantes.Name = "gbintegrantes";
			this.gbintegrantes.Size = new System.Drawing.Size(173, 179);
			this.gbintegrantes.TabIndex = 9;
			this.gbintegrantes.TabStop = false;
			this.gbintegrantes.Text = "integrantes";
			// 
			// lblIntegrantes
			// 
			this.lblIntegrantes.Location = new System.Drawing.Point(6, 25);
			this.lblIntegrantes.Name = "lblIntegrantes";
			this.lblIntegrantes.Size = new System.Drawing.Size(122, 31);
			this.lblIntegrantes.TabIndex = 0;
			this.lblIntegrantes.Text = "Sebastian Lopez Garcia";
			// 
			// lblKevinElPintor
			// 
			this.lblKevinElPintor.Location = new System.Drawing.Point(6, 56);
			this.lblKevinElPintor.Name = "lblKevinElPintor";
			this.lblKevinElPintor.Size = new System.Drawing.Size(122, 31);
			this.lblKevinElPintor.TabIndex = 1;
			this.lblKevinElPintor.Text = "Kevin Garcia Vega";
			// 
			// lblEdwinElChad
			// 
			this.lblEdwinElChad.Location = new System.Drawing.Point(6, 78);
			this.lblEdwinElChad.Name = "lblEdwinElChad";
			this.lblEdwinElChad.Size = new System.Drawing.Size(161, 37);
			this.lblEdwinElChad.TabIndex = 2;
			this.lblEdwinElChad.Text = "Edwin Rodrigo Ortega Rocha";
			// 
			// lblIssacElChad
			// 
			this.lblIssacElChad.Location = new System.Drawing.Point(6, 100);
			this.lblIssacElChad.Name = "lblIssacElChad";
			this.lblIssacElChad.Size = new System.Drawing.Size(141, 35);
			this.lblIssacElChad.TabIndex = 3;
			this.lblIssacElChad.Text = "Issac Calderon Vallejo";
			// 
			// btncerrar
			// 
			this.btncerrar.Location = new System.Drawing.Point(262, 41);
			this.btncerrar.Name = "btncerrar";
			this.btncerrar.Size = new System.Drawing.Size(131, 69);
			this.btncerrar.TabIndex = 10;
			this.btncerrar.Text = "cerrar";
			this.btncerrar.UseVisualStyleBackColor = true;
			// 
			// frmacercade
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(444, 329);
			this.Controls.Add(this.btncerrar);
			this.Controls.Add(this.gbintegrantes);
			this.Controls.Add(this.txtInstitucion);
			this.Controls.Add(this.lblInstitucion);
			this.Controls.Add(this.txtSubmodulo);
			this.Controls.Add(this.lblSubmodulo);
			this.Controls.Add(this.txtversion);
			this.Controls.Add(this.txtSistema);
			this.Controls.Add(this.lblversion);
			this.Controls.Add(this.lblSistema);
			this.Controls.Add(this.picLogo);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "frmacercade";
			this.Text = "acerca del sistema";
			((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
			this.gbintegrantes.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btncerrar;
		private System.Windows.Forms.Label lblIntegrantes;
		private System.Windows.Forms.Label lblKevinElPintor;
		private System.Windows.Forms.Label lblEdwinElChad;
		private System.Windows.Forms.Label lblIssacElChad;
		private System.Windows.Forms.GroupBox gbintegrantes;
		private System.Windows.Forms.TextBox txtInstitucion;
		private System.Windows.Forms.Label lblInstitucion;
		private System.Windows.Forms.TextBox txtSubmodulo;
		private System.Windows.Forms.Label lblSubmodulo;
		private System.Windows.Forms.TextBox txtversion;
		private System.Windows.Forms.TextBox txtSistema;
		private System.Windows.Forms.Label lblversion;
		private System.Windows.Forms.Label lblSistema;
		private System.Windows.Forms.PictureBox picLogo;
	}
}
