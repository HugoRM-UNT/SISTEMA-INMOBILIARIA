Imports System.Data.SqlClient

Public Class GestionLegal

    Private ReadOnly _connStr As String = "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub GestionLegal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using cn As New SqlConnection(_connStr)
                Dim query As String = "SELECT CodInmueble, (CodInmueble + ' - ' + DireccionInmueble) AS Descripcion FROM INMUEBLE_5NF"
                Dim da As New SqlDataAdapter(query, cn)
                Dim dt As New DataTable()
                da.Fill(dt)

                cmbInmueble.DataSource = dt
                cmbInmueble.DisplayMember = "Descripcion"
                cmbInmueble.ValueMember = "CodInmueble"
                cmbInmueble.SelectedIndex = -1
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar la lista de inmuebles: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If cmbInmueble.SelectedIndex < 0 Then
            MessageBox.Show("Por favor seleccione un inmueble.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim codInmueble As String = Convert.ToString(cmbInmueble.SelectedValue)

        Dim nuevoEstado As String = String.Empty
        If rbAprobado.Checked Then
            nuevoEstado = "Disponible"
        ElseIf rbRechazado.Checked Then
            nuevoEstado = "Observado"
        Else
            MessageBox.Show("Debe marcar si el estado es Aprobado o Rechazado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim observacion As String = txtObservacion.Text.Trim()

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Using cmd As New SqlCommand("SP_ActualizarEstadoInmueble", cn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CodInmueble", codInmueble)
                    cmd.Parameters.AddWithValue("@NuevoEstado", nuevoEstado)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show($"¡Auditoría guardada con éxito!{vbCrLf}{vbCrLf}El inmueble {codInmueble} ahora está: {nuevoEstado}", "Gestión Legal", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txtObservacion.Clear()
            chkDocumentos.Checked = False
            chkLicencia.Checked = False
            chkRegistro.Checked = False
            rbAprobado.Checked = False
            rbRechazado.Checked = False
        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chkRegistro_CheckedChanged(sender As Object, e As EventArgs) Handles chkRegistro.CheckedChanged
    End Sub

End Class
