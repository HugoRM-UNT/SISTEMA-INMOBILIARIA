<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GestionLegal
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnGuardar As System.Windows.Forms.Button
    Friend WithEvents txtObservacion As System.Windows.Forms.TextBox
    Friend WithEvents label2 As System.Windows.Forms.Label
    Friend WithEvents sepLine2 As System.Windows.Forms.Label
    Friend WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents sepLine1 As System.Windows.Forms.Label
    Friend WithEvents chkRegistro As System.Windows.Forms.CheckBox
    Friend WithEvents grpTipo As System.Windows.Forms.GroupBox
    Friend WithEvents rbAprobado As System.Windows.Forms.RadioButton
    Friend WithEvents rbRechazado As System.Windows.Forms.RadioButton
    Friend WithEvents chkLicencia As System.Windows.Forms.CheckBox
    Friend WithEvents chkDocumentos As System.Windows.Forms.CheckBox
    Friend WithEvents cmbInmueble As System.Windows.Forms.ComboBox
    Friend WithEvents lblBuscar As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.btnGuardar = New System.Windows.Forms.Button()
        Me.txtObservacion = New System.Windows.Forms.TextBox()
        Me.label2 = New System.Windows.Forms.Label()
        Me.sepLine2 = New System.Windows.Forms.Label()
        Me.label1 = New System.Windows.Forms.Label()
        Me.sepLine1 = New System.Windows.Forms.Label()
        Me.chkRegistro = New System.Windows.Forms.CheckBox()
        Me.grpTipo = New System.Windows.Forms.GroupBox()
        Me.rbAprobado = New System.Windows.Forms.RadioButton()
        Me.rbRechazado = New System.Windows.Forms.RadioButton()
        Me.chkLicencia = New System.Windows.Forms.CheckBox()
        Me.chkDocumentos = New System.Windows.Forms.CheckBox()
        Me.cmbInmueble = New System.Windows.Forms.ComboBox()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.panel1.SuspendLayout()
        Me.grpTipo.SuspendLayout()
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
        Me.lblTitle.Size = New System.Drawing.Size(317, 56)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "GESTIÓN LEGAL Y VALIDACIÓN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'panel1
        '
        Me.panel1.Controls.Add(Me.btnGuardar)
        Me.panel1.Controls.Add(Me.txtObservacion)
        Me.panel1.Controls.Add(Me.label2)
        Me.panel1.Controls.Add(Me.sepLine2)
        Me.panel1.Controls.Add(Me.label1)
        Me.panel1.Controls.Add(Me.sepLine1)
        Me.panel1.Controls.Add(Me.chkRegistro)
        Me.panel1.Controls.Add(Me.grpTipo)
        Me.panel1.Controls.Add(Me.chkLicencia)
        Me.panel1.Controls.Add(Me.chkDocumentos)
        Me.panel1.Controls.Add(Me.cmbInmueble)
        Me.panel1.Controls.Add(Me.lblBuscar)
        Me.panel1.Location = New System.Drawing.Point(5, 59)
        Me.panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(312, 453)
        Me.panel1.TabIndex = 2
        '
        'btnGuardar
        '
        Me.btnGuardar.BackColor = System.Drawing.Color.ForestGreen
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardar.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold)
        Me.btnGuardar.ForeColor = System.Drawing.Color.White
        Me.btnGuardar.Location = New System.Drawing.Point(98, 413)
        Me.btnGuardar.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New System.Drawing.Size(114, 32)
        Me.btnGuardar.TabIndex = 15
        Me.btnGuardar.Text = "💾 Guardar Dictamen"
        Me.btnGuardar.UseVisualStyleBackColor = False
        '
        'txtObservacion
        '
        Me.txtObservacion.Location = New System.Drawing.Point(10, 226)
        Me.txtObservacion.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.txtObservacion.Multiline = True
        Me.txtObservacion.Name = "txtObservacion"
        Me.txtObservacion.Size = New System.Drawing.Size(290, 171)
        Me.txtObservacion.TabIndex = 14
        '
        'label2
        '
        Me.label2.AutoSize = True
        Me.label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.label2.Location = New System.Drawing.Point(7, 199)
        Me.label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(229, 20)
        Me.label2.TabIndex = 13
        Me.label2.Text = "Observaciones y Notas Legales:"
        '
        'sepLine2
        '
        Me.sepLine2.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.sepLine2.Location = New System.Drawing.Point(7, 132)
        Me.sepLine2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sepLine2.Name = "sepLine2"
        Me.sepLine2.Size = New System.Drawing.Size(525, 1)
        Me.sepLine2.TabIndex = 12
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.label1.Location = New System.Drawing.Point(7, 68)
        Me.label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(194, 20)
        Me.label1.TabIndex = 8
        Me.label1.Text = "Documentación Requerida"
        '
        'sepLine1
        '
        Me.sepLine1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.sepLine1.Location = New System.Drawing.Point(7, 55)
        Me.sepLine1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sepLine1.Name = "sepLine1"
        Me.sepLine1.Size = New System.Drawing.Size(525, 1)
        Me.sepLine1.TabIndex = 7
        '
        'chkRegistro
        '
        Me.chkRegistro.AutoSize = True
        Me.chkRegistro.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkRegistro.ForeColor = System.Drawing.Color.Black
        Me.chkRegistro.Location = New System.Drawing.Point(192, 99)
        Me.chkRegistro.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkRegistro.Name = "chkRegistro"
        Me.chkRegistro.Size = New System.Drawing.Size(86, 24)
        Me.chkRegistro.TabIndex = 2
        Me.chkRegistro.Text = "Registro"
        Me.chkRegistro.UseVisualStyleBackColor = True
        '
        'grpTipo
        '
        Me.grpTipo.Controls.Add(Me.rbAprobado)
        Me.grpTipo.Controls.Add(Me.rbRechazado)
        Me.grpTipo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpTipo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.grpTipo.Location = New System.Drawing.Point(10, 144)
        Me.grpTipo.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.grpTipo.Name = "grpTipo"
        Me.grpTipo.Padding = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.grpTipo.Size = New System.Drawing.Size(239, 44)
        Me.grpTipo.TabIndex = 6
        Me.grpTipo.TabStop = False
        Me.grpTipo.Text = "Estado Legal"
        '
        'rbAprobado
        '
        Me.rbAprobado.AutoSize = True
        Me.rbAprobado.Checked = True
        Me.rbAprobado.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rbAprobado.ForeColor = System.Drawing.Color.ForestGreen
        Me.rbAprobado.Location = New System.Drawing.Point(14, 20)
        Me.rbAprobado.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbAprobado.Name = "rbAprobado"
        Me.rbAprobado.Size = New System.Drawing.Size(100, 25)
        Me.rbAprobado.TabIndex = 0
        Me.rbAprobado.TabStop = True
        Me.rbAprobado.Text = "Aprobado"
        '
        'rbRechazado
        '
        Me.rbRechazado.AutoSize = True
        Me.rbRechazado.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rbRechazado.ForeColor = System.Drawing.Color.DarkRed
        Me.rbRechazado.Location = New System.Drawing.Point(135, 20)
        Me.rbRechazado.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.rbRechazado.Name = "rbRechazado"
        Me.rbRechazado.Size = New System.Drawing.Size(106, 25)
        Me.rbRechazado.TabIndex = 1
        Me.rbRechazado.Text = "Rechazado"
        '
        'chkLicencia
        '
        Me.chkLicencia.AutoSize = True
        Me.chkLicencia.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkLicencia.ForeColor = System.Drawing.Color.Black
        Me.chkLicencia.Location = New System.Drawing.Point(117, 99)
        Me.chkLicencia.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkLicencia.Name = "chkLicencia"
        Me.chkLicencia.Size = New System.Drawing.Size(84, 24)
        Me.chkLicencia.TabIndex = 1
        Me.chkLicencia.Text = "Licencia"
        Me.chkLicencia.UseVisualStyleBackColor = True
        '
        'chkDocumentos
        '
        Me.chkDocumentos.AutoSize = True
        Me.chkDocumentos.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkDocumentos.ForeColor = System.Drawing.Color.Black
        Me.chkDocumentos.Location = New System.Drawing.Point(10, 99)
        Me.chkDocumentos.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chkDocumentos.Name = "chkDocumentos"
        Me.chkDocumentos.Size = New System.Drawing.Size(115, 24)
        Me.chkDocumentos.TabIndex = 0
        Me.chkDocumentos.Text = "Documentos"
        Me.chkDocumentos.UseVisualStyleBackColor = True
        '
        'cmbInmueble
        '
        Me.cmbInmueble.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbInmueble.FormattingEnabled = True
        Me.cmbInmueble.Location = New System.Drawing.Point(145, 22)
        Me.cmbInmueble.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.cmbInmueble.Name = "cmbInmueble"
        Me.cmbInmueble.Size = New System.Drawing.Size(121, 21)
        Me.cmbInmueble.TabIndex = 2
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(7, 23)
        Me.lblBuscar.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(147, 20)
        Me.lblBuscar.TabIndex = 1
        Me.lblBuscar.Text = "Inmueble a Evaluar:"
        '
        'GestionLegal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(317, 516)
        Me.Controls.Add(Me.panel1)
        Me.Controls.Add(Me.lblTitle)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "GestionLegal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Gestión Legal"
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        Me.grpTipo.ResumeLayout(False)
        Me.grpTipo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
