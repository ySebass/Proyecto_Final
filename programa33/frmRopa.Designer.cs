/*
 * Creado por SharpDevelop.
 * Usuario: CC1_PC24
 * Fecha: 01/12/2026
 * Hora: 12:02 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace programa33
{
	partial class frmRopa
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtTalla = new System.Windows.Forms.TextBox();
			this.txtPrenda = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.btnEditar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.dgvRopa = new System.Windows.Forms.DataGridView();
			this.txtStock = new System.Windows.Forms.TextBox();
			this.lblStock = new System.Windows.Forms.Label();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.txtBuscar = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvRopa)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.LightCoral;
			this.label1.Location = new System.Drawing.Point(25, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(50, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Talla";
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.LightCoral;
			this.label2.Location = new System.Drawing.Point(16, 38);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(59, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Prenda";
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.LightCoral;
			this.label3.Location = new System.Drawing.Point(16, 58);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(82, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Precio";
			// 
			// txtTalla
			// 
			this.txtTalla.Location = new System.Drawing.Point(69, 12);
			this.txtTalla.Name = "txtTalla";
			this.txtTalla.Size = new System.Drawing.Size(53, 20);
			this.txtTalla.TabIndex = 3;
			// 
			// txtPrenda
			// 
			this.txtPrenda.Location = new System.Drawing.Point(69, 35);
			this.txtPrenda.Name = "txtPrenda";
			this.txtPrenda.Size = new System.Drawing.Size(100, 20);
			this.txtPrenda.TabIndex = 4;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(69, 58);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(100, 20);
			this.txtPrecio.TabIndex = 5;
			// 
			// btnGuardar
			// 
			this.btnGuardar.BackColor = System.Drawing.Color.LightCoral;
			this.btnGuardar.Font = new System.Drawing.Font("Malgun Gothic", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGuardar.Location = new System.Drawing.Point(37, 101);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(50, 23);
			this.btnGuardar.TabIndex = 6;
			this.btnGuardar.Text = "Guardar";
			this.btnGuardar.UseVisualStyleBackColor = false;
			this.btnGuardar.Click += new System.EventHandler(this.BtnGuardarClick);
			// 
			// btnEditar
			// 
			this.btnEditar.BackColor = System.Drawing.Color.LightCoral;
			this.btnEditar.Font = new System.Drawing.Font("Malgun Gothic", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEditar.Location = new System.Drawing.Point(93, 100);
			this.btnEditar.Name = "btnEditar";
			this.btnEditar.Size = new System.Drawing.Size(50, 23);
			this.btnEditar.TabIndex = 7;
			this.btnEditar.Text = "Editar";
			this.btnEditar.UseVisualStyleBackColor = false;
			this.btnEditar.Click += new System.EventHandler(this.BtnEditarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.LightCoral;
			this.btnEliminar.Font = new System.Drawing.Font("Malgun Gothic", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEliminar.Location = new System.Drawing.Point(149, 100);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(50, 24);
			this.btnEliminar.TabIndex = 8;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.BackColor = System.Drawing.Color.LightCoral;
			this.btnLimpiar.Font = new System.Drawing.Font("Malgun Gothic", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpiar.Location = new System.Drawing.Point(205, 100);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(51, 24);
			this.btnLimpiar.TabIndex = 9;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = false;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// dgvRopa
			// 
			this.dgvRopa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRopa.Location = new System.Drawing.Point(13, 129);
			this.dgvRopa.Name = "dgvRopa";
			this.dgvRopa.Size = new System.Drawing.Size(319, 133);
			this.dgvRopa.TabIndex = 10;
			this.dgvRopa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRopaCellClick);
			// 
			// txtStock
			// 
			this.txtStock.Location = new System.Drawing.Point(231, 12);
			this.txtStock.Name = "txtStock";
			this.txtStock.Size = new System.Drawing.Size(53, 20);
			this.txtStock.TabIndex = 12;
			// 
			// lblStock
			// 
			this.lblStock.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStock.ForeColor = System.Drawing.Color.LightCoral;
			this.lblStock.Location = new System.Drawing.Point(187, 15);
			this.lblStock.Name = "lblStock";
			this.lblStock.Size = new System.Drawing.Size(50, 23);
			this.lblStock.TabIndex = 11;
			this.lblStock.Text = "Stock";
			// 
			// btnBuscar
			// 
			this.btnBuscar.Font = new System.Drawing.Font("Malgun Gothic", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBuscar.Location = new System.Drawing.Point(242, 70);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(51, 24);
			this.btnBuscar.TabIndex = 13;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = true;
			this.btnBuscar.Click += new System.EventHandler(this.BtnBuscarClick);
			// 
			// txtBuscar
			// 
			this.txtBuscar.Location = new System.Drawing.Point(218, 41);
			this.txtBuscar.Name = "txtBuscar";
			this.txtBuscar.Size = new System.Drawing.Size(100, 20);
			this.txtBuscar.TabIndex = 14;
			// 
			// frmRopa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
			this.ClientSize = new System.Drawing.Size(344, 274);
			this.Controls.Add(this.txtBuscar);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.txtStock);
			this.Controls.Add(this.lblStock);
			this.Controls.Add(this.dgvRopa);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnEditar);
			this.Controls.Add(this.btnGuardar);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.txtPrenda);
			this.Controls.Add(this.txtTalla);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Name = "frmRopa";
			this.Text = "FlowersBit";
			((System.ComponentModel.ISupportInitialize)(this.dgvRopa)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtBuscar;
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.Label lblStock;
		private System.Windows.Forms.TextBox txtStock;
		private System.Windows.Forms.DataGridView dgvRopa;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnEditar;
		private System.Windows.Forms.Button btnGuardar;
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.TextBox txtPrenda;
		private System.Windows.Forms.TextBox txtTalla;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}
