Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class Mejoras
    Inherits Form
    Private ReadOnly _connStr As String =
        "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Mejoras_Load(sender As Object, e As EventArgs)
        CargarInmuebles()
        dtpFecha.Value = DateTime.Today
    End Sub

    Private Sub CargarInmuebles()
        Try
            Using cn As New SqlConnection(_connStr)
                Using cmd As New SqlCommand("
                    SELECT CodInmueble, DireccionInmueble
                    FROM   INMUEBLE_5NF
                    ORDER  BY DireccionInmueble", cn)
                    cn.Open()
                    Dim dt As New DataTable()
                    dt.Load(cmd.ExecuteReader())

                    dt.Columns.Add("Descripcion", GetType(String))
                    For Each fila As DataRow In dt.Rows
                        fila("Descripcion") = $"{fila("CodInmueble")} - {fila("DireccionInmueble")}"
                    Next

                    cmbInmueble.DataSource = dt
                    cmbInmueble.DisplayMember = "Descripcion"
                    cmbInmueble.ValueMember = "CodInmueble"
                    cmbInmueble.SelectedIndex = -1
                End Using
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar inmuebles: " & ex.Message)
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Not ValidarCampos() Then Return

        Dim codMejora As String = txtCodMejora.Text.Trim()
        Dim codInmueble As String = cmbInmueble.SelectedValue.ToString()
        Dim fechaMejora As Date = dtpFecha.Value.Date

        Dim monto As Decimal
        Decimal.TryParse(txtMonto.Text.Trim(), monto)

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Using cmd As New SqlCommand("SP_RegistrarMejoraInmueble", cn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CodMejora", codMejora)
                    cmd.Parameters.AddWithValue("@CodInmueble", codInmueble)
                    cmd.Parameters.AddWithValue("@FechaMejora", fechaMejora)
                    cmd.Parameters.AddWithValue("@MontoInversion", monto)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MostrarOk("Mejora registrada correctamente.")
            LimpiarCampos()
        Catch ex As Exception
            MostrarError("Error al registrar la mejora: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarCampos()
        MostrarOk("Formulario limpiado.")
    End Sub

    Private Sub LimpiarCampos()
        txtCodMejora.Clear()
        cmbInmueble.SelectedIndex = -1
        dtpFecha.Value = DateTime.Today
        txtMonto.Clear()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtCodMejora.Text) Then
            MostrarError("El código de mejora es obligatorio.")
            Return False
        End If

        If cmbInmueble.SelectedIndex < 0 Then
            MostrarError("Selecciona el inmueble.")
            Return False
        End If

        Dim dummy As Decimal
        If Not Decimal.TryParse(txtMonto.Text.Trim(), dummy) Then
            MostrarError("El monto debe ser un número válido (ej: 1500.00).")
            Return False
        End If

        Return True
    End Function

    Private Sub MostrarOk(msg As String)
        lblStatus.ForeColor = Color.FromArgb(30, 130, 70)
        lblStatus.Text = "✔ " & msg
    End Sub

    Private Sub MostrarError(msg As String)
        lblStatus.ForeColor = Color.FromArgb(180, 40, 40)
        lblStatus.Text = "✖ " & msg
    End Sub

End Class
