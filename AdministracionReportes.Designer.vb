<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdministracionReportes
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnContratos As System.Windows.Forms.Button
    Friend WithEvents panel1 As System.Windows.Forms.Panel
    Friend WithEvents dgvReportes As System.Windows.Forms.DataGridView
    Friend WithEvents btnCatalogo As System.Windows.Forms.Button
    Friend WithEvents button1 As System.Windows.Forms.Button
    Friend WithEvents btnMejoras As System.Windows.Forms.Button
    Friend WithEvents btnPagos As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnContratos = New System.Windows.Forms.Button()
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.txtFiltrar = New System.Windows.Forms.TextBox()
        Me.btnFiltrar = New System.Windows.Forms.Button()
        Me.btnServiciosAlquiler = New System.Windows.Forms.Button()
        Me.dgvReportes = New System.Windows.Forms.DataGridView()
        Me.btnCatalogo = New System.Windows.Forms.Button()
        Me.button1 = New System.Windows.Forms.Button()
        Me.btnMejoras = New System.Windows.Forms.Button()
        Me.btnPagos = New System.Windows.Forms.Button()
        Me.panel1.SuspendLayout()
        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(822, 56)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "ADMINISTRACIÓN Y REPORTES ESTADÍSTICOS"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnContratos
        '
        Me.btnContratos.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnContratos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnContratos.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnContratos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnContratos.Location = New System.Drawing.Point(24, 33)
        Me.btnContratos.Margin = New System.Windows.Forms.Padding(2)
        Me.btnContratos.Name = "btnContratos"
        Me.btnContratos.Size = New System.Drawing.Size(231, 65)
        Me.btnContratos.TabIndex = 3
        Me.btnContratos.Text = "📄Reporte de Contratos"
        Me.btnContratos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnContratos.UseVisualStyleBackColor = False
        '
        'panel1
        '
        Me.panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.panel1.Controls.Add(Me.txtFiltrar)
        Me.panel1.Controls.Add(Me.btnFiltrar)
        Me.panel1.Controls.Add(Me.btnServiciosAlquiler)
        Me.panel1.Controls.Add(Me.dgvReportes)
        Me.panel1.Controls.Add(Me.btnCatalogo)
        Me.panel1.Controls.Add(Me.button1)
        Me.panel1.Controls.Add(Me.btnMejoras)
        Me.panel1.Controls.Add(Me.btnPagos)
        Me.panel1.Controls.Add(Me.btnContratos)
        Me.panel1.Location = New System.Drawing.Point(-1, 59)
        Me.panel1.Margin = New System.Windows.Forms.Padding(2)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(823, 594)
        Me.panel1.TabIndex = 4
        '
        'txtFiltrar
        '
        Me.txtFiltrar.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtFiltrar.Location = New System.Drawing.Point(452, 1)
        Me.txtFiltrar.Margin = New System.Windows.Forms.Padding(2)
        Me.txtFiltrar.Name = "txtFiltrar"
        Me.txtFiltrar.Size = New System.Drawing.Size(91, 29)
        Me.txtFiltrar.TabIndex = 10
        '
        'btnFiltrar
        '
        Me.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFiltrar.ForeColor = System.Drawing.Color.White
        Me.btnFiltrar.Location = New System.Drawing.Point(547, 4)
        Me.btnFiltrar.Margin = New System.Windows.Forms.Padding(2)
        Me.btnFiltrar.Name = "btnFiltrar"
        Me.btnFiltrar.Size = New System.Drawing.Size(60, 24)
        Me.btnFiltrar.TabIndex = 11
        Me.btnFiltrar.Text = "🔍 Buscar"
        Me.btnFiltrar.UseVisualStyleBackColor = False
        '
        'btnServiciosAlquiler
        '
        Me.btnServiciosAlquiler.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnServiciosAlquiler.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnServiciosAlquiler.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnServiciosAlquiler.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnServiciosAlquiler.Location = New System.Drawing.Point(24, 492)
        Me.btnServiciosAlquiler.Margin = New System.Windows.Forms.Padding(2)
        Me.btnServiciosAlquiler.Name = "btnServiciosAlquiler"
        Me.btnServiciosAlquiler.Size = New System.Drawing.Size(231, 65)
        Me.btnServiciosAlquiler.TabIndex = 9
        Me.btnServiciosAlquiler.Text = "🧾 Historial de Servicios de Alquiler"
        Me.btnServiciosAlquiler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnServiciosAlquiler.UseVisualStyleBackColor = False
        '
        'dgvReportes
        '
        Me.dgvReportes.BackgroundColor = System.Drawing.SystemColors.ButtonFace
        Me.dgvReportes.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvReportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReportes.Location = New System.Drawing.Point(295, 33)
        Me.dgvReportes.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvReportes.Name = "dgvReportes"
        Me.dgvReportes.RowHeadersWidth = 51
        Me.dgvReportes.Size = New System.Drawing.Size(504, 542)
        Me.dgvReportes.TabIndex = 8
        '
        'btnCatalogo
        '
        Me.btnCatalogo.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnCatalogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCatalogo.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnCatalogo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnCatalogo.Location = New System.Drawing.Point(24, 395)
        Me.btnCatalogo.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCatalogo.Name = "btnCatalogo"
        Me.btnCatalogo.Size = New System.Drawing.Size(231, 65)
        Me.btnCatalogo.TabIndex = 7
        Me.btnCatalogo.Text = "📖 Catálogo de Inmuebles"
        Me.btnCatalogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCatalogo.UseVisualStyleBackColor = False
        '
        'button1
        '
        Me.button1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.button1.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.button1.Location = New System.Drawing.Point(24, 302)
        Me.button1.Margin = New System.Windows.Forms.Padding(2)
        Me.button1.Name = "button1"
        Me.button1.Size = New System.Drawing.Size(231, 65)
        Me.button1.TabIndex = 6
        Me.button1.Text = "📊Reporte Consolidado"
        Me.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.button1.UseVisualStyleBackColor = False
        '
        'btnMejoras
        '
        Me.btnMejoras.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnMejoras.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMejoras.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnMejoras.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnMejoras.Location = New System.Drawing.Point(24, 209)
        Me.btnMejoras.Margin = New System.Windows.Forms.Padding(2)
        Me.btnMejoras.Name = "btnMejoras"
        Me.btnMejoras.Size = New System.Drawing.Size(231, 65)
        Me.btnMejoras.TabIndex = 5
        Me.btnMejoras.Text = "🛠️Historial de Mejoras"
        Me.btnMejoras.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMejoras.UseVisualStyleBackColor = False
        '
        'btnPagos
        '
        Me.btnPagos.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnPagos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPagos.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btnPagos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnPagos.Location = New System.Drawing.Point(24, 120)
        Me.btnPagos.Margin = New System.Windows.Forms.Padding(2)
        Me.btnPagos.Name = "btnPagos"
        Me.btnPagos.Size = New System.Drawing.Size(231, 65)
        Me.btnPagos.TabIndex = 4
        Me.btnPagos.Text = "💳Control de Pagos"
        Me.btnPagos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPagos.UseVisualStyleBackColor = False
        '
        'AdministracionReportes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(822, 649)
        Me.Controls.Add(Me.panel1)
        Me.Controls.Add(Me.lblTitle)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "AdministracionReportes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Administración y Reportes"
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        CType(Me.dgvReportes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnServiciosAlquiler As Button
    Friend WithEvents txtFiltrar As TextBox
    Friend WithEvents btnFiltrar As Button
End Class
