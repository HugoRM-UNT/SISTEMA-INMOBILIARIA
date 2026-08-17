Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Partial Class Persona
    Inherits Form

    Private ReadOnly _connStr As String = "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"

    Private Enum Modo
        Nuevo
        Edicion
    End Enum

    Private _modo As Modo = Modo.Nuevo

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs)
        CargarTiposPersona()
        EstablecerModo(Modo.Nuevo)
    End Sub

    Private Sub CargarTiposPersona()
        Try
            Using cn = New SqlConnection(_connStr)
                Using cmd = New SqlCommand("SELECT TipoPersona FROM TIPO_PERSONA_5NF ORDER BY TipoPersona", cn)
                    cn.Open()
                    Dim dt As New DataTable()
                    dt.Load(cmd.ExecuteReader())

                    cmbTipoPersona.DataSource = dt
                    cmbTipoPersona.DisplayMember = "TipoPersona"
                    cmbTipoPersona.ValueMember = "TipoPersona"
                    cmbTipoPersona.SelectedIndex = -1
                End Using
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar tipos de persona: " & ex.Message)
        End Try
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs)
        Dim cod = txtBuscarDni.Text.Trim()
        If String.IsNullOrEmpty(cod) Then
            MostrarError("Ingresa un código de persona para buscar.")
            Return
        End If

        Try
            Using cn = New SqlConnection(_connStr)
                cn.Open()

                Dim sqlPersona As String = "SELECT CodPersona, TipoPersona, DatosPersonales, DireccionPersona, FirmaPersona FROM PERSONA_5NF WHERE CodPersona = @Cod"
                Using cmd = New SqlCommand(sqlPersona, cn)
                    cmd.Parameters.AddWithValue("@Cod", cod)
                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MostrarError($"No existe ninguna persona con código '{cod}'.")
                            LimpiarCampos()
                            Return
                        End If

                        txtCodPersona.Text = rd("CodPersona").ToString()
                        txtNombres.Text = rd("DatosPersonales").ToString()
                        txtDireccion.Text = rd("DireccionPersona").ToString()
                        txtFirma.Text = rd("FirmaPersona").ToString()
                        cmbTipoPersona.SelectedValue = rd("TipoPersona").ToString()
                    End Using
                End Using

                chkCliente.Checked = ExisteEnTabla(cn, "SELECT COUNT(*) FROM CLIENTE_5NF WHERE CodPersona = @Cod", cod)
                chkPropietario.Checked = ExisteEnTabla(cn, "SELECT COUNT(*) FROM PROPIETARIO_5NF WHERE CodPersona = @Cod", cod)
            End Using

            EstablecerModo(Modo.Edicion)
            MostrarOk("Persona encontrada.")
        Catch ex As Exception
            MostrarError("Error al buscar: " & ex.Message)
        End Try
    End Sub

    Private Function ExisteEnTabla(cn As SqlConnection, sql As String, cod As String) As Boolean
        Using cmd = New SqlCommand(sql, cn)
            cmd.Parameters.AddWithValue("@Cod", cod)
            Return CInt(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Not ValidarCampos() Then Return

        Dim codPersona = txtCodPersona.Text.Trim()
        Dim datos = txtNombres.Text.Trim()
        Dim direccion = txtDireccion.Text.Trim()
        Dim firma = txtFirma.Text.Trim()
        Dim tipoPersona = If(cmbTipoPersona.SelectedValue IsNot Nothing, cmbTipoPersona.SelectedValue.ToString(), "")

        Try
            Using cn = New SqlConnection(_connStr)
                cn.Open()
                Using tx = cn.BeginTransaction()
                    Try
                        If _modo = Modo.Nuevo Then
                            InsertarPersona(cn, tx, codPersona, tipoPersona, datos, direccion, firma)
                        Else
                            ActualizarPersona(cn, tx, codPersona, tipoPersona, datos, direccion, firma)
                        End If

                        Dim esCliente = chkCliente.Checked
                        Dim yaEsCliente = ExisteEnTabla(cn, tx, "SELECT COUNT(*) FROM CLIENTE_5NF WHERE CodPersona = @Cod", codPersona)

                        If esCliente AndAlso Not yaEsCliente Then
                            Dim codCliente = GenerarCodigo(cn, tx, "CLIENTE_5NF", "CodCliente", "CLI")
                            EjecutarCmd(cn, tx, "INSERT INTO CLIENTE_5NF(CodCliente, CodPersona) VALUES(@Cod, @Per)", "@Cod", codCliente, "@Per", codPersona)
                        ElseIf Not esCliente AndAlso yaEsCliente Then
                            EjecutarCmd(cn, tx, "DELETE FROM CLIENTE_5NF WHERE CodPersona = @Per", "@Per", codPersona)
                        End If

                        Dim esPropietario = chkPropietario.Checked
                        Dim yaEsPropietario = ExisteEnTabla(cn, tx, "SELECT COUNT(*) FROM PROPIETARIO_5NF WHERE CodPersona = @Cod", codPersona)

                        If esPropietario AndAlso Not yaEsPropietario Then
                            Dim codProp = GenerarCodigo(cn, tx, "PROPIETARIO_5NF", "CodPropietario", "PROP")
                            EjecutarCmd(cn, tx, "INSERT INTO PROPIETARIO_5NF(CodPropietario, CodPersona) VALUES(@Cod, @Per)", "@Cod", codProp, "@Per", codPersona)
                        ElseIf Not esPropietario AndAlso yaEsPropietario Then
                            EjecutarCmd(cn, tx, "DELETE FROM PROPIETARIO_5NF WHERE CodPersona = @Per", "@Per", codPersona)
                        End If

                        tx.Commit()
                        EstablecerModo(Modo.Edicion)
                        MostrarOk(If(_modo = Modo.Nuevo, "Persona registrada correctamente.", "Persona actualizada correctamente."))
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MostrarError("Error al guardar: " & ex.Message)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs)
        Dim cod = txtCodPersona.Text.Trim()
        If String.IsNullOrEmpty(cod) Then Return

        Dim res = MessageBox.Show($"¿Eliminar a '{txtNombres.Text}' ({cod})?{vbCrLf}{vbCrLf}Esta acción eliminará también sus roles de Cliente y/o Propietario.", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If res <> DialogResult.Yes Then Return

        Try
            Using cn = New SqlConnection(_connStr)
                cn.Open()
                Using tx = cn.BeginTransaction()
                    Try
                        EjecutarCmd(cn, tx, "DELETE FROM CLIENTE_5NF    WHERE CodPersona = @Cod", "@Cod", cod)
                        EjecutarCmd(cn, tx, "DELETE FROM PROPIETARIO_5NF WHERE CodPersona = @Cod", "@Cod", cod)
                        EjecutarCmd(cn, tx, "DELETE FROM PERSONA_5NF    WHERE CodPersona = @Cod", "@Cod", cod)
                        tx.Commit()
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            LimpiarCampos()
            EstablecerModo(Modo.Nuevo)
            MostrarOk("Persona eliminada.")
        Catch ex As Exception
            MostrarError("Error al eliminar: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        LimpiarCampos()
        EstablecerModo(Modo.Nuevo)
        lblStatus.Text = ""
        lblStatus.ForeColor = Color.FromArgb(80, 130, 80)
    End Sub

    Private Sub InsertarPersona(cn As SqlConnection, tx As SqlTransaction, cod As String, tipo As String, datos As String, dir As String, firma As String)
        Dim sql As String = "INSERT INTO PERSONA_5NF(CodPersona, TipoPersona, DatosPersonales, DireccionPersona, FirmaPersona) VALUES(@Cod, @Tipo, @Datos, @Dir, @Firma)"
        EjecutarCmd(cn, tx, sql, "@Cod", cod, "@Tipo", tipo, "@Datos", datos, "@Dir", If(String.IsNullOrEmpty(dir), CType(DBNull.Value, Object), dir), "@Firma", If(String.IsNullOrEmpty(firma), CType(DBNull.Value, Object), firma))
    End Sub

    Private Sub ActualizarPersona(cn As SqlConnection, tx As SqlTransaction, cod As String, tipo As String, datos As String, dir As String, firma As String)
        Dim sql As String = "UPDATE PERSONA_5NF SET TipoPersona = @Tipo, DatosPersonales = @Datos, DireccionPersona = @Dir, FirmaPersona = @Firma WHERE CodPersona = @Cod"
        EjecutarCmd(cn, tx, sql, "@Cod", cod, "@Tipo", tipo, "@Datos", datos, "@Dir", If(String.IsNullOrEmpty(dir), CType(DBNull.Value, Object), dir), "@Firma", If(String.IsNullOrEmpty(firma), CType(DBNull.Value, Object), firma))
    End Sub

    Private Function ExisteEnTabla(cn As SqlConnection, tx As SqlTransaction, sql As String, cod As String) As Boolean
        Using cmd = New SqlCommand(sql, cn, tx)
            cmd.Parameters.AddWithValue("@Cod", cod)
            Return CInt(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Private Function GenerarCodigo(cn As SqlConnection, tx As SqlTransaction, tabla As String, campoId As String, prefijo As String) As String
        Dim sql = $"SELECT ISNULL(MAX({campoId}), '') FROM [{tabla}] WHERE {campoId} LIKE @p"
        Using cmd As New SqlCommand(sql, cn, tx)
            cmd.Parameters.AddWithValue("@p", prefijo & "%")
            Dim obj = cmd.ExecuteScalar()
            Dim actual = If(obj Is DBNull.Value, String.Empty, Convert.ToString(obj))
            If String.IsNullOrEmpty(actual) Then
                Return prefijo & "001"
            End If
            Dim numParte = actual.Substring(prefijo.Length)
            Dim n = Integer.Parse(numParte) + 1
            Return prefijo & n.ToString().PadLeft(numParte.Length, "0"c)
        End Using
    End Function

    Private Sub EjecutarCmd(cn As SqlConnection, tx As SqlTransaction, sql As String, ParamArray pars() As Object)
        Using cmd = New SqlCommand(sql, cn, tx)
            If pars IsNot Nothing AndAlso pars.Length > 0 Then
                Dim i = 0
                While i < pars.Length - 1
                    Dim name = Convert.ToString(pars(i))
                    Dim val = pars(i + 1)
                    cmd.Parameters.AddWithValue(name, If(val Is Nothing, DBNull.Value, val))
                    i += 2
                End While
            End If
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub EstablecerModo(modo As Modo)
        _modo = modo
        Dim esEdicion = (modo = Modo.Edicion)
        txtCodPersona.ReadOnly = esEdicion
        txtCodPersona.BackColor = If(esEdicion, Color.FromArgb(230, 234, 240), Color.White)
        btnEliminar.Enabled = esEdicion
    End Sub

    Private Sub LimpiarCampos()
        txtBuscarDni.Clear()
        txtCodPersona.Clear()
        txtNombres.Clear()
        txtDireccion.Clear()
        txtFirma.Clear()
        cmbTipoPersona.SelectedIndex = -1
        chkCliente.Checked = False
        chkPropietario.Checked = False
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtCodPersona.Text) Then
            MostrarError("El campo Cód. Persona es obligatorio.")
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtNombres.Text) Then
            MostrarError("El campo Nombre completo es obligatorio.")
            Return False
        End If
        If cmbTipoPersona.SelectedIndex < 0 Then
            MostrarError("Selecciona el Tipo de Persona.")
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

    Private Sub pnlBody_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs)

    End Sub
End Class
