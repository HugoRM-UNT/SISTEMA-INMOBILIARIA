<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Persona
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlBody As System.Windows.Forms.Panel
    Friend WithEvents lblBuscar As System.Windows.Forms.Label
    Friend WithEvents txtBuscarDni As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents sepLine As System.Windows.Forms.Label
    Friend WithEvents lblCodPersona As System.Windows.Forms.Label
    Friend WithEvents txtCodPersona As System.Windows.Forms.TextBox
    Friend WithEvents lblNombres As System.Windows.Forms.Label
    Friend WithEvents txtNombres As System.Windows.Forms.TextBox
    Friend WithEvents lblDireccion As System.Windows.Forms.Label
    Friend WithEvents txtDireccion As System.Windows.Forms.TextBox
    Friend WithEvents lblFirma As System.Windows.Forms.Label
    Friend WithEvents txtFirma As System.Windows.Forms.TextBox
    Friend WithEvents lblTipoPersona As System.Windows.Forms.Label
    Friend WithEvents cmbTipoPersona As System.Windows.Forms.ComboBox
    Friend WithEvents grpTipo As System.Windows.Forms.GroupBox
    Friend WithEvents chkCliente As System.Windows.Forms.CheckBox
    Friend WithEvents chkPropietario As System.Windows.Forms.CheckBox
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents btnEliminar As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnEliminar = New System.Windows.Forms.Button()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.grpTipo = New System.Windows.Forms.GroupBox()
        Me.chkPropietario = New System.Windows.Forms.CheckBox()
        Me.chkCliente = New System.Windows.Forms.CheckBox()
        Me.cmbTipoPersona = New System.Windows.Forms.ComboBox()
        Me.lblTipoPersona = New System.Windows.Forms.Label()
        Me.txtFirma = New System.Windows.Forms.TextBox()
        Me.lblFirma = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.lblDireccion = New System.Windows.Forms.Label()
        Me.txtNombres = New System.Windows.Forms.TextBox()
        Me.lblNombres = New System.Windows.Forms.Label()
        Me.txtCodPersona = New System.Windows.Forms.TextBox()
        Me.lblCodPersona = New System.Windows.Forms.Label()
        Me.sepLine = New System.Windows.Forms.Label()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.txtBuscarDni = New System.Windows.Forms.TextBox()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.grpTipo.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(30, Byte), CType(60, Byte), CType(100, Byte))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(620, 56)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(620, 56)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "GESTIÓN DE PERSONAS"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        AddHandler Me.lblTitle.Click, AddressOf Me.lblTitle_Click
        '
        'pnlBody
        '
        Me.pnlBody.AutoScroll = True
        Me.pnlBody.BackColor = System.Drawing.Color.FromArgb(CType(245, Byte), CType(247, Byte), CType(250, Byte))
        Me.pnlBody.Controls.Add(Me.lblStatus)
        Me.pnlBody.Controls.Add(Me.btnEliminar)
        Me.pnlBody.Controls.Add(Me.btnGuardar)
        Me.pnlBody.Controls.Add(Me.grpTipo)
        Me.pnlBody.Controls.Add(Me.cmbTipoPersona)
        Me.pnlBody.Controls.Add(Me.lblTipoPersona)
        Me.pnlBody.Controls.Add(Me.txtFirma)
        Me.pnlBody.Controls.Add(Me.lblFirma)
        Me.pnlBody.Controls.Add(Me.txtDireccion)
        Me.pnlBody.Controls.Add(Me.lblDireccion)
        Me.pnlBody.Controls.Add(Me.txtNombres)
        Me.pnlBody.Controls.Add(Me.lblNombres)
        Me.pnlBody.Controls.Add(Me.txtCodPersona)
        Me.pnlBody.Controls.Add(Me.lblCodPersona)
        Me.pnlBody.Controls.Add(Me.sepLine)
        Me.pnlBody.Controls.Add(Me.btnLimpiar)
        Me.pnlBody.Controls.Add(Me.btnBuscar)
        Me.pnlBody.Controls.Add(Me.txtBuscarDni)
        Me.pnlBody.Controls.Add(Me.lblBuscar)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 56)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Size = New System.Drawing.Size(620, 434)
        Me.pnlBody.TabIndex = 1
        AddHandler Me.pnlBody.Paint, AddressOf Me.pnlBody_Paint
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(80, Byte), CType(130, Byte), CType(80, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(28, 396)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(0, 15)
        Me.lblStatus.TabIndex = 18
        '
        'btnEliminar
        '
        Me.btnEliminar.BackColor = System.Drawing.Color.FromArgb(CType(192, Byte), CType(57, Byte), CType(43, Byte))
        Me.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnEliminar.Enabled = False
        Me.btnEliminar.FlatAppearance.BorderSize = 0
        Me.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEliminar.ForeColor = System.Drawing.Color.White
        Me.btnEliminar.Location = New System.Drawing.Point(173, 348)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New System.Drawing.Size(130, 36)
        Me.btnEliminar.TabIndex = 17
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.UseVisualStyleBackColor = False
        AddHandler Me.btnEliminar.Click, AddressOf Me.btnEliminar_Click
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.FromArgb(CType(34, Byte), CType(139, Byte), CType(80, Byte))
        Me.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(28, 348)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(130, 36)
        Me.btnGuardar.TabIndex = 16
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.UseVisualStyleBackColor = False
        AddHandler Me.btnGuardar.Click, AddressOf Me.btnGuardar_Click
        '
        'grpTipo
        '
        Me.grpTipo.BackColor = System.Drawing.Color.FromArgb(CType(235, Byte), CType(240, Byte), CType(248, Byte))
        Me.grpTipo.Controls.Add(Me.chkPropietario)
        Me.grpTipo.Controls.Add(Me.chkCliente)
        Me.grpTipo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpTipo.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.grpTipo.Location = New System.Drawing.Point(28, 268)
        Me.grpTipo.Name = "grpTipo"
        Me.grpTipo.Size = New System.Drawing.Size(520, 62)
        Me.grpTipo.TabIndex = 15
        Me.grpTipo.TabStop = False
        Me.grpTipo.Text = "Registrar como:"
        '
        'chkPropietario
        '
        Me.chkPropietario.AutoSize = True
        Me.chkPropietario.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkPropietario.ForeColor = System.Drawing.Color.FromArgb(CType(30, Byte), CType(100, Byte), CType(180, Byte))
        Me.chkPropietario.Location = New System.Drawing.Point(180, 26)
        Me.chkPropietario.Name = "chkPropietario"
        Me.chkPropietario.Size = New System.Drawing.Size(95, 23)
        Me.chkPropietario.TabIndex = 1
        Me.chkPropietario.Text = "Propietario"
        Me.chkPropietario.UseVisualStyleBackColor = True
        '
        'chkCliente
        '
        Me.chkCliente.AutoSize = True
        Me.chkCliente.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkCliente.ForeColor = System.Drawing.Color.FromArgb(CType(30, Byte), CType(100, Byte), CType(180, Byte))
        Me.chkCliente.Location = New System.Drawing.Point(20, 26)
        Me.chkCliente.Name = "chkCliente"
        Me.chkCliente.Size = New System.Drawing.Size(70, 23)
        Me.chkCliente.TabIndex = 0
        Me.chkCliente.Text = "Cliente"
        Me.chkCliente.UseVisualStyleBackColor = True
        '
        'cmbTipoPersona
        '
        Me.cmbTipoPersona.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTipoPersona.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbTipoPersona.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbTipoPersona.FormattingEnabled = True
        Me.cmbTipoPersona.Location = New System.Drawing.Point(196, 224)
        Me.cmbTipoPersona.Name = "cmbTipoPersona"
        Me.cmbTipoPersona.Size = New System.Drawing.Size(200, 25)
        Me.cmbTipoPersona.TabIndex = 14
        '
        'lblTipoPersona
        '
        Me.lblTipoPersona.AutoSize = True
        Me.lblTipoPersona.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTipoPersona.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblTipoPersona.Location = New System.Drawing.Point(28, 228)
        Me.lblTipoPersona.Name = "lblTipoPersona"
        Me.lblTipoPersona.Size = New System.Drawing.Size(81, 15)
        Me.lblTipoPersona.TabIndex = 13
        Me.lblTipoPersona.Text = "Tipo Persona:"
        '
        'txtFirma
        '
        Me.txtFirma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFirma.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtFirma.Location = New System.Drawing.Point(196, 186)
        Me.txtFirma.MaxLength = 150
        Me.txtFirma.Name = "txtFirma"
        Me.txtFirma.Size = New System.Drawing.Size(320, 25)
        Me.txtFirma.TabIndex = 12
        '
        'lblFirma
        '
        Me.lblFirma.AutoSize = True
        Me.lblFirma.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFirma.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblFirma.Location = New System.Drawing.Point(28, 190)
        Me.lblFirma.Name = "lblFirma"
        Me.lblFirma.Size = New System.Drawing.Size(74, 15)
        Me.lblFirma.TabIndex = 11
        Me.lblFirma.Text = "Firma / Ref.:"
        '
        'txtDireccion
        '
        Me.txtDireccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDireccion.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDireccion.Location = New System.Drawing.Point(196, 148)
        Me.txtDireccion.MaxLength = 200
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(320, 25)
        Me.txtDireccion.TabIndex = 10
        '
        'lblDireccion
        '
        Me.lblDireccion.AutoSize = True
        Me.lblDireccion.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblDireccion.Location = New System.Drawing.Point(28, 152)
        Me.lblDireccion.Name = "lblDireccion"
        Me.lblDireccion.Size = New System.Drawing.Size(63, 15)
        Me.lblDireccion.TabIndex = 9
        Me.lblDireccion.Text = "Dirección:"
        '
        'txtNombres
        '
        Me.txtNombres.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNombres.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNombres.Location = New System.Drawing.Point(196, 110)
        Me.txtNombres.MaxLength = 300
        Me.txtNombres.Name = "txtNombres"
        Me.txtNombres.Size = New System.Drawing.Size(320, 25)
        Me.txtNombres.TabIndex = 8
        '
        'lblNombres
        '
        Me.lblNombres.AutoSize = True
        Me.lblNombres.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombres.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblNombres.Location = New System.Drawing.Point(28, 114)
        Me.lblNombres.Name = "lblNombres"
        Me.lblNombres.Size = New System.Drawing.Size(112, 15)
        Me.lblNombres.TabIndex = 7
        Me.lblNombres.Text = "Nombre completo:"
        '
        'txtCodPersona
        '
        Me.txtCodPersona.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodPersona.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCodPersona.Location = New System.Drawing.Point(196, 72)
        Me.txtCodPersona.MaxLength = 20
        Me.txtCodPersona.Name = "txtCodPersona"
        Me.txtCodPersona.Size = New System.Drawing.Size(320, 25)
        Me.txtCodPersona.TabIndex = 6
        '
        'lblCodPersona
        '
        Me.lblCodPersona.AutoSize = True
        Me.lblCodPersona.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCodPersona.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblCodPersona.Location = New System.Drawing.Point(28, 76)
        Me.lblCodPersona.Name = "lblCodPersona"
        Me.lblCodPersona.Size = New System.Drawing.Size(81, 15)
        Me.lblCodPersona.TabIndex = 5
        Me.lblCodPersona.Text = "Cód. Persona:"
        '
        'sepLine
        '
        Me.sepLine.BackColor = System.Drawing.Color.FromArgb(CType(200, Byte), CType(210, Byte), CType(225, Byte))
        Me.sepLine.Location = New System.Drawing.Point(28, 58)
        Me.sepLine.Name = "sepLine"
        Me.sepLine.Size = New System.Drawing.Size(560, 1)
        Me.sepLine.TabIndex = 4
        '
        'btnLimpiar
        '
        Me.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(220, Byte), CType(225, Byte), CType(232, Byte))
        Me.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLimpiar.FlatAppearance.BorderSize = 0
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(CType(80, Byte), CType(80, Byte), CType(80, Byte))
        Me.btnLimpiar.Location = New System.Drawing.Point(462, 18)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(80, 28)
        Me.btnLimpiar.TabIndex = 3
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        AddHandler Me.btnLimpiar.Click, AddressOf Me.btnLimpiar_Click
        '
        'btnBuscar
        '
        Me.btnBuscar.BackColor = System.Drawing.Color.FromArgb(CType(30, Byte), CType(120, Byte), CType(200, Byte))
        Me.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBuscar.FlatAppearance.BorderSize = 0
        Me.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscar.ForeColor = System.Drawing.Color.White
        Me.btnBuscar.Location = New System.Drawing.Point(364, 18)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(90, 28)
        Me.btnBuscar.TabIndex = 2
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = False
        AddHandler Me.btnBuscar.Click, AddressOf Me.btnBuscar_Click
        '
        'txtBuscarDni
        '
        Me.txtBuscarDni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarDni.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtBuscarDni.Location = New System.Drawing.Point(196, 19)
        Me.txtBuscarDni.MaxLength = 20
        Me.txtBuscarDni.Name = "txtBuscarDni"
        Me.txtBuscarDni.Size = New System.Drawing.Size(160, 25)
        Me.txtBuscarDni.TabIndex = 1
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(60, Byte), CType(80, Byte), CType(110, Byte))
        Me.lblBuscar.Location = New System.Drawing.Point(28, 22)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(143, 15)
        Me.lblBuscar.TabIndex = 0
        Me.lblBuscar.Text = "Buscar por Cód. Persona:"
        '
        'Persona
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(620, 490)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Persona"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Personas"
        AddHandler Me.Load, AddressOf Me.Form1_Load
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBody.ResumeLayout(False)
        Me.pnlBody.PerformLayout()
        Me.grpTipo.ResumeLayout(False)
        Me.grpTipo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
