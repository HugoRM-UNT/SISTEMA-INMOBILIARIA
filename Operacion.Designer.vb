<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Operacion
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

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents pnlBody As System.Windows.Forms.Panel
    Friend WithEvents lblBuscar As System.Windows.Forms.Label
    Friend WithEvents txtBuscarNro As System.Windows.Forms.TextBox
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents sepLine1 As System.Windows.Forms.Label
    Friend WithEvents grpTipo As System.Windows.Forms.GroupBox
    Friend WithEvents rdoVenta As System.Windows.Forms.RadioButton
    Friend WithEvents rdoAlquiler As System.Windows.Forms.RadioButton
    Friend WithEvents rdoAnticresis As System.Windows.Forms.RadioButton
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents cmbCliente As System.Windows.Forms.ComboBox
    Friend WithEvents lblInmueble As System.Windows.Forms.Label
    Friend WithEvents cmbInmueble As System.Windows.Forms.ComboBox
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents sepLine2 As System.Windows.Forms.Label
    Friend WithEvents pnlVenta As System.Windows.Forms.Panel
    Friend WithEvents lblPrecio As System.Windows.Forms.Label
    Friend WithEvents txtPrecio As System.Windows.Forms.TextBox
    Friend WithEvents lblFormaPago As System.Windows.Forms.Label
    Friend WithEvents rdoContado As System.Windows.Forms.RadioButton
    Friend WithEvents rdoCredito As System.Windows.Forms.RadioButton
    Friend WithEvents lblBanco As System.Windows.Forms.Label
    Friend WithEvents cmbBanco As System.Windows.Forms.ComboBox
    Friend WithEvents lblPlazo As System.Windows.Forms.Label
    Friend WithEvents txtPlazo As System.Windows.Forms.TextBox
    Friend WithEvents pnlAlquiler As System.Windows.Forms.Panel
    Friend WithEvents lblGarantia As System.Windows.Forms.Label
    Friend WithEvents txtGarantia As System.Windows.Forms.TextBox
    Friend WithEvents lblMensualidad As System.Windows.Forms.Label
    Friend WithEvents txtMensualidad As System.Windows.Forms.TextBox
    Friend WithEvents lblServicios As System.Windows.Forms.Label
    Friend WithEvents dgvServicios As System.Windows.Forms.DataGridView
    Friend WithEvents lblFechaInicio As System.Windows.Forms.Label
    Friend WithEvents dtpFechaInicio As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFechaFin As System.Windows.Forms.Label
    Friend WithEvents dtpFechaFin As System.Windows.Forms.DateTimePicker
    Friend WithEvents pnlAnticresis As System.Windows.Forms.Panel
    Friend WithEvents lblValorInmuebleAnt As System.Windows.Forms.Label
    Friend WithEvents txtValorInmuebleAnt As System.Windows.Forms.TextBox
    Friend WithEvents lblGarantiaAnt As System.Windows.Forms.Label
    Friend WithEvents txtGarantiaAnt As System.Windows.Forms.TextBox
    Friend WithEvents lblFechaInicioAnt As System.Windows.Forms.Label
    Friend WithEvents dtpFechaInicioAnt As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFechaFinAnt As System.Windows.Forms.Label
    Friend WithEvents dtpFechaFinAnt As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblVigenciaAnt As System.Windows.Forms.Label
    Friend WithEvents txtVigenciaAnt As System.Windows.Forms.TextBox
    Friend WithEvents btnGenerar As System.Windows.Forms.Button
    Friend WithEvents btnLimpiar As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlBody = New System.Windows.Forms.Panel()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.txtBuscarNro = New System.Windows.Forms.TextBox()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.sepLine1 = New System.Windows.Forms.Label()
        Me.grpTipo = New System.Windows.Forms.GroupBox()
        Me.rdoVenta = New System.Windows.Forms.RadioButton()
        Me.rdoAlquiler = New System.Windows.Forms.RadioButton()
        Me.rdoAnticresis = New System.Windows.Forms.RadioButton()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.cmbCliente = New System.Windows.Forms.ComboBox()
        Me.lblInmueble = New System.Windows.Forms.Label()
        Me.cmbInmueble = New System.Windows.Forms.ComboBox()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
        Me.sepLine2 = New System.Windows.Forms.Label()
        Me.pnlAnticresis = New System.Windows.Forms.Panel()
        Me.btnFinalizarAnticresis = New System.Windows.Forms.Button()
        Me.lblValorInmuebleAnt = New System.Windows.Forms.Label()
        Me.txtValorInmuebleAnt = New System.Windows.Forms.TextBox()
        Me.lblGarantiaAnt = New System.Windows.Forms.Label()
        Me.txtGarantiaAnt = New System.Windows.Forms.TextBox()
        Me.lblFechaInicioAnt = New System.Windows.Forms.Label()
        Me.dtpFechaInicioAnt = New System.Windows.Forms.DateTimePicker()
        Me.lblFechaFinAnt = New System.Windows.Forms.Label()
        Me.dtpFechaFinAnt = New System.Windows.Forms.DateTimePicker()
        Me.lblVigenciaAnt = New System.Windows.Forms.Label()
        Me.txtVigenciaAnt = New System.Windows.Forms.TextBox()
        Me.btnGenerar = New System.Windows.Forms.Button()
        Me.btnLimpiar = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.pnlVenta = New System.Windows.Forms.Panel()
        Me.lblPrecio = New System.Windows.Forms.Label()
        Me.txtPrecio = New System.Windows.Forms.TextBox()
        Me.lblFormaPago = New System.Windows.Forms.Label()
        Me.rdoContado = New System.Windows.Forms.RadioButton()
        Me.rdoCredito = New System.Windows.Forms.RadioButton()
        Me.lblBanco = New System.Windows.Forms.Label()
        Me.cmbBanco = New System.Windows.Forms.ComboBox()
        Me.lblPlazo = New System.Windows.Forms.Label()
        Me.txtPlazo = New System.Windows.Forms.TextBox()
        Me.pnlAlquiler = New System.Windows.Forms.Panel()
        Me.lblGarantia = New System.Windows.Forms.Label()
        Me.txtGarantia = New System.Windows.Forms.TextBox()
        Me.lblMensualidad = New System.Windows.Forms.Label()
        Me.txtMensualidad = New System.Windows.Forms.TextBox()
        Me.lblServicios = New System.Windows.Forms.Label()
        Me.dgvServicios = New System.Windows.Forms.DataGridView()
        Me.lblFechaInicio = New System.Windows.Forms.Label()
        Me.dtpFechaInicio = New System.Windows.Forms.DateTimePicker()
        Me.lblFechaFin = New System.Windows.Forms.Label()
        Me.dtpFechaFin = New System.Windows.Forms.DateTimePicker()
        Me.lblDatosCliente = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBody.SuspendLayout()
        Me.grpTipo.SuspendLayout()
        Me.pnlAnticresis.SuspendLayout()
        Me.pnlVenta.SuspendLayout()
        Me.pnlAlquiler.SuspendLayout()
        CType(Me.dgvServicios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(600, 49)
        Me.pnlHeader.TabIndex = 0
        '
        'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(600, 49)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "  Registro de Operaciones"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlBody
        '
        Me.pnlBody.AutoScroll = True
        Me.pnlBody.Controls.Add(Me.lblDatosCliente)
        Me.pnlBody.Controls.Add(Me.lblBuscar)
        Me.pnlBody.Controls.Add(Me.txtBuscarNro)
        Me.pnlBody.Controls.Add(Me.btnBuscar)
        Me.pnlBody.Controls.Add(Me.sepLine1)
        Me.pnlBody.Controls.Add(Me.grpTipo)
        Me.pnlBody.Controls.Add(Me.lblCliente)
        Me.pnlBody.Controls.Add(Me.cmbCliente)
        Me.pnlBody.Controls.Add(Me.lblInmueble)
        Me.pnlBody.Controls.Add(Me.cmbInmueble)
        Me.pnlBody.Controls.Add(Me.lblFecha)
        Me.pnlBody.Controls.Add(Me.dtpFecha)
        Me.pnlBody.Controls.Add(Me.sepLine2)
        Me.pnlBody.Controls.Add(Me.pnlAnticresis)
        Me.pnlBody.Controls.Add(Me.btnGenerar)
        Me.pnlBody.Controls.Add(Me.btnLimpiar)
        Me.pnlBody.Controls.Add(Me.lblStatus)
        Me.pnlBody.Controls.Add(Me.pnlVenta)
        Me.pnlBody.Controls.Add(Me.pnlAlquiler)
        Me.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBody.Location = New System.Drawing.Point(0, 49)
        Me.pnlBody.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlBody.Name = "pnlBody"
        Me.pnlBody.Size = New System.Drawing.Size(600, 454)
        Me.pnlBody.TabIndex = 1
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblBuscar.Location = New System.Drawing.Point(15, 15)
        Me.lblBuscar.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(183, 20)
        Me.lblBuscar.TabIndex = 2
        Me.lblBuscar.Text = "Buscar por N° operación:"
        '
        'txtBuscarNro
        '
        Me.txtBuscarNro.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtBuscarNro.Location = New System.Drawing.Point(171, 13)
        Me.txtBuscarNro.Margin = New System.Windows.Forms.Padding(2)
        Me.txtBuscarNro.Name = "txtBuscarNro"
        Me.txtBuscarNro.Size = New System.Drawing.Size(91, 29)
        Me.txtBuscarNro.TabIndex = 3
        '
        'btnBuscar
        '
        Me.btnBuscar.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscar.ForeColor = System.Drawing.Color.White
        Me.btnBuscar.Location = New System.Drawing.Point(271, 11)
        Me.btnBuscar.Margin = New System.Windows.Forms.Padding(2)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New System.Drawing.Size(60, 24)
        Me.btnBuscar.TabIndex = 4
        Me.btnBuscar.Text = "🔍 Buscar"
        Me.btnBuscar.UseVisualStyleBackColor = False
        '
        'sepLine1
        '
        Me.sepLine1.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.sepLine1.Location = New System.Drawing.Point(15, 44)
        Me.sepLine1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sepLine1.Name = "sepLine1"
        Me.sepLine1.Size = New System.Drawing.Size(570, 1)
        Me.sepLine1.TabIndex = 5
        '
        'grpTipo
        '
        Me.grpTipo.Controls.Add(Me.rdoVenta)
        Me.grpTipo.Controls.Add(Me.rdoAlquiler)
        Me.grpTipo.Controls.Add(Me.rdoAnticresis)
        Me.grpTipo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.grpTipo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.grpTipo.Location = New System.Drawing.Point(15, 52)
        Me.grpTipo.Margin = New System.Windows.Forms.Padding(2)
        Me.grpTipo.Name = "grpTipo"
        Me.grpTipo.Padding = New System.Windows.Forms.Padding(2)
        Me.grpTipo.Size = New System.Drawing.Size(570, 46)
        Me.grpTipo.TabIndex = 6
        Me.grpTipo.TabStop = False
        Me.grpTipo.Text = "Tipo de Operación"
        '
        'rdoVenta
        '
        Me.rdoVenta.AutoSize = True
        Me.rdoVenta.Checked = True
        Me.rdoVenta.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoVenta.Location = New System.Drawing.Point(12, 18)
        Me.rdoVenta.Margin = New System.Windows.Forms.Padding(2)
        Me.rdoVenta.Name = "rdoVenta"
        Me.rdoVenta.Size = New System.Drawing.Size(70, 25)
        Me.rdoVenta.TabIndex = 0
        Me.rdoVenta.TabStop = True
        Me.rdoVenta.Text = "Venta"
        '
        'rdoAlquiler
        '
        Me.rdoAlquiler.AutoSize = True
        Me.rdoAlquiler.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoAlquiler.Location = New System.Drawing.Point(105, 18)
        Me.rdoAlquiler.Margin = New System.Windows.Forms.Padding(2)
        Me.rdoAlquiler.Name = "rdoAlquiler"
        Me.rdoAlquiler.Size = New System.Drawing.Size(85, 25)
        Me.rdoAlquiler.TabIndex = 1
        Me.rdoAlquiler.Text = "Alquiler"
        '
        'rdoAnticresis
        '
        Me.rdoAnticresis.AutoSize = True
        Me.rdoAnticresis.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoAnticresis.Location = New System.Drawing.Point(210, 18)
        Me.rdoAnticresis.Margin = New System.Windows.Forms.Padding(2)
        Me.rdoAnticresis.Name = "rdoAnticresis"
        Me.rdoAnticresis.Size = New System.Drawing.Size(98, 25)
        Me.rdoAnticresis.TabIndex = 2
        Me.rdoAnticresis.Text = "Anticresis"
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCliente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblCliente.Location = New System.Drawing.Point(15, 107)
        Me.lblCliente.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(61, 20)
        Me.lblCliente.TabIndex = 7
        Me.lblCliente.Text = "Cliente:"
        '
        'cmbCliente
        '
        Me.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCliente.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbCliente.Location = New System.Drawing.Point(105, 104)
        Me.cmbCliente.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbCliente.Name = "cmbCliente"
        Me.cmbCliente.Size = New System.Drawing.Size(316, 29)
        Me.cmbCliente.TabIndex = 8
        '
        'lblInmueble
        '
        Me.lblInmueble.AutoSize = True
        Me.lblInmueble.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblInmueble.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblInmueble.Location = New System.Drawing.Point(15, 159)
        Me.lblInmueble.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblInmueble.Name = "lblInmueble"
        Me.lblInmueble.Size = New System.Drawing.Size(79, 20)
        Me.lblInmueble.TabIndex = 9
        Me.lblInmueble.Text = "Inmueble:"
        '
        'cmbInmueble
        '
        Me.cmbInmueble.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbInmueble.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbInmueble.Location = New System.Drawing.Point(105, 155)
        Me.cmbInmueble.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbInmueble.Name = "cmbInmueble"
        Me.cmbInmueble.Size = New System.Drawing.Size(316, 29)
        Me.cmbInmueble.TabIndex = 10
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFecha.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFecha.Location = New System.Drawing.Point(15, 190)
        Me.lblFecha.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(53, 20)
        Me.lblFecha.TabIndex = 11
        Me.lblFecha.Text = "Fecha:"
        '
        'dtpFecha
        '
        Me.dtpFecha.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFecha.Location = New System.Drawing.Point(105, 186)
        Me.dtpFecha.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFecha.Name = "dtpFecha"
        Me.dtpFecha.Size = New System.Drawing.Size(121, 29)
        Me.dtpFecha.TabIndex = 12
        '
        'sepLine2
        '
        Me.sepLine2.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.sepLine2.Location = New System.Drawing.Point(15, 217)
        Me.sepLine2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.sepLine2.Name = "sepLine2"
        Me.sepLine2.Size = New System.Drawing.Size(570, 1)
        Me.sepLine2.TabIndex = 13
        '
        'pnlAnticresis
        '
        Me.pnlAnticresis.Controls.Add(Me.btnFinalizarAnticresis)
        Me.pnlAnticresis.Controls.Add(Me.lblValorInmuebleAnt)
        Me.pnlAnticresis.Controls.Add(Me.txtValorInmuebleAnt)
        Me.pnlAnticresis.Controls.Add(Me.lblGarantiaAnt)
        Me.pnlAnticresis.Controls.Add(Me.txtGarantiaAnt)
        Me.pnlAnticresis.Controls.Add(Me.lblFechaInicioAnt)
        Me.pnlAnticresis.Controls.Add(Me.dtpFechaInicioAnt)
        Me.pnlAnticresis.Controls.Add(Me.lblFechaFinAnt)
        Me.pnlAnticresis.Controls.Add(Me.dtpFechaFinAnt)
        Me.pnlAnticresis.Controls.Add(Me.lblVigenciaAnt)
        Me.pnlAnticresis.Controls.Add(Me.txtVigenciaAnt)
        Me.pnlAnticresis.Location = New System.Drawing.Point(15, 225)
        Me.pnlAnticresis.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlAnticresis.Name = "pnlAnticresis"
        Me.pnlAnticresis.Size = New System.Drawing.Size(570, 122)
        Me.pnlAnticresis.TabIndex = 16
        Me.pnlAnticresis.Visible = False
        '
        'btnFinalizarAnticresis
        '
        Me.btnFinalizarAnticresis.BackColor = System.Drawing.Color.Red
        Me.btnFinalizarAnticresis.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFinalizarAnticresis.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnFinalizarAnticresis.Location = New System.Drawing.Point(330, 73)
        Me.btnFinalizarAnticresis.Name = "btnFinalizarAnticresis"
        Me.btnFinalizarAnticresis.Size = New System.Drawing.Size(157, 31)
        Me.btnFinalizarAnticresis.TabIndex = 10
        Me.btnFinalizarAnticresis.Text = "Finalizar Anticresis"
        Me.btnFinalizarAnticresis.UseVisualStyleBackColor = False
        '
        'lblValorInmuebleAnt
        '
        Me.lblValorInmuebleAnt.AutoSize = True
        Me.lblValorInmuebleAnt.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblValorInmuebleAnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblValorInmuebleAnt.Location = New System.Drawing.Point(0, 8)
        Me.lblValorInmuebleAnt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblValorInmuebleAnt.Name = "lblValorInmuebleAnt"
        Me.lblValorInmuebleAnt.Size = New System.Drawing.Size(154, 20)
        Me.lblValorInmuebleAnt.TabIndex = 0
        Me.lblValorInmuebleAnt.Text = "Valor Inmueble (S/.):"
        '
        'txtValorInmuebleAnt
        '
        Me.txtValorInmuebleAnt.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtValorInmuebleAnt.Location = New System.Drawing.Point(112, 5)
        Me.txtValorInmuebleAnt.Margin = New System.Windows.Forms.Padding(2)
        Me.txtValorInmuebleAnt.Name = "txtValorInmuebleAnt"
        Me.txtValorInmuebleAnt.Size = New System.Drawing.Size(106, 29)
        Me.txtValorInmuebleAnt.TabIndex = 1
        '
        'lblGarantiaAnt
        '
        Me.lblGarantiaAnt.AutoSize = True
        Me.lblGarantiaAnt.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblGarantiaAnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblGarantiaAnt.Location = New System.Drawing.Point(240, 8)
        Me.lblGarantiaAnt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblGarantiaAnt.Name = "lblGarantiaAnt"
        Me.lblGarantiaAnt.Size = New System.Drawing.Size(108, 20)
        Me.lblGarantiaAnt.TabIndex = 2
        Me.lblGarantiaAnt.Text = "Garantía (S/.):"
        '
        'txtGarantiaAnt
        '
        Me.txtGarantiaAnt.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtGarantiaAnt.Location = New System.Drawing.Point(330, 5)
        Me.txtGarantiaAnt.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGarantiaAnt.Name = "txtGarantiaAnt"
        Me.txtGarantiaAnt.Size = New System.Drawing.Size(106, 29)
        Me.txtGarantiaAnt.TabIndex = 3
        '
        'lblFechaInicioAnt
        '
        Me.lblFechaInicioAnt.AutoSize = True
        Me.lblFechaInicioAnt.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFechaInicioAnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFechaInicioAnt.Location = New System.Drawing.Point(0, 41)
        Me.lblFechaInicioAnt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFechaInicioAnt.Name = "lblFechaInicioAnt"
        Me.lblFechaInicioAnt.Size = New System.Drawing.Size(95, 20)
        Me.lblFechaInicioAnt.TabIndex = 4
        Me.lblFechaInicioAnt.Text = "Fecha Inicio:"
        '
        'dtpFechaInicioAnt
        '
        Me.dtpFechaInicioAnt.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFechaInicioAnt.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaInicioAnt.Location = New System.Drawing.Point(112, 37)
        Me.dtpFechaInicioAnt.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFechaInicioAnt.Name = "dtpFechaInicioAnt"
        Me.dtpFechaInicioAnt.Size = New System.Drawing.Size(121, 29)
        Me.dtpFechaInicioAnt.TabIndex = 5
        '
        'lblFechaFinAnt
        '
        Me.lblFechaFinAnt.AutoSize = True
        Me.lblFechaFinAnt.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFechaFinAnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFechaFinAnt.Location = New System.Drawing.Point(240, 41)
        Me.lblFechaFinAnt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFechaFinAnt.Name = "lblFechaFinAnt"
        Me.lblFechaFinAnt.Size = New System.Drawing.Size(78, 20)
        Me.lblFechaFinAnt.TabIndex = 6
        Me.lblFechaFinAnt.Text = "Fecha Fin:"
        '
        'dtpFechaFinAnt
        '
        Me.dtpFechaFinAnt.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFechaFinAnt.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaFinAnt.Location = New System.Drawing.Point(330, 37)
        Me.dtpFechaFinAnt.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFechaFinAnt.Name = "dtpFechaFinAnt"
        Me.dtpFechaFinAnt.Size = New System.Drawing.Size(121, 29)
        Me.dtpFechaFinAnt.TabIndex = 7
        '
        'lblVigenciaAnt
        '
        Me.lblVigenciaAnt.AutoSize = True
        Me.lblVigenciaAnt.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblVigenciaAnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblVigenciaAnt.Location = New System.Drawing.Point(0, 73)
        Me.lblVigenciaAnt.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblVigenciaAnt.Name = "lblVigenciaAnt"
        Me.lblVigenciaAnt.Size = New System.Drawing.Size(132, 20)
        Me.lblVigenciaAnt.TabIndex = 8
        Me.lblVigenciaAnt.Text = "Vigencia (meses):"
        '
        'txtVigenciaAnt
        '
        Me.txtVigenciaAnt.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtVigenciaAnt.Location = New System.Drawing.Point(112, 70)
        Me.txtVigenciaAnt.Margin = New System.Windows.Forms.Padding(2)
        Me.txtVigenciaAnt.Name = "txtVigenciaAnt"
        Me.txtVigenciaAnt.Size = New System.Drawing.Size(61, 29)
        Me.txtVigenciaAnt.TabIndex = 9
        '
        'btnGenerar
        '
        Me.btnGenerar.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenerar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnGenerar.ForeColor = System.Drawing.Color.White
        Me.btnGenerar.Location = New System.Drawing.Point(420, 385)
        Me.btnGenerar.Margin = New System.Windows.Forms.Padding(2)
        Me.btnGenerar.Name = "btnGenerar"
        Me.btnGenerar.Size = New System.Drawing.Size(82, 28)
        Me.btnGenerar.TabIndex = 17
        Me.btnGenerar.Text = "💾 Generar"
        Me.btnGenerar.UseVisualStyleBackColor = False
        '
        'btnLimpiar
        '
        Me.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(90, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLimpiar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLimpiar.ForeColor = System.Drawing.Color.White
        Me.btnLimpiar.Location = New System.Drawing.Point(510, 385)
        Me.btnLimpiar.Margin = New System.Windows.Forms.Padding(2)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New System.Drawing.Size(75, 28)
        Me.btnLimpiar.TabIndex = 18
        Me.btnLimpiar.Text = "🔄 Limpiar"
        Me.btnLimpiar.UseVisualStyleBackColor = False
        '
        'lblStatus
        '
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lblStatus.Location = New System.Drawing.Point(15, 420)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(390, 20)
        Me.lblStatus.TabIndex = 19
        Me.lblStatus.Text = "Listo"
        '
        'pnlVenta
        '
        Me.pnlVenta.Controls.Add(Me.lblPrecio)
        Me.pnlVenta.Controls.Add(Me.txtPrecio)
        Me.pnlVenta.Controls.Add(Me.lblFormaPago)
        Me.pnlVenta.Controls.Add(Me.rdoContado)
        Me.pnlVenta.Controls.Add(Me.rdoCredito)
        Me.pnlVenta.Controls.Add(Me.lblBanco)
        Me.pnlVenta.Controls.Add(Me.cmbBanco)
        Me.pnlVenta.Controls.Add(Me.lblPlazo)
        Me.pnlVenta.Controls.Add(Me.txtPlazo)
        Me.pnlVenta.Location = New System.Drawing.Point(15, 225)
        Me.pnlVenta.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlVenta.Name = "pnlVenta"
        Me.pnlVenta.Size = New System.Drawing.Size(570, 106)
        Me.pnlVenta.TabIndex = 14
        '
        'lblPrecio
        '
        Me.lblPrecio.AutoSize = True
        Me.lblPrecio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPrecio.Location = New System.Drawing.Point(0, 8)
        Me.lblPrecio.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New System.Drawing.Size(91, 20)
        Me.lblPrecio.TabIndex = 0
        Me.lblPrecio.Text = "Precio (S/.):"
        '
        'txtPrecio
        '
        Me.txtPrecio.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPrecio.Location = New System.Drawing.Point(90, 5)
        Me.txtPrecio.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.Size = New System.Drawing.Size(106, 29)
        Me.txtPrecio.TabIndex = 1
        '
        'lblFormaPago
        '
        Me.lblFormaPago.AutoSize = True
        Me.lblFormaPago.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormaPago.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFormaPago.Location = New System.Drawing.Point(0, 37)
        Me.lblFormaPago.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFormaPago.Name = "lblFormaPago"
        Me.lblFormaPago.Size = New System.Drawing.Size(118, 20)
        Me.lblFormaPago.TabIndex = 2
        Me.lblFormaPago.Text = "Forma de Pago:"
        '
        'rdoContado
        '
        Me.rdoContado.AutoSize = True
        Me.rdoContado.Checked = True
        Me.rdoContado.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoContado.Location = New System.Drawing.Point(90, 36)
        Me.rdoContado.Margin = New System.Windows.Forms.Padding(2)
        Me.rdoContado.Name = "rdoContado"
        Me.rdoContado.Size = New System.Drawing.Size(90, 25)
        Me.rdoContado.TabIndex = 3
        Me.rdoContado.TabStop = True
        Me.rdoContado.Text = "Contado"
        '
        'rdoCredito
        '
        Me.rdoCredito.AutoSize = True
        Me.rdoCredito.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.rdoCredito.Location = New System.Drawing.Point(165, 36)
        Me.rdoCredito.Margin = New System.Windows.Forms.Padding(2)
        Me.rdoCredito.Name = "rdoCredito"
        Me.rdoCredito.Size = New System.Drawing.Size(82, 25)
        Me.rdoCredito.TabIndex = 4
        Me.rdoCredito.Text = "Crédito"
        '
        'lblBanco
        '
        Me.lblBanco.AutoSize = True
        Me.lblBanco.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblBanco.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblBanco.Location = New System.Drawing.Point(0, 67)
        Me.lblBanco.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblBanco.Name = "lblBanco"
        Me.lblBanco.Size = New System.Drawing.Size(56, 20)
        Me.lblBanco.TabIndex = 5
        Me.lblBanco.Text = "Banco:"
        '
        'cmbBanco
        '
        Me.cmbBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBanco.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbBanco.Location = New System.Drawing.Point(90, 63)
        Me.cmbBanco.Margin = New System.Windows.Forms.Padding(2)
        Me.cmbBanco.Name = "cmbBanco"
        Me.cmbBanco.Size = New System.Drawing.Size(181, 29)
        Me.cmbBanco.TabIndex = 6
        '
        'lblPlazo
        '
        Me.lblPlazo.AutoSize = True
        Me.lblPlazo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPlazo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblPlazo.Location = New System.Drawing.Point(285, 67)
        Me.lblPlazo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPlazo.Name = "lblPlazo"
        Me.lblPlazo.Size = New System.Drawing.Size(110, 20)
        Me.lblPlazo.TabIndex = 7
        Me.lblPlazo.Text = "Plazo (meses):"
        '
        'txtPlazo
        '
        Me.txtPlazo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtPlazo.Location = New System.Drawing.Point(360, 63)
        Me.txtPlazo.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPlazo.Name = "txtPlazo"
        Me.txtPlazo.Size = New System.Drawing.Size(61, 29)
        Me.txtPlazo.TabIndex = 8
        '
        'pnlAlquiler
        '
        Me.pnlAlquiler.Controls.Add(Me.lblGarantia)
        Me.pnlAlquiler.Controls.Add(Me.txtGarantia)
        Me.pnlAlquiler.Controls.Add(Me.lblMensualidad)
        Me.pnlAlquiler.Controls.Add(Me.txtMensualidad)
        Me.pnlAlquiler.Controls.Add(Me.lblServicios)
        Me.pnlAlquiler.Controls.Add(Me.dgvServicios)
        Me.pnlAlquiler.Controls.Add(Me.lblFechaInicio)
        Me.pnlAlquiler.Controls.Add(Me.dtpFechaInicio)
        Me.pnlAlquiler.Controls.Add(Me.lblFechaFin)
        Me.pnlAlquiler.Controls.Add(Me.dtpFechaFin)
        Me.pnlAlquiler.Location = New System.Drawing.Point(15, 225)
        Me.pnlAlquiler.Margin = New System.Windows.Forms.Padding(2)
        Me.pnlAlquiler.Name = "pnlAlquiler"
        Me.pnlAlquiler.Size = New System.Drawing.Size(570, 154)
        Me.pnlAlquiler.TabIndex = 15
        Me.pnlAlquiler.Visible = False
        '
        'lblGarantia
        '
        Me.lblGarantia.AutoSize = True
        Me.lblGarantia.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblGarantia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblGarantia.Location = New System.Drawing.Point(0, 8)
        Me.lblGarantia.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblGarantia.Name = "lblGarantia"
        Me.lblGarantia.Size = New System.Drawing.Size(108, 20)
        Me.lblGarantia.TabIndex = 0
        Me.lblGarantia.Text = "Garantía (S/.):"
        '
        'txtGarantia
        '
        Me.txtGarantia.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtGarantia.Location = New System.Drawing.Point(90, 5)
        Me.txtGarantia.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGarantia.Name = "txtGarantia"
        Me.txtGarantia.Size = New System.Drawing.Size(106, 29)
        Me.txtGarantia.TabIndex = 1
        '
        'lblMensualidad
        '
        Me.lblMensualidad.AutoSize = True
        Me.lblMensualidad.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblMensualidad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblMensualidad.Location = New System.Drawing.Point(225, 8)
        Me.lblMensualidad.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblMensualidad.Name = "lblMensualidad"
        Me.lblMensualidad.Size = New System.Drawing.Size(137, 20)
        Me.lblMensualidad.TabIndex = 2
        Me.lblMensualidad.Text = "Mensualidad (S/.):"
        '
        'txtMensualidad
        '
        Me.txtMensualidad.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtMensualidad.Location = New System.Drawing.Point(330, 5)
        Me.txtMensualidad.Margin = New System.Windows.Forms.Padding(2)
        Me.txtMensualidad.Name = "txtMensualidad"
        Me.txtMensualidad.Size = New System.Drawing.Size(106, 29)
        Me.txtMensualidad.TabIndex = 3
        '
        'lblServicios
        '
        Me.lblServicios.AutoSize = True
        Me.lblServicios.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblServicios.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblServicios.Location = New System.Drawing.Point(0, 37)
        Me.lblServicios.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblServicios.Name = "lblServicios"
        Me.lblServicios.Size = New System.Drawing.Size(75, 20)
        Me.lblServicios.TabIndex = 4
        Me.lblServicios.Text = "Servicios:"
        '
        'dgvServicios
        '
        Me.dgvServicios.BackgroundColor = System.Drawing.SystemColors.ButtonFace
        Me.dgvServicios.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvServicios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvServicios.Location = New System.Drawing.Point(0, 57)
        Me.dgvServicios.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvServicios.Name = "dgvServicios"
        Me.dgvServicios.RowHeadersWidth = 51
        Me.dgvServicios.Size = New System.Drawing.Size(555, 49)
        Me.dgvServicios.TabIndex = 5
        '
        'lblFechaInicio
        '
        Me.lblFechaInicio.AutoSize = True
        Me.lblFechaInicio.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFechaInicio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFechaInicio.Location = New System.Drawing.Point(0, 115)
        Me.lblFechaInicio.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFechaInicio.Name = "lblFechaInicio"
        Me.lblFechaInicio.Size = New System.Drawing.Size(95, 20)
        Me.lblFechaInicio.TabIndex = 6
        Me.lblFechaInicio.Text = "Fecha Inicio:"
        '
        'dtpFechaInicio
        '
        Me.dtpFechaInicio.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaInicio.Location = New System.Drawing.Point(90, 112)
        Me.dtpFechaInicio.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFechaInicio.Name = "dtpFechaInicio"
        Me.dtpFechaInicio.Size = New System.Drawing.Size(121, 29)
        Me.dtpFechaInicio.TabIndex = 7
        '
        'lblFechaFin
        '
        Me.lblFechaFin.AutoSize = True
        Me.lblFechaFin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblFechaFin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblFechaFin.Location = New System.Drawing.Point(225, 115)
        Me.lblFechaFin.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblFechaFin.Name = "lblFechaFin"
        Me.lblFechaFin.Size = New System.Drawing.Size(78, 20)
        Me.lblFechaFin.TabIndex = 8
        Me.lblFechaFin.Text = "Fecha Fin:"
        '
        'dtpFechaFin
        '
        Me.dtpFechaFin.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaFin.Location = New System.Drawing.Point(315, 112)
        Me.dtpFechaFin.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpFechaFin.Name = "dtpFechaFin"
        Me.dtpFechaFin.Size = New System.Drawing.Size(121, 29)
        Me.dtpFechaFin.TabIndex = 9
        '
        'lblDatosCliente
        '
        Me.lblDatosCliente.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic)
        Me.lblDatosCliente.ForeColor = System.Drawing.Color.Black
        Me.lblDatosCliente.Location = New System.Drawing.Point(105, 135)
        Me.lblDatosCliente.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblDatosCliente.Name = "lblDatosCliente"
        Me.lblDatosCliente.Size = New System.Drawing.Size(308, 18)
        Me.lblDatosCliente.TabIndex = 20
        '
        'Operacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(600, 503)
        Me.Controls.Add(Me.pnlBody)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "Operacion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inmobiliaria Don Pedro - Operación"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlBody.ResumeLayout(False)
        Me.pnlBody.PerformLayout()
        Me.grpTipo.ResumeLayout(False)
        Me.grpTipo.PerformLayout()
        Me.pnlAnticresis.ResumeLayout(False)
        Me.pnlAnticresis.PerformLayout()
        Me.pnlVenta.ResumeLayout(False)
        Me.pnlVenta.PerformLayout()
        Me.pnlAlquiler.ResumeLayout(False)
        Me.pnlAlquiler.PerformLayout()
        CType(Me.dgvServicios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnFinalizarAnticresis As Button
    Friend WithEvents lblDatosCliente As Label
End Class
