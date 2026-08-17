Imports System.Data.SqlClient

Public Class Operacion

    Private ReadOnly _connStr As String = "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"

    ' TODO: reemplaza esto por el CodEmpresa real de tu fila en EMPRESA_5NF
    Private Const EMPRESA_ID As String = "EMP0001"

    Private Enum TipoOp
        Venta
        Alquiler
        Anticresis
    End Enum

    Private Sub Operacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarInmuebles()
        CargarBancos()
        MostrarOk("Listo")
    End Sub

    Private Sub CargarClientes()
        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Dim cmd As New SqlCommand(
                    "SELECT CLI.CodCliente, P.DatosPersonales " &
                    "FROM CLIENTE_5NF CLI " &
                    "INNER JOIN PERSONA_5NF P ON CLI.CodPersona = P.CodPersona " &
                    "ORDER BY P.DatosPersonales", cn)
                Dim tbl As New DataTable()
                tbl.Load(cmd.ExecuteReader())
                cmbCliente.DisplayMember = "DatosPersonales"
                cmbCliente.ValueMember = "CodCliente"
                cmbCliente.DataSource = tbl
            End Using
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub CargarInmuebles()
        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Dim cmd As New SqlCommand(
                    "SELECT CodInmueble, DireccionInmueble FROM INMUEBLE_5NF ORDER BY DireccionInmueble", cn)
                Dim tbl As New DataTable()
                tbl.Load(cmd.ExecuteReader())
                cmbInmueble.DisplayMember = "DireccionInmueble"
                cmbInmueble.ValueMember = "CodInmueble"
                cmbInmueble.DataSource = tbl
            End Using
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub CargarBancos()
        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Dim cmd As New SqlCommand(
                    "SELECT CodBancoHipotecario, NombreBancoHipotecario FROM BANCO_HIPOTECARIO_5NF ORDER BY NombreBancoHipotecario", cn)
                Dim tbl As New DataTable()
                tbl.Load(cmd.ExecuteReader())
                cmbBanco.DisplayMember = "NombreBancoHipotecario"
                cmbBanco.ValueMember = "CodBancoHipotecario"
                cmbBanco.DataSource = tbl
            End Using
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Dim nro = txtBuscarNro.Text.Trim()
        If nro = String.Empty Then
            MostrarError("Ingrese número de operación.")
            Return
        End If

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()

                Dim tipoOperacion As String = String.Empty
                Using cmd As New SqlCommand(
                "SELECT TipoOperacion, FechaOperacion, CodInmueble " &
                "FROM INMOBILIARIA_DON_PEDRO_5NF WHERE NroOperacion = @n", cn)
                    cmd.Parameters.AddWithValue("@n", nro)
                    Using rdr = cmd.ExecuteReader()
                        If Not rdr.Read() Then
                            MostrarError("Operación no encontrada")
                            Return
                        End If
                        tipoOperacion = rdr("TipoOperacion").ToString()
                        dtpFecha.Value = Convert.ToDateTime(rdr("FechaOperacion"))
                        cmbInmueble.SelectedValue = rdr("CodInmueble").ToString()
                    End Using
                End Using

                Select Case tipoOperacion
                    Case "VENTA"
                        rdoVenta.Checked = True
                        CargarDatosVenta(cn, nro)
                    Case "ALQUILER"
                        rdoAlquiler.Checked = True
                        CargarDatosAlquiler(cn, nro)
                    Case "ANTICRESIS"
                        rdoAnticresis.Checked = True
                        CargarDatosAnticresis(cn, nro)
                End Select
            End Using

            MostrarOk("Operación cargada")
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub CargarDatosVenta(cn As SqlConnection, nro As String)
        Dim sql As String =
        "SELECT V.CodClienteComprador, C.PrecioContratoInmueble, C.ModalidadPagoVenta, C.PlazoFijoCredito " &
        "FROM VENTA_5NF V " &
        "INNER JOIN CONTRATO_COMPRA_VENTA_5NF C ON V.NroOperacion = C.NroOperacion " &
        "WHERE V.NroOperacion = @n"
        Using cmd As New SqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@n", nro)
            Using rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    cmbCliente.SelectedValue = rdr("CodClienteComprador").ToString()
                    txtPrecio.Text = Convert.ToDecimal(rdr("PrecioContratoInmueble")).ToString("N2", Globalization.CultureInfo.InvariantCulture)
                    rdoCredito.Checked = (rdr("ModalidadPagoVenta").ToString() = "CREDITO")
                    txtPlazo.Text = If(rdr("PlazoFijoCredito") Is DBNull.Value, String.Empty, rdr("PlazoFijoCredito").ToString())
                End If
            End Using
        End Using
    End Sub

    Private Sub CargarDatosAlquiler(cn As SqlConnection, nro As String)
        Dim sql As String =
        "SELECT A.CodClienteInquilino, CA.FechaInicioAlquiler, CA.FechaCaducidadAlquiler, " &
        "       CA.MontoGarantiaAlquiler, CA.MontoPagoAlquiler " &
        "FROM ALQUILER_5NF A " &
        "INNER JOIN CONTRATO_ARRENDAMIENTO_5NF CA ON A.NroOperacion = CA.NroOperacion " &
        "WHERE A.NroOperacion = @n"
        Using cmd As New SqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@n", nro)
            Using rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    cmbCliente.SelectedValue = rdr("CodClienteInquilino").ToString()
                    dtpFechaInicio.Value = Convert.ToDateTime(rdr("FechaInicioAlquiler"))
                    dtpFechaFin.Value = Convert.ToDateTime(rdr("FechaCaducidadAlquiler"))
                    txtGarantia.Text = Convert.ToDecimal(rdr("MontoGarantiaAlquiler")).ToString("N2", Globalization.CultureInfo.InvariantCulture)
                    txtMensualidad.Text = Convert.ToDecimal(rdr("MontoPagoAlquiler")).ToString("N2", Globalization.CultureInfo.InvariantCulture)
                End If
            End Using
        End Using
    End Sub

    Private Sub CargarDatosAnticresis(cn As SqlConnection, nro As String)
        Dim sql As String =
        "SELECT AN.CodClienteAnticresis, CA.FechaInicioAnticresis, CA.FechaFinAnticresis, " &
        "       CA.VigenciaContratoAnticresis, CA.ValorInmuebleAnticresis, CA.MontoGarantiaAnticresis " &
        "FROM ANTICRESIS_5NF AN " &
        "INNER JOIN CONTRATO_ANTICRESIS_5NF CA ON AN.NroOperacion = CA.NroOperacion " &
        "WHERE AN.NroOperacion = @n"
        Using cmd As New SqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@n", nro)
            Using rdr = cmd.ExecuteReader()
                If rdr.Read() Then
                    cmbCliente.SelectedValue = rdr("CodClienteAnticresis").ToString()
                    dtpFechaInicioAnt.Value = Convert.ToDateTime(rdr("FechaInicioAnticresis"))
                    dtpFechaFinAnt.Value = Convert.ToDateTime(rdr("FechaFinAnticresis"))
                    txtVigenciaAnt.Text = If(rdr("VigenciaContratoAnticresis") Is DBNull.Value, String.Empty, rdr("VigenciaContratoAnticresis").ToString())
                    txtValorInmuebleAnt.Text = Convert.ToDecimal(rdr("ValorInmuebleAnticresis")).ToString("N2", Globalization.CultureInfo.InvariantCulture)
                    txtGarantiaAnt.Text = Convert.ToDecimal(rdr("MontoGarantiaAnticresis")).ToString("N2", Globalization.CultureInfo.InvariantCulture)
                End If
            End Using
        End Using
    End Sub

    Private Sub rdoTipo_CheckedChanged(sender As Object, e As EventArgs) Handles rdoVenta.CheckedChanged, rdoAnticresis.CheckedChanged, rdoAlquiler.CheckedChanged
        pnlVenta.Visible = rdoVenta.Checked
        pnlAlquiler.Visible = rdoAlquiler.Checked
        pnlAnticresis.Visible = rdoAnticresis.Checked
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarForm()
    End Sub

    Private Sub LimpiarForm()
        txtBuscarNro.Clear()
        txtPrecio.Clear()
        txtPlazo.Clear()
        txtGarantia.Clear()
        txtMensualidad.Clear()
        txtValorInmuebleAnt.Clear()
        txtGarantiaAnt.Clear()
        txtVigenciaAnt.Clear()
        lblStatus.Text = "Listo"
    End Sub

    Private Sub btnGenerar_Click(sender As Object, e As EventArgs) Handles btnGenerar.Click
        Try
            If rdoVenta.Checked Then
                GenerarVenta()
            ElseIf rdoAlquiler.Checked Then
                GenerarAlquiler()
            ElseIf rdoAnticresis.Checked Then
                GenerarAnticresis()
            End If
        Catch ex As Exception
            MostrarError(ex.Message)
        End Try
    End Sub

    Private Sub GenerarVenta()
        Using cn As New SqlConnection(_connStr)
            cn.Open()
            Using tr = cn.BeginTransaction()
                Try
                    Dim nroOperacion = SiguienteCodigo(cn, tr, "INMOBILIARIA_DON_PEDRO_5NF", "NroOperacion", "OPV")
                    Dim codVenta = SiguienteCodigo(cn, tr, "VENTA_5NF", "CodVenta", "VTA")
                    Dim codContrato = SiguienteCodigo(cn, tr, "CONTRATO_COMPRA_VENTA_5NF", "CodContratoCompraVenta", "CCV")

                    ' 1) Cabecera de la operación
                    Using cmd As New SqlCommand(
                        "INSERT INTO INMOBILIARIA_DON_PEDRO_5NF(NroOperacion,TipoOperacion,FechaOperacion,EstadoOperacion,CodEmpresa,CodInmueble) " &
                        "VALUES(@n,@t,@f,@e,@emp,@i)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@t", "VENTA")
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@e", "ACTIVA")
                        cmd.Parameters.AddWithValue("@emp", EMPRESA_ID)
                        cmd.Parameters.AddWithValue("@i", If(cmbInmueble.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 2) Datos propios de la venta (comprador)
                    Using cmd As New SqlCommand(
                        "INSERT INTO VENTA_5NF(NroOperacion,CodVenta,FechaVenta,CodClienteComprador) " &
                        "VALUES(@n,@cv,@f,@c)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@cv", codVenta)
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@c", If(cmbCliente.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 3) Contrato de compraventa (precio, plazo si es a crédito)
                    Using cmd As New SqlCommand(
                        "INSERT INTO CONTRATO_COMPRA_VENTA_5NF(CodContratoCompraVenta,NroOperacion,FechaContratoCompraVenta,PrecioContratoInmueble,ModalidadPagoVenta,PlazoFijoCredito) " &
                        "VALUES(@cc,@n,@f,@p,@mp,@plazo)", cn, tr)
                        cmd.Parameters.AddWithValue("@cc", codContrato)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@p", Decimal.Parse(txtPrecio.Text, Globalization.CultureInfo.InvariantCulture))
                        cmd.Parameters.AddWithValue("@mp", If(rdoCredito.Checked, "CREDITO", "CONTADO"))
                        cmd.Parameters.AddWithValue("@plazo", If(rdoCredito.Checked, CType(Integer.Parse(txtPlazo.Text, Globalization.CultureInfo.InvariantCulture), Object), DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()

                    If rdoCredito.Checked Then
                        GenerarLetras(nroOperacion, Integer.Parse(txtPlazo.Text, Globalization.CultureInfo.InvariantCulture),
                                       Decimal.Parse(txtPrecio.Text, Globalization.CultureInfo.InvariantCulture), dtpFecha.Value)
                    End If

                    MostrarOk("Venta generada: " & nroOperacion)
                Catch ex As Exception
                    tr.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Sub GenerarLetras(nroOperacion As String, cantidadCuotas As Integer, montoTotal As Decimal, fechaInicio As Date)
        Using cn As New SqlConnection(_connStr)
            cn.Open()
            Using cmd As New SqlCommand("SP_GenerarLetrasVenta", cn)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@NroOperacion", nroOperacion)
                cmd.Parameters.AddWithValue("@CantidadCuotas", cantidadCuotas)
                cmd.Parameters.AddWithValue("@MontoTotal", montoTotal)
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub GenerarAlquiler()
        Using cn As New SqlConnection(_connStr)
            cn.Open()
            Using tr = cn.BeginTransaction()
                Try
                    Dim nroOperacion = SiguienteCodigo(cn, tr, "INMOBILIARIA_DON_PEDRO_5NF", "NroOperacion", "OPA")
                    Dim codAlquiler = SiguienteCodigo(cn, tr, "ALQUILER_5NF", "CodAlquiler", "ALQ")
                    Dim codContrato = SiguienteCodigo(cn, tr, "CONTRATO_ARRENDAMIENTO_5NF", "CodContratoArrendamiento", "CAR")

                    Using cmd As New SqlCommand(
                        "INSERT INTO INMOBILIARIA_DON_PEDRO_5NF(NroOperacion,TipoOperacion,FechaOperacion,EstadoOperacion,CodEmpresa,CodInmueble) " &
                        "VALUES(@n,@t,@f,@e,@emp,@i)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@t", "ALQUILER")
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@e", "ACTIVA")
                        cmd.Parameters.AddWithValue("@emp", EMPRESA_ID)
                        cmd.Parameters.AddWithValue("@i", If(cmbInmueble.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New SqlCommand(
                        "INSERT INTO ALQUILER_5NF(NroOperacion,CodAlquiler,CodClienteInquilino) " &
                        "VALUES(@n,@ca,@c)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@ca", codAlquiler)
                        cmd.Parameters.AddWithValue("@c", If(cmbCliente.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New SqlCommand(
                        "INSERT INTO CONTRATO_ARRENDAMIENTO_5NF(CodContratoArrendamiento,NroOperacion,FechaContratoArrendamiento,FechaInicioAlquiler,FechaCaducidadAlquiler,EstadoContratoAlquiler,MontoGarantiaAlquiler,MontoPagoAlquiler) " &
                        "VALUES(@cc,@n,@f,@fi,@ff,@estado,@g,@m)", cn, tr)
                        cmd.Parameters.AddWithValue("@cc", codContrato)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@fi", dtpFechaInicio.Value)
                        cmd.Parameters.AddWithValue("@ff", dtpFechaFin.Value)
                        cmd.Parameters.AddWithValue("@estado", "VIGENTE")
                        cmd.Parameters.AddWithValue("@g", Decimal.Parse(txtGarantia.Text, Globalization.CultureInfo.InvariantCulture))
                        cmd.Parameters.AddWithValue("@m", Decimal.Parse(txtMensualidad.Text, Globalization.CultureInfo.InvariantCulture))
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                    MostrarOk("Alquiler generado: " & nroOperacion)
                Catch ex As Exception
                    tr.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Sub GenerarAnticresis()
        Using cn As New SqlConnection(_connStr)
            cn.Open()
            Using tr = cn.BeginTransaction()
                Try
                    Dim nroOperacion = SiguienteCodigo(cn, tr, "INMOBILIARIA_DON_PEDRO_5NF", "NroOperacion", "OPC")
                    Dim codAnticresis = SiguienteCodigo(cn, tr, "ANTICRESIS_5NF", "CodAnticresis", "ANT")
                    Dim codContrato = SiguienteCodigo(cn, tr, "CONTRATO_ANTICRESIS_5NF", "CodContratoAnticresis", "CAN")

                    Using cmd As New SqlCommand(
                        "INSERT INTO INMOBILIARIA_DON_PEDRO_5NF(NroOperacion,TipoOperacion,FechaOperacion,EstadoOperacion,CodEmpresa,CodInmueble) " &
                        "VALUES(@n,@t,@f,@e,@emp,@i)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@t", "ANTICRESIS")
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@e", "ACTIVA")
                        cmd.Parameters.AddWithValue("@emp", EMPRESA_ID)
                        cmd.Parameters.AddWithValue("@i", If(cmbInmueble.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New SqlCommand(
                        "INSERT INTO ANTICRESIS_5NF(NroOperacion,CodAnticresis,CodClienteAnticresis) " &
                        "VALUES(@n,@ca,@c)", cn, tr)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@ca", codAnticresis)
                        cmd.Parameters.AddWithValue("@c", If(cmbCliente.SelectedValue, DBNull.Value))
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New SqlCommand(
                        "INSERT INTO CONTRATO_ANTICRESIS_5NF(CodContratoAnticresis,NroOperacion,FechaContratoAnticresis,FechaInicioAnticresis,FechaFinAnticresis,VigenciaContratoAnticresis,ValorInmuebleAnticresis,MontoGarantiaAnticresis) " &
                        "VALUES(@cc,@n,@f,@fi,@ff,@vig,@v,@g)", cn, tr)
                        cmd.Parameters.AddWithValue("@cc", codContrato)
                        cmd.Parameters.AddWithValue("@n", nroOperacion)
                        cmd.Parameters.AddWithValue("@f", dtpFecha.Value)
                        cmd.Parameters.AddWithValue("@fi", dtpFechaInicioAnt.Value)
                        cmd.Parameters.AddWithValue("@ff", dtpFechaFinAnt.Value)
                        cmd.Parameters.AddWithValue("@vig", "VIGENTE")
                        cmd.Parameters.AddWithValue("@v", Decimal.Parse(txtValorInmuebleAnt.Text, Globalization.CultureInfo.InvariantCulture))
                        cmd.Parameters.AddWithValue("@g", Decimal.Parse(txtGarantiaAnt.Text, Globalization.CultureInfo.InvariantCulture))
                        cmd.ExecuteNonQuery()
                    End Using

                    tr.Commit()
                    MostrarOk("Anticresis generada: " & nroOperacion)
                Catch ex As Exception
                    tr.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Private Sub MostrarOk(msg As String)
        lblStatus.ForeColor = System.Drawing.Color.DarkGreen
        lblStatus.Text = msg
    End Sub

    Private Sub MostrarError(msg As String)
        lblStatus.ForeColor = System.Drawing.Color.DarkRed
        lblStatus.Text = msg
    End Sub

    Private Function SiguienteCodigo(cn As SqlConnection, tr As SqlTransaction, tabla As String, campo As String, prefijo As String) As String
        Dim sql = $"SELECT ISNULL(MAX({campo}),'') FROM {tabla} WHERE {campo} LIKE @p"
        Using cmd As New SqlCommand(sql, cn, tr)
            cmd.Parameters.AddWithValue("@p", prefijo & "%")
            Dim obj = cmd.ExecuteScalar()
            Dim current = If(obj Is DBNull.Value, String.Empty, Convert.ToString(obj))
            If String.IsNullOrEmpty(current) Then
                Return prefijo & "0001"
            End If
            Dim numPart = current.Substring(prefijo.Length)
            Dim n = Integer.Parse(numPart, Globalization.CultureInfo.InvariantCulture) + 1
            Return prefijo & n.ToString().PadLeft(numPart.Length, "0"c)
        End Using
    End Function

    Private Sub btnFinalizarAnticresis_Click(sender As Object, e As EventArgs) Handles btnFinalizarAnticresis.Click
        Dim cod As String = txtBuscarNro.Text.Trim()

        If cod = String.Empty Then
            MostrarError("Ingrese el código del contrato de anticresis a finalizar.")
            Return
        End If

        ' Mostramos la ventana de confirmación
        Dim respuesta As DialogResult = MessageBox.Show("¿Está seguro de que desea finalizar el contrato de anticresis " & cod & "?",
                                                    "Confirmar acción",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)

        ' Validamos si el usuario hizo clic en "Sí"
        If respuesta = DialogResult.Yes Then
            Try
                Using cn As New SqlConnection(_connStr)
                    cn.Open()
                    Using cmd As New SqlCommand("SP_FinalizarAnticresis", cn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@CodContratoAnticresis", cod)
                        cmd.Parameters.AddWithValue("@FechaFinalizacion", dtpFechaFinAnt.Value)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MostrarOk("Anticresis finalizada: " & cod)
            Catch ex As Exception
                MostrarError(ex.Message)
            End Try
        End If
    End Sub

    Private Sub cmbCliente_SelectedValueChanged(sender As Object, e As EventArgs) Handles cmbCliente.SelectedValueChanged
        If cmbCliente.SelectedValue Is Nothing Then
            lblDatosCliente.Text = ""
            Return
        End If

        Dim codCliente As String = cmbCliente.SelectedValue.ToString()

        Try
            Using cn As New SqlConnection(_connStr)
                Using cmd As New SqlCommand("SELECT dbo.FN_ObtenerDatosCliente(@Cod)", cn)
                    cmd.Parameters.AddWithValue("@Cod", codCliente)
                    cn.Open()
                    Dim res = cmd.ExecuteScalar()
                    lblDatosCliente.Text = If(res Is DBNull.Value OrElse res Is Nothing, "", res.ToString())
                End Using
            End Using
        Catch ex As Exception
            lblDatosCliente.Text = ""
        End Try
    End Sub
End Class
