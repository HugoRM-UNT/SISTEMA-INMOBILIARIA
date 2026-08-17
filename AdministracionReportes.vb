Imports System.Data.SqlClient

Public Class AdministracionReportes

    Private ReadOnly _connStr As String = "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"
    Private vistaActual As String = ""
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub CargarVista(nombreVista As String)
        Try
            Using cn As New SqlConnection(_connStr)
                Dim query = $"SELECT * FROM {nombreVista}"
                Dim da As New SqlDataAdapter(query, cn)
                Dim dt As New DataTable()
                da.Fill(dt)

                dgvReportes.DataSource = dt
                dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar el reporte: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        vistaActual = ""
    End Sub

    Private Sub btnContratos_Click(sender As Object, e As EventArgs) Handles btnContratos.Click
        Try
            Using cn As New SqlConnection(_connStr)
                Dim query As String = "
                SELECT V.*, dbo.FN_DiasRestantesAlquiler(V.CodContratoArrendamiento) AS DiasRestantes
                FROM VW_ALQUILERES_ACTIVOS V"
                Dim da As New SqlDataAdapter(query, cn)
                Dim dt As New DataTable()
                da.Fill(dt)

                dgvReportes.DataSource = dt
                dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar el reporte: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        vistaActual = ""
    End Sub

    Private Sub btnPagos_Click(sender As Object, e As EventArgs) Handles btnPagos.Click
        CargarVista("VW_LETRAS_PENDIENTES")
        vistaActual = "Pagos"
    End Sub

    Private Sub btnMejoras_Click(sender As Object, e As EventArgs) Handles btnMejoras.Click
        CargarVista("VW_TOTAL_INVERSION_MEJORAS")
        vistaActual = ""
    End Sub

    Private Sub button1_Click(sender As Object, e As EventArgs) Handles button1.Click
        CargarVista("VW_RESUMEN_VENTAS")
        vistaActual = ""
    End Sub

    Private Sub btnCatalogo_Click(sender As Object, e As EventArgs) Handles btnCatalogo.Click
        CargarVista("VW_CATALOGO_INMUEBLES_DISPONIBLES")
        vistaActual = "Catalogo"
    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs) Handles lblTitle.Click
        ' no-op
    End Sub

    Private Sub panel1_Paint(sender As Object, e As PaintEventArgs) Handles panel1.Paint

    End Sub

    Private Sub btnFiltrar_Click(sender As Object, e As EventArgs) Handles btnFiltrar.Click
        Dim textoFiltro As String = txtFiltrar.Text.Trim()

        ' Si la caja de texto está vacía, mostramos aviso genérico y salimos
        If String.IsNullOrWhiteSpace(textoFiltro) Then
            MessageBox.Show("Ingrese un valor para filtrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Evaluamos qué tabla está abierta
        Select Case vistaActual
            Case "Catalogo"
                Dim presupuesto As Decimal
                If Not Decimal.TryParse(textoFiltro, Globalization.NumberStyles.Number, Globalization.CultureInfo.InvariantCulture, presupuesto) Then
                    MessageBox.Show("Ingrese un presupuesto numérico válido (ej: 150000.00).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Try
                    Using cn As New SqlConnection(_connStr)
                        Dim query As String = "SELECT * FROM dbo.FN_TB_InmueblesPorPresupuesto(@Presupuesto)"
                        Using cmd As New SqlCommand(query, cn)
                            cmd.Parameters.AddWithValue("@Presupuesto", presupuesto)
                            Dim da As New SqlDataAdapter(cmd)
                            Dim dt As New DataTable()
                            da.Fill(dt)
                            dgvReportes.DataSource = dt
                            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        End Using
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error al filtrar por presupuesto: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case "Pagos"
                Try
                    Using cn As New SqlConnection(_connStr)
                        Dim query As String = "SELECT * FROM dbo.FN_TB_LetrasPendientesVenta(@NroOperacion)"
                        Using cmd As New SqlCommand(query, cn)
                            cmd.Parameters.AddWithValue("@NroOperacion", textoFiltro)
                            Dim da As New SqlDataAdapter(cmd)
                            Dim dt As New DataTable()
                            da.Fill(dt)
                            dgvReportes.DataSource = dt
                            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                        End Using
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error al filtrar letras pendientes: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Case Else
                Return
        End Select
    End Sub

    Private Sub btnServiciosAlquiler_Click_1(sender As Object, e As EventArgs) Handles btnServiciosAlquiler.Click
        Dim cod As String = InputBox("Ingrese el código del contrato de arrendamiento:", "Historial de Servicios")
        If String.IsNullOrWhiteSpace(cod) Then Return

        Try
            Using cn As New SqlConnection(_connStr)
                Using cmd As New SqlCommand("SP_HistorialServiciosAlquiler", cn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CodContratoArrendamiento", cod)
                    Dim da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    cn.Open()
                    da.Fill(dt)
                    dgvReportes.DataSource = dt
                    dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar el historial: " & ex.Message, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
