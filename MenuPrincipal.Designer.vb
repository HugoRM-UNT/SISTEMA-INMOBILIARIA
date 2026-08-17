<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MenuPrincipal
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    Friend WithEvents panel1 As System.Windows.Forms.Panel
    Friend WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents btnAdmin As System.Windows.Forms.Button
    Friend WithEvents btnLegal As System.Windows.Forms.Button
    Friend WithEvents btnOperaciones As System.Windows.Forms.Button
    Friend WithEvents btnPersonas As System.Windows.Forms.Button
    Friend WithEvents pictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnInmuebles As System.Windows.Forms.Button

    'NOTA: el Diseñador requiere el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.btnInmuebles = New System.Windows.Forms.Button()
        Me.label1 = New System.Windows.Forms.Label()
        Me.btnAdmin = New System.Windows.Forms.Button()
        Me.btnLegal = New System.Windows.Forms.Button()
        Me.btnOperaciones = New System.Windows.Forms.Button()
        Me.btnPersonas = New System.Windows.Forms.Button()
        Me.pictureBox1 = New System.Windows.Forms.PictureBox()
        Me.panel1.SuspendLayout()
        CType(Me.pictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panel1
        '
        Me.panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.panel1.Controls.Add(Me.btnInmuebles)
        Me.panel1.Controls.Add(Me.label1)
        Me.panel1.Controls.Add(Me.btnAdmin)
        Me.panel1.Controls.Add(Me.btnLegal)
        Me.panel1.Controls.Add(Me.btnOperaciones)
        Me.panel1.Controls.Add(Me.btnPersonas)
        Me.panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.panel1.Location = New System.Drawing.Point(0, 0)
        Me.panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(333, 443)
        Me.panel1.TabIndex = 0
        '
        'btnInmuebles
        '
        Me.btnInmuebles.FlatAppearance.BorderSize = 0
        Me.btnInmuebles.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInmuebles.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnInmuebles.ForeColor = System.Drawing.Color.White
        Me.btnInmuebles.Location = New System.Drawing.Point(0, 172)
        Me.btnInmuebles.Margin = New System.Windows.Forms.Padding(4)
        Me.btnInmuebles.Name = "btnInmuebles"
        Me.btnInmuebles.Size = New System.Drawing.Size(333, 62)
        Me.btnInmuebles.TabIndex = 5
        Me.btnInmuebles.Text = "🏠 Gestión de Inmuebles"
        Me.btnInmuebles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnInmuebles.UseVisualStyleBackColor = True
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.ForeColor = System.Drawing.Color.White
        Me.label1.Location = New System.Drawing.Point(66, 23)
        Me.label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(192, 41)
        Me.label1.TabIndex = 4
        Me.label1.Text = "DON PEDRO"
        '
        'btnAdmin
        '
        Me.btnAdmin.FlatAppearance.BorderSize = 0
        Me.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdmin.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdmin.ForeColor = System.Drawing.Color.White
        Me.btnAdmin.Location = New System.Drawing.Point(0, 380)
        Me.btnAdmin.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAdmin.Name = "btnAdmin"
        Me.btnAdmin.Size = New System.Drawing.Size(333, 62)
        Me.btnAdmin.TabIndex = 3
        Me.btnAdmin.Text = "📊  Administración y Reportes"
        Me.btnAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAdmin.UseVisualStyleBackColor = True
        '
        'btnLegal
        '
        Me.btnLegal.FlatAppearance.BorderSize = 0
        Me.btnLegal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLegal.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLegal.ForeColor = System.Drawing.Color.White
        Me.btnLegal.Location = New System.Drawing.Point(0, 311)
        Me.btnLegal.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLegal.Name = "btnLegal"
        Me.btnLegal.Size = New System.Drawing.Size(333, 62)
        Me.btnLegal.TabIndex = 2
        Me.btnLegal.Text = "⚖️  Gestión Legal"
        Me.btnLegal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLegal.UseVisualStyleBackColor = True
        '
        'btnOperaciones
        '
        Me.btnOperaciones.FlatAppearance.BorderSize = 0
        Me.btnOperaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOperaciones.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOperaciones.ForeColor = System.Drawing.Color.White
        Me.btnOperaciones.Location = New System.Drawing.Point(0, 242)
        Me.btnOperaciones.Margin = New System.Windows.Forms.Padding(4)
        Me.btnOperaciones.Name = "btnOperaciones"
        Me.btnOperaciones.Size = New System.Drawing.Size(333, 62)
        Me.btnOperaciones.TabIndex = 1
        Me.btnOperaciones.Text = "💼  Registro de Operaciones"
        Me.btnOperaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnOperaciones.UseVisualStyleBackColor = True
        '
        'btnPersonas
        '
        Me.btnPersonas.FlatAppearance.BorderSize = 0
        Me.btnPersonas.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPersonas.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPersonas.ForeColor = System.Drawing.Color.White
        Me.btnPersonas.Location = New System.Drawing.Point(0, 102)
        Me.btnPersonas.Margin = New System.Windows.Forms.Padding(4)
        Me.btnPersonas.Name = "btnPersonas"
        Me.btnPersonas.Size = New System.Drawing.Size(333, 62)
        Me.btnPersonas.TabIndex = 0
        Me.btnPersonas.Text = "👤  Gestión de Personas"
        Me.btnPersonas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPersonas.UseVisualStyleBackColor = True
        '
        'pictureBox1
        '
        Me.pictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pictureBox1.Image = Global.BD_INMOBILIARIA_DON_PEDRO_5NF.My.Resources.Resources.dp2
        Me.pictureBox1.Location = New System.Drawing.Point(333, 0)
        Me.pictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New System.Drawing.Size(723, 443)
        Me.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pictureBox1.TabIndex = 1
        Me.pictureBox1.TabStop = False
        '
        'MenuPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1056, 443)
        Me.Controls.Add(Me.pictureBox1)
        Me.Controls.Add(Me.panel1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "MenuPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Sistema Central"
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        CType(Me.pictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
