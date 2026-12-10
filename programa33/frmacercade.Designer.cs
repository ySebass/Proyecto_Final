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
			this.lblSubmodulo = new System.Windows.Forms.Label();
			this.lblInstitucion = new System.Windows.Forms.Label();
			this.gbintegrantes = new System.Windows.Forms.GroupBox();
			this.lblIssacElChad = new System.Windows.Forms.Label();
			this.lblEdwinElChad = new System.Windows.Forms.Label();
			this.lblKevinElPintor = new System.Windows.Forms.Label();
			this.lblIntegrantes = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.btncerrar = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
			this.gbintegrantes.SuspendLayout();
			this.SuspendLayout();
			// 
			// picLogo
			// 
			this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
			this.picLogo.Location = new System.Drawing.Point(170, 12);
			this.picLogo.Name = "picLogo";
			this.picLogo.Size = new System.Drawing.Size(105, 109);
			this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picLogo.TabIndex = 0;
			this.picLogo.TabStop = false;
			// 
			// lblSistema
			// 
			this.lblSistema.ForeColor = System.Drawing.Color.LightCoral;
			this.lblSistema.Location = new System.Drawing.Point(11, 138);
			this.lblSistema.Name = "lblSistema";
			this.lblSistema.Size = new System.Drawing.Size(48, 36);
			this.lblSistema.TabIndex = 1;
			this.lblSistema.Text = "sistema:";
			// 
			// lblversion
			// 
			this.lblversion.ForeColor = System.Drawing.Color.LightCoral;
			this.lblversion.Location = new System.Drawing.Point(12, 174);
			this.lblversion.Name = "lblversion";
			this.lblversion.Size = new System.Drawing.Size(47, 29);
			this.lblversion.TabIndex = 2;
			this.lblversion.Text = "version:";
			// 
			// lblSubmodulo
			// 
			this.lblSubmodulo.ForeColor = System.Drawing.Color.LightCoral;
			this.lblSubmodulo.Location = new System.Drawing.Point(11, 216);
			this.lblSubmodulo.Name = "lblSubmodulo";
			this.lblSubmodulo.Size = new System.Drawing.Size(66, 37);
			this.lblSubmodulo.TabIndex = 5;
			this.lblSubmodulo.Text = "submodulo:";
			// 
			// lblInstitucion
			// 
			this.lblInstitucion.ForeColor = System.Drawing.Color.LightCoral;
			this.lblInstitucion.Location = new System.Drawing.Point(12, 253);
			this.lblInstitucion.Name = "lblInstitucion";
			this.lblInstitucion.Size = new System.Drawing.Size(64, 37);
			this.lblInstitucion.TabIndex = 7;
			this.lblInstitucion.Text = "institucion:";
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
			// lblIssacElChad
			// 
			this.lblIssacElChad.Location = new System.Drawing.Point(6, 100);
			this.lblIssacElChad.Name = "lblIssacElChad";
			this.lblIssacElChad.Size = new System.Drawing.Size(141, 35);
			this.lblIssacElChad.TabIndex = 3;
			this.lblIssacElChad.Text = "Issac Calderon Vallejo";
			// 
			// lblEdwinElChad
			// 
			this.lblEdwinElChad.Location = new System.Drawing.Point(6, 78);
			this.lblEdwinElChad.Name = "lblEdwinElChad";
			this.lblEdwinElChad.Size = new System.Drawing.Size(161, 37);
			this.lblEdwinElChad.TabIndex = 2;
			this.lblEdwinElChad.Text = "Edwin Rodrigo Ortega Rocha";
			// 
			// lblKevinElPintor
			// 
			this.lblKevinElPintor.Location = new System.Drawing.Point(6, 56);
			this.lblKevinElPintor.Name = "lblKevinElPintor";
			this.lblKevinElPintor.Size = new System.Drawing.Size(122, 31);
			this.lblKevinElPintor.TabIndex = 1;
			this.lblKevinElPintor.Text = "Kevin Garcia Vega";
			// 
			// lblIntegrantes
			// 
			this.lblIntegrantes.Location = new System.Drawing.Point(6, 36);
			this.lblIntegrantes.Name = "lblIntegrantes";
			this.lblIntegrantes.Size = new System.Drawing.Size(122, 21);
			this.lblIntegrantes.TabIndex = 0;
			this.lblIntegrantes.Text = "Sebastian Lopez Garcia";
			// 
			// label1
			// 
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Location = new System.Drawing.Point(75, 138);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 10;
			this.label1.Text = "Proyecto final";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(75, 174);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 11;
			this.label2.Text = "Version 1.0.0";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(75, 216);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(142, 23);
			this.label3.TabIndex = 12;
			this.label3.Text = "METODOLOGIAS ÁGILES";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(75, 230);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(142, 23);
			this.label4.TabIndex = 13;
			this.label4.Text = "Emplea Frameworks ";
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(75, 253);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(100, 23);
			this.label5.TabIndex = 14;
			this.label5.Text = "CBTIS217";
			// 
			// btncerrar
			// 
			this.btncerrar.BackColor = System.Drawing.Color.LightCoral;
			this.btncerrar.ForeColor = System.Drawing.Color.Black;
			this.btncerrar.Location = new System.Drawing.Point(98, 279);
			this.btncerrar.Name = "btncerrar";
			this.btncerrar.Size = new System.Drawing.Size(109, 38);
			this.btncerrar.TabIndex = 15;
			this.btncerrar.Text = "Cerrar";
			this.btncerrar.UseVisualStyleBackColor = false;
			this.btncerrar.Click += new System.EventHandler(this.BtncerrarClick);
			// 
			// frmacercade
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
			this.ClientSize = new System.Drawing.Size(444, 329);
			this.Controls.Add(this.btncerrar);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.gbintegrantes);
			this.Controls.Add(this.lblInstitucion);
			this.Controls.Add(this.lblSubmodulo);
			this.Controls.Add(this.lblversion);
			this.Controls.Add(this.lblSistema);
			this.Controls.Add(this.picLogo);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "frmacercade";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Acerca del sistema";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
			this.gbintegrantes.ResumeLayout(false);
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Button btncerrar;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblIntegrantes;
		private System.Windows.Forms.Label lblKevinElPintor;
		private System.Windows.Forms.Label lblEdwinElChad;
		private System.Windows.Forms.Label lblIssacElChad;
		private System.Windows.Forms.GroupBox gbintegrantes;
		private System.Windows.Forms.Label lblInstitucion;
		private System.Windows.Forms.Label lblSubmodulo;
		private System.Windows.Forms.Label lblversion;
		private System.Windows.Forms.Label lblSistema;
		private System.Windows.Forms.PictureBox picLogo;
	}
}
