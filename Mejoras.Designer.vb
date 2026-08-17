<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Mejoras
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    ' ── Controles ─────────────────────────────────────────────────────────────
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlBody As System.Windows.Forms.Panel

    Friend WithEvents lblCodMejora As System.Windows.Forms.Label
    Friend WithEvents txtCodMejora As System.Windows.Forms.TextBox

    Friend WithEvents lblInmueble As System.Windows.Forms.Label
    Friend WithEvents cmbInmueble As System.Windows.Forms.ComboBox

    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker

    Friend WithEvents lblMonto As System.Windows.Forms.Label
    Friend WithEvents txtMonto As System.Windows.Forms.TextBox
    Friend WithEvents lblMontoSimbolo As System.Windows.Forms.Label

    Friend WithEvents lblStatus As System.Windows.Forms.Label

    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.lblCodMejora = New System.Windows.Forms.Label()
        Me.txtCodMejora = New System.Windows.Forms.TextBox()
        Me.lblInmueble = New System.Windows.Forms.Label()
        Me.cmbInmueble = New System.Windows.Forms.ComboBox()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
        Me.lblMonto = New System.Windows.Forms.Label()
        Me.txtMonto = New System.Windows.Forms.TextBox()
        Me.lblMontoSimbolo = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.SuspendLayout()

        ' pnlHeader
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 60, 100)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(680, 56)
        Me.pnlHeader.TabIndex = 0

        ' lblTitle
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(680, 56)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "  🛠️  Registrar Mejora de Inmueble"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft

        ' pnlBody
        Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        Me.pnlBody.Controls.Add(Me.lblCodMejora)
        Me.pnlBody.Controls.Add(Me.txtCodMejora)
        Me.pnlBody.Controls.Add(Me.lblInmueble)
        Me.pnlBody.Controls.Add(Me.cmbInmueble)
        Me.pnlBody.Controls.Add(Me.lblFecha)
        Me.pnlBody.Controls.Add(Me.dtpFecha)
        Me.pnlBody.Controls.Add(Me.lblMonto)
        Me.pnlBody.Controls.Add(Me.txtMonto)
        Me.pnlBody.Controls.Add(Me.lblMontoSimbolo)
        Me.pnlBody.Controls.Add(Me.lblStatus)
        Me.pnlBody.Controls.Add(Me.btnGuardar)
        Me.pnlBody.Controls.Add(Me.btnLimpiar)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 56)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Padding = New System.Windows.Forms.Padding(24, 18, 24, 18)
        Me.pnlBody.Size = New System.Drawing.Size(680, 300)
        Me.pnlBody.TabIndex = 1

        ' lblCodMejora
        Me.lblCodMejora.AutoSize = True
        Me.lblCodMejora.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCodMejora.ForeColor = System.Drawing.Color.FromArgb(60, 80, 110)
        Me.lblCodMejora.Location = New System.Drawing.Point(24, 30)
        Me.lblCodMejora.Name = "lblCodMejora"
        Me.lblCodMejora.Size = New System.Drawing.Size(130, 20)
        Me.lblCodMejora.TabIndex = 10
        Me.lblCodMejora.Text = "Código de Mejora:"

        ' txtCodMejora
        Me.txtCodMejora.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCodMejora.Location = New System.Drawing.Point(158, 27)
        Me.txtCodMejora.Name = "txtCodMejora"
        Me.txtCodMejora.Size = New System.Drawing.Size(140, 29)
        Me.txtCodMejora.TabIndex = 11

        ' lblInmueble
        Me.lblInmueble.AutoSize = True
        Me.lblInmueble.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblInmueble.ForeColor = System.Drawing.Color.FromArgb(60, 80, 110)
        Me.lblInmueble.Location = New System.Drawing.Point(24, 70)
        Me.lblInmueble.Name = "lblInmueble"
        Me.lblInmueble.Size = New System.Drawing.Size(91, 20)
        Me.lblInmueble.TabIndex = 12
        Me.lblInmueble.Text = "Inmueble:"

        ' cmbInmueble
        Me.cmbInmueble.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInmueble.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbInmueble.Location = New System.Drawing.Point(158, 67)
        Me.cmbInmueble.Name = "cmbInmueble"
        Me.cmbInmueble.Size = New System.Drawing.Size(390, 29)
        Me.cmbInmueble.TabIndex = 13

        ' lblFecha
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFecha.ForeColor = System.Drawing.Color.FromArgb(60, 80, 110)
        Me.lblFecha.Location = New System.Drawing.Point(24, 110)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(91, 20)
        Me.lblFecha.TabIndex = 14
        Me.lblFecha.Text = "Fecha:"

        ' dtpFecha
        Me.dtpFecha.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpFecha.Location = New System.Drawing.Point(158, 107)
        Me.dtpFecha.Name = "dtpFecha"
        Me.dtpFecha.Size = New System.Drawing.Size(200, 29)
        Me.dtpFecha.TabIndex = 15

        ' lblMonto
        Me.lblMonto.AutoSize = True
        Me.lblMonto.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblMonto.ForeColor = System.Drawing.Color.FromArgb(60, 80, 110)
        Me.lblMonto.Location = New System.Drawing.Point(24, 150)
        Me.lblMonto.Name = "lblMonto"
        Me.lblMonto.Size = New System.Drawing.Size(91, 20)
        Me.lblMonto.TabIndex = 16
        Me.lblMonto.Text = "Monto (S/.):"

        ' txtMonto
        Me.txtMonto.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtMonto.Location = New System.Drawing.Point(158, 147)
        Me.txtMonto.Name = "txtMonto"
        Me.txtMonto.Size = New System.Drawing.Size(140, 29)
        Me.txtMonto.TabIndex = 17

        ' lblMontoSimbolo (reservado, sin uso visual - se mantiene por paridad con Inmueble)
        Me.lblMontoSimbolo.Location = New System.Drawing.Point(0, 0)
        Me.lblMontoSimbolo.Name = "lblMontoSimbolo"
        Me.lblMontoSimbolo.Size = New System.Drawing.Size(100, 23)
        Me.lblMontoSimbolo.TabIndex = 0

        ' lblStatus
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatus.Location = New System.Drawing.Point(24, 195)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(500, 20)
        Me.lblStatus.TabIndex = 20

        ' btnGuardar
        Me.btnGuardar.BackColor = System.Drawing.Color.FromArgb(30, 100, 60)
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(24, 230)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(130, 34)
        Me.btnGuardar.TabIndex = 30
        Me.btnGuardar.Text = "💾  Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        AddHandler Me.btnGuardar.Click, AddressOf Me.btnGuardar_Click

        ' btnLimpiar
        Me.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(90, 105, 120)
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLimpiar.ForeColor = System.Drawing.Color.White
        Me.btnLimpiar.Location = New System.Drawing.Point(168, 230)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(130, 34)
        Me.btnLimpiar.TabIndex = 31
        Me.btnLimpiar.Text = "🔄  Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        AddHandler Me.btnLimpiar.Click, AddressOf Me.btnLimpiar_Click

        ' Mejoras form
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(245, 247, 250)
        Me.ClientSize = New System.Drawing.Size(680, 356)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Mejoras"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Mejoras de Inmuebles"
        AddHandler Me.Load, AddressOf Me.Mejoras_Load

        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBody.ResumeLayout(False)
        Me.pnlBody.PerformLayout()
        Me.ResumeLayout(False)
    End Sub
End Class
