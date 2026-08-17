<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Inmueble
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    Friend WithEvents lblStatus As System.Windows.Forms.Label

    Friend WithEvents lblBuscar As System.Windows.Forms.Label
    Friend WithEvents txtBuscarCod As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents sepLine As System.Windows.Forms.Label

    Friend WithEvents lblCodInmueble As System.Windows.Forms.Label
    Friend WithEvents txtCodInmueble As System.Windows.Forms.TextBox

    Friend WithEvents lblTipoInmueble As System.Windows.Forms.Label
    Friend WithEvents cmbTipoInmueble As System.Windows.Forms.ComboBox

    Friend WithEvents lblDireccion As System.Windows.Forms.Label
    Friend WithEvents txtDireccion As System.Windows.Forms.TextBox

    Friend WithEvents lblPrecio As System.Windows.Forms.Label
    Friend WithEvents txtPrecio As System.Windows.Forms.TextBox
    Friend WithEvents lblPrecioSimbolo As System.Windows.Forms.Label

    Friend WithEvents grpEstado As System.Windows.Forms.GroupBox
    Friend WithEvents cmbEstado As System.Windows.Forms.ComboBox

    Friend WithEvents lblDocLabel As System.Windows.Forms.Label
    Friend WithEvents lblDocumento As System.Windows.Forms.Label
    Friend WithEvents btnAdjuntar As System.Windows.Forms.Button

    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.btnMejora = New System.Windows.Forms.Button()
        Me.lblTotalMejoras = New System.Windows.Forms.Label()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.txtBuscarCod = New System.Windows.Forms.TextBox()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.sepLine = New System.Windows.Forms.Label()
        Me.lblCodInmueble = New System.Windows.Forms.Label()
        Me.txtCodInmueble = New System.Windows.Forms.TextBox()
        Me.lblTipoInmueble = New System.Windows.Forms.Label()
        Me.cmbTipoInmueble = New System.Windows.Forms.ComboBox()
        Me.lblDireccion = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.txtPrecio = New System.Windows.Forms.TextBox()
        Me.grpEstado = New System.Windows.Forms.GroupBox()
        Me.cmbEstado = New System.Windows.Forms.ComboBox()
        Me.lblDocLabel = New System.Windows.Forms.Label()
        Me.lblDocumento = New System.Windows.Forms.Label()
        Me.btnAdjuntar = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.lblPrecioSimbolo = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.grpEstado.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(510, 46)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(510, 46)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "  🏠  Registro de Inmuebles"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlBody
        '
        Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlBody.Controls.Add(Me.btnMejora)
        Me.pnlBody.Controls.Add(Me.lblTotalMejoras)
        Me.pnlBody.Controls.Add(Me.lblBuscar)
        Me.pnlBody.Controls.Add(Me.txtBuscarCod)
        Me.pnlBody.Controls.Add(Me.btnBuscar)
        Me.pnlBody.Controls.Add(Me.sepLine)
        Me.pnlBody.Controls.Add(Me.lblCodInmueble)
        Me.pnlBody.Controls.Add(Me.txtCodInmueble)
        Me.pnlBody.Controls.Add(Me.lblTipoInmueble)
        Me.pnlBody.Controls.Add(Me.cmbTipoInmueble)
        Me.pnlBody.Controls.Add(Me.lblDireccion)
        Me.pnlBody.Controls.Add(Me.txtDireccion)
        Me.pnlBody.Controls.Add(Me.lblPrecio)
        Me.pnlBody.Controls.Add(Me.txtPrecio)
        Me.pnlBody.Controls.Add(Me.grpEstado)
        Me.pnlBody.Controls.Add(Me.lblDocLabel)
        Me.pnlBody.Controls.Add(Me.lblDocumento)
        Me.pnlBody.Controls.Add(Me.btnAdjuntar)
        Me.pnlBody.Controls.Add(Me.lblStatus)
        Me.pnlBody.Controls.Add(Me.btnGuardar)
        Me.pnlBody.Controls.Add(Me.btnEliminar)
        Me.pnlBody.Controls.Add(Me.btnLimpiar)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 46)
        Me.pnlBody.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Padding = New System.Windows.Forms.Padding(18, 15, 18, 15)
        Me.pnlBody.Size = New System.Drawing.Size(510, 352)
        Me.pnlBody.TabIndex = 1
        '
        'btnMejora
        '
        Me.btnMejora.BackColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnMejora.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMejora.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnMejora.ForeColor = System.Drawing.Color.White
        Me.btnMejora.Location = New System.Drawing.Point(376, 15)
        Me.btnMejora.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnMejora.Name = "btnMejora"
        Me.btnMejora.Size = New System.Drawing.Size(43, 23)
        Me.btnMejora.TabIndex = 101
        Me.btnMejora.Text = "➕"
        Me.btnMejora.UseVisualStyleBackColor = False
        '
        'lblTotalMejoras
        '
        Me.lblTotalMejoras.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTotalMejoras.Location = New System.Drawing.Point(26, 233)
        Me.lblTotalMejoras.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTotalMejoras.Name = "lblTotalMejoras"
        Me.lblTotalMejoras.Size = New System.Drawing.Size(375, 16)
        Me.lblTotalMejoras.TabIndex = 100
        Me.lblTotalMejoras.Text = "Total invertido en mejoras: S/ 0.00"
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(18, 18)
        Me.lblBuscar.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(139, 20)
        Me.lblBuscar.TabIndex = 10
        Me.lblBuscar.Text = "Buscar por código:"
        '
        'txtBuscarCod
        '
        Me.txtBuscarCod.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuscarCod.Location = New System.Drawing.Point(126, 14)
        Me.txtBuscarCod.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtBuscarCod.Name = "txtBuscarCod"
        Me.txtBuscarCod.Size = New System.Drawing.Size(121, 29)
        Me.txtBuscarCod.TabIndex = 11
        '
        'btnBuscar
        '
        Me.btnBuscar.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscar.ForeColor = System.Drawing.Color.White
        Me.btnBuscar.Location = New System.Drawing.Point(256, 14)
        Me.btnBuscar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(66, 21)
        Me.btnBuscar.TabIndex = 12
        Me.btnBuscar.Text = "🔍 Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = False
        '
        'sepLine
        '
        Me.sepLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.sepLine.Location = New System.Drawing.Point(18, 46)
        Me.sepLine.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sepLine.Name = "sepLine"
        Me.sepLine.Size = New System.Drawing.Size(471, 1)
        Me.sepLine.TabIndex = 99
        '
        'lblCodInmueble
        '
        Me.lblCodInmueble.AutoSize = True
        Me.lblCodInmueble.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCodInmueble.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblCodInmueble.Location = New System.Drawing.Point(18, 58)
        Me.lblCodInmueble.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCodInmueble.Name = "lblCodInmueble"
        Me.lblCodInmueble.Size = New System.Drawing.Size(62, 20)
        Me.lblCodInmueble.TabIndex = 20
        Me.lblCodInmueble.Text = "Código:"
        '
        'txtCodInmueble
        '
        Me.txtCodInmueble.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtCodInmueble.Location = New System.Drawing.Point(118, 56)
        Me.txtCodInmueble.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtCodInmueble.Name = "txtCodInmueble"
        Me.txtCodInmueble.Size = New System.Drawing.Size(106, 29)
        Me.txtCodInmueble.TabIndex = 21
        '
        'lblTipoInmueble
        '
        Me.lblTipoInmueble.AutoSize = True
        Me.lblTipoInmueble.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTipoInmueble.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblTipoInmueble.Location = New System.Drawing.Point(18, 88)
        Me.lblTipoInmueble.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTipoInmueble.Name = "lblTipoInmueble"
        Me.lblTipoInmueble.Size = New System.Drawing.Size(44, 20)
        Me.lblTipoInmueble.TabIndex = 22
        Me.lblTipoInmueble.Text = "Tipo:"
        '
        'cmbTipoInmueble
        '
        Me.cmbTipoInmueble.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoInmueble.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbTipoInmueble.Location = New System.Drawing.Point(118, 85)
        Me.cmbTipoInmueble.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmbTipoInmueble.Name = "cmbTipoInmueble"
        Me.cmbTipoInmueble.Size = New System.Drawing.Size(181, 29)
        Me.cmbTipoInmueble.TabIndex = 23
        '
        'lblDireccion
        '
        Me.lblDireccion.AutoSize = True
        Me.lblDireccion.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblDireccion.Location = New System.Drawing.Point(18, 117)
        Me.lblDireccion.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Size = New System.Drawing.Size(78, 20)
        Me.lblDireccion.TabIndex = 24
        Me.lblDireccion.Text = "Dirección:"
        '
        'txtDireccion
        '
        Me.txtDireccion.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtDireccion.Location = New System.Drawing.Point(118, 115)
        Me.txtDireccion.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(301, 29)
        Me.txtDireccion.TabIndex = 25
        '
        'lblPrecio
        '
        Me.lblPrecio.AutoSize = True
        Me.lblPrecio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPrecio.Location = New System.Drawing.Point(17, 153)
        Me.lblPrecio.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(91, 20)
        Me.lblPrecio.TabIndex = 31
        Me.lblPrecio.Text = "Precio (S/.):"
        '
        'txtPrecio
        '
        Me.txtPrecio.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPrecio.Location = New System.Drawing.Point(118, 148)
        Me.txtPrecio.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.Size = New System.Drawing.Size(106, 29)
        Me.txtPrecio.TabIndex = 32
        '
        'grpEstado
        '
        Me.grpEstado.Controls.Add(Me.cmbEstado)
        Me.grpEstado.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpEstado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.grpEstado.Location = New System.Drawing.Point(18, 181)
        Me.grpEstado.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.grpEstado.Name = "grpEstado"
        Me.grpEstado.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.grpEstado.Size = New System.Drawing.Size(210, 42)
        Me.grpEstado.TabIndex = 35
        Me.grpEstado.TabStop = False
        Me.grpEstado.Text = "Estado"
        '
        'cmbEstado
        '
        Me.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEstado.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbEstado.Location = New System.Drawing.Point(8, 16)
        Me.cmbEstado.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmbEstado.Name = "cmbEstado"
        Me.cmbEstado.Size = New System.Drawing.Size(192, 29)
        Me.cmbEstado.TabIndex = 36
        '
        'lblDocLabel
        '
        Me.lblDocLabel.AutoSize = True
        Me.lblDocLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDocLabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblDocLabel.Location = New System.Drawing.Point(26, 255)
        Me.lblDocLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblDocLabel.Name = "lblDocLabel"
        Me.lblDocLabel.Size = New System.Drawing.Size(102, 20)
        Me.lblDocLabel.TabIndex = 40
        Me.lblDocLabel.Text = "Documentos:"
        '
        'lblDocumento
        '
        Me.lblDocumento.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDocumento.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lblDocumento.Location = New System.Drawing.Point(126, 255)
        Me.lblDocumento.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblDocumento.Name = "lblDocumento"
        Me.lblDocumento.Size = New System.Drawing.Size(180, 16)
        Me.lblDocumento.TabIndex = 41
        Me.lblDocumento.Text = "Sin documento adjunto"
        '
        'btnAdjuntar
        '
        Me.btnAdjuntar.BackColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnAdjuntar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdjuntar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdjuntar.ForeColor = System.Drawing.Color.White
        Me.btnAdjuntar.Location = New System.Drawing.Point(312, 255)
        Me.btnAdjuntar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnAdjuntar.Name = "btnAdjuntar"
        Me.btnAdjuntar.Size = New System.Drawing.Size(82, 23)
        Me.btnAdjuntar.TabIndex = 42
        Me.btnAdjuntar.Text = "📎 Adjuntar"
        Me.btnAdjuntar.UseVisualStyleBackColor = False
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatus.Location = New System.Drawing.Point(26, 287)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(375, 16)
        Me.lblStatus.TabIndex = 50
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(26, 313)
        Me.btnGuardar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(98, 28)
        Me.btnGuardar.TabIndex = 60
        Me.btnGuardar.Text = "💾  Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'btnEliminar
        '
        Me.btnEliminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(160, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.btnEliminar.Enabled = False
        Me.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEliminar.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.Location = New System.Drawing.Point(134, 313)
        Me.btnEliminar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(98, 28)
        Me.btnEliminar.TabIndex = 61
        Me.btnEliminar.Text = "🗑  Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = False
        '
        'btnLimpiar
        '
        Me.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLimpiar.ForeColor = System.Drawing.Color.White
        Me.btnLimpiar.Location = New System.Drawing.Point(242, 313)
        Me.btnLimpiar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(98, 28)
        Me.btnLimpiar.TabIndex = 62
        Me.btnLimpiar.Text = "🔄  Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        '
        'lblPrecioSimbolo
        '
        Me.lblPrecioSimbolo.Location = New System.Drawing.Point(0, 0)
        Me.lblPrecioSimbolo.Name = "lblPrecioSimbolo"
        Me.lblPrecioSimbolo.Size = New System.Drawing.Size(100, 23)
        Me.lblPrecioSimbolo.TabIndex = 0
        '
        'Inmueble
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(510, 398)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.MaximizeBox = False
        Me.Name = "Inmueble"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Inmuebles"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBody.ResumeLayout(False)
        Me.pnlBody.PerformLayout()
        Me.grpEstado.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTotalMejoras As Label
    Friend WithEvents btnMejora As Button
End Class
