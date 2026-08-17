Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Public Class Inmueble
    Inherits Form

    ' ══════════════════════════════════════════════════════════════════════════
    ' Conexión
    ' ══════════════════════════════════════════════════════════════════════════
    Private ReadOnly _connStr As String =
        "Server=localhost;Database=BD_INMOBILIARIA_DON_PEDRO_5NF;Integrated Security=True;"

    ' Modo de operación
    Private Enum Modo
        Nuevo
        Edicion
    End Enum

    Private _modo As Modo = Modo.Nuevo

    ' Ruta del documento adjunto (NOTA: no existe columna en la BD actual
    ' para persistir esto; se mantiene en UI por diseño, pero no se guarda).
    Private _rutaDocumento As String = String.Empty

    ' ══════════════════════════════════════════════════════════════════════════
    Public Sub New()
        InitializeComponent()
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' LOAD
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub Inmueble_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarTiposInmueble()
        CargarEstados()
        EstablecerModo(Modo.Nuevo)
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' Cargar combos
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub CargarTiposInmueble()
        ' TIPO_INMUEBLE_5NF solo tiene la columna [TipoInmueble] (nvarchar, PK).
        ' No existe CodTipoInmueble ni NombreTipo en el esquema real.
        Try
            Using cn As New SqlConnection(_connStr)
                Using cmd As New SqlCommand("SELECT TipoInmueble FROM TIPO_INMUEBLE_5NF ORDER BY TipoInmueble", cn)
                    cn.Open()
                    Dim dt As New DataTable()
                    dt.Load(cmd.ExecuteReader())

                    cmbTipoInmueble.DataSource = dt
                    cmbTipoInmueble.DisplayMember = "TipoInmueble"
                    cmbTipoInmueble.ValueMember = "TipoInmueble"
                    cmbTipoInmueble.SelectedIndex = -1
                End Using
            End Using
        Catch ex As Exception
            MostrarError("Error al cargar tipos de inmueble: " & ex.Message)
        End Try
    End Sub



    Private Sub CargarEstados()
        ' Estados fijos según el dominio del negocio
        cmbEstado.Items.Clear()
        cmbEstado.Items.AddRange(New Object() {"Disponible", "Alquilado", "Vendido"})
        cmbEstado.SelectedIndex = 0
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' BUSCAR
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Dim cod As String = txtBuscarCod.Text.Trim()
        If String.IsNullOrEmpty(cod) Then
            MostrarError("Ingresa un código de inmueble para buscar.")
            Return
        End If

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()

                ' Todo lo que necesitamos vive en INMUEBLE_5NF; no hay
                ' tabla DATOS_TECNICOS_5NF en el esquema real.
                Const sql As String = "
                    SELECT CodInmueble,
                           TipoInmueble,
                           DireccionInmueble,
                           ValorInmueble,
                           CostoInmueble,
                           PrecioVentaInmueble,
                           EstadoInmueble
                    FROM   INMUEBLE_5NF
                    WHERE  CodInmueble = @Cod"

                Using cmd As New SqlCommand(sql, cn)
                    cmd.Parameters.AddWithValue("@Cod", cod)
                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MostrarError($"No existe ningún inmueble con código '{cod}'.")
                            LimpiarCampos()
                            Return
                        End If

                        txtCodInmueble.Text = rd("CodInmueble").ToString()
                        cmbTipoInmueble.Text = rd("TipoInmueble").ToString()
                        txtDireccion.Text = rd("DireccionInmueble").ToString()
                        txtPrecio.Text = If(rd("PrecioVentaInmueble") Is DBNull.Value,
                                             String.Empty,
                                             rd("PrecioVentaInmueble").ToString())
                        cmbEstado.Text = If(rd("EstadoInmueble") IsNot DBNull.Value, rd("EstadoInmueble").ToString(), String.Empty)
                        _rutaDocumento = String.Empty
                        lblDocumento.Text = "Sin documento adjunto"
                    End Using
                End Using
            End Using
            CargarTotalMejoras(cod)
            EstablecerModo(Modo.Edicion)
            MostrarOk("Inmueble encontrado.")
        Catch ex As Exception
            MostrarError("Error al buscar: " & ex.Message)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' ADJUNTAR DOCUMENTO
    ' (UI funcional, pero la ruta no se persiste: no hay columna en la BD)
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub btnAdjuntar_Click(sender As Object, e As EventArgs) Handles btnAdjuntar.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "Seleccionar documento del inmueble"
            dlg.Filter = "Documentos|*.pdf;*.docx;*.doc;*.jpg;*.jpeg;*.png|Todos|*.*"
            If dlg.ShowDialog() = DialogResult.OK Then
                _rutaDocumento = dlg.FileName
                lblDocumento.Text = Path.GetFileName(_rutaDocumento)
                MostrarOk("Documento seleccionado: " & lblDocumento.Text &
                          " (no se guarda aún; falta columna en la BD)")
            End If
        End Using
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' GUARDAR  (INSERT o UPDATE transaccional sobre INMUEBLE_5NF)
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Return

        Dim codInmueble As String = txtCodInmueble.Text.Trim()
        Dim tipoInmueble As String = If(cmbTipoInmueble.SelectedValue IsNot Nothing,
                                         cmbTipoInmueble.SelectedValue.ToString(),
                                         cmbTipoInmueble.Text.Trim())
        Dim direccion As String = txtDireccion.Text.Trim()
        Dim estado As String = cmbEstado.Text.Trim()

        Dim precioVenta As Decimal
        Decimal.TryParse(txtPrecio.Text.Trim(), precioVenta)

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Using tx = cn.BeginTransaction()
                    Try
                        If _modo = Modo.Nuevo Then
                            EjecutarCmd(cn, tx,
                                "INSERT INTO INMUEBLE_5NF
                                     (CodInmueble, TipoInmueble, DireccionInmueble,
                                      PrecioVentaInmueble, EstadoInmueble)
                                 VALUES
                                     (@Cod, @Tipo, @Dir, @Precio, @Estado)",
                                "@Cod", codInmueble,
                                "@Tipo", tipoInmueble,
                                "@Dir", direccion,
                                "@Precio", precioVenta,
                                "@Estado", estado)
                        Else
                            EjecutarCmd(cn, tx,
                                "UPDATE INMUEBLE_5NF
                                 SET TipoInmueble       = @Tipo,
                                     DireccionInmueble   = @Dir,
                                     PrecioVentaInmueble = @Precio,
                                     EstadoInmueble      = @Estado
                                 WHERE CodInmueble = @Cod",
                                "@Cod", codInmueble,
                                "@Tipo", tipoInmueble,
                                "@Dir", direccion,
                                "@Precio", precioVenta,
                                "@Estado", estado)
                        End If

                        tx.Commit()
                        EstablecerModo(Modo.Edicion)
                        MostrarOk(If(_modo = Modo.Nuevo,
                                     "Inmueble registrado correctamente.",
                                     "Inmueble actualizado correctamente."))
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

    ' ══════════════════════════════════════════════════════════════════════════
    ' ELIMINAR
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim cod As String = txtCodInmueble.Text.Trim()
        If String.IsNullOrEmpty(cod) Then Return

        Dim res = MessageBox.Show(
            $"¿Eliminar el inmueble '{cod}'?",
            "Confirmar eliminación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning)

        If res <> DialogResult.Yes Then Return

        Try
            Using cn As New SqlConnection(_connStr)
                cn.Open()
                Using tx = cn.BeginTransaction()
                    Try
                        EjecutarCmd(cn, tx,
                            "DELETE FROM INMUEBLE_5NF WHERE CodInmueble = @Cod",
                            "@Cod", cod)
                        tx.Commit()
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            LimpiarCampos()
            EstablecerModo(Modo.Nuevo)
            MostrarOk("Inmueble eliminado correctamente.")
        Catch ex As Exception
            MostrarError("Error al eliminar: " & ex.Message)
        End Try
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' LIMPIAR
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos()
        EstablecerModo(Modo.Nuevo)
        MostrarOk("Formulario limpiado.")
    End Sub

    ' ══════════════════════════════════════════════════════════════════════════
    ' Helpers — DB
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub EjecutarCmd(cn As SqlConnection, tx As SqlTransaction,
        sql As String, ParamArray pars() As Object)
        Using cmd As New SqlCommand(sql, cn, tx)
            If pars IsNot Nothing AndAlso pars.Length > 0 Then
                Dim i As Integer = 0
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

    ' ══════════════════════════════════════════════════════════════════════════
    ' Helpers — UI
    ' ══════════════════════════════════════════════════════════════════════════
    Private Sub EstablecerModo(modo As Modo)
        _modo = modo
        Dim esEdicion As Boolean = (modo = Modo.Edicion)
        txtCodInmueble.ReadOnly = esEdicion
        txtCodInmueble.BackColor = If(esEdicion,
                                       Color.FromArgb(230, 234, 240),
                                       Color.White)
        btnEliminar.Enabled = esEdicion
    End Sub
    Private Sub CargarTotalMejoras(codInmueble As String)
        Try
            Using cn As New SqlConnection(_connStr)
                Using cmd As New SqlCommand("SELECT dbo.FN_TotalMejorasInmueble(@Cod)", cn)
                    cmd.Parameters.AddWithValue("@Cod", codInmueble)
                    cn.Open()
                    Dim total = cmd.ExecuteScalar()
                    Dim monto As Decimal = If(total Is DBNull.Value, 0D, Convert.ToDecimal(total))
                    lblTotalMejoras.Text = "Total invertido en mejoras: S/ " & monto.ToString("N2", Globalization.CultureInfo.InvariantCulture)
                End Using
            End Using
        Catch ex As Exception
            lblTotalMejoras.Text = "Total invertido en mejoras: S/ 0.00"
        End Try
    End Sub
    Private Sub LimpiarCampos()
        txtBuscarCod.Clear()
        txtCodInmueble.Clear()
        txtDireccion.Clear()
        txtPrecio.Clear()
        cmbTipoInmueble.SelectedIndex = -1
        cmbEstado.SelectedIndex = 0
        _rutaDocumento = String.Empty
        lblDocumento.Text = "Sin documento adjunto"
        lblTotalMejoras.Text = "Total invertido en mejoras: S/ 0.00"
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txtCodInmueble.Text) Then
            MostrarError("El código de inmueble es obligatorio.")
            Return False
        End If

        If cmbTipoInmueble.SelectedIndex < 0 AndAlso String.IsNullOrWhiteSpace(cmbTipoInmueble.Text) Then
            MostrarError("Selecciona el tipo de inmueble.")
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtDireccion.Text) Then
            MostrarError("La dirección es obligatoria.")
            Return False
        End If

        Dim dummy As Decimal
        If Not Decimal.TryParse(txtPrecio.Text.Trim(), dummy) Then
            MostrarError("El precio debe ser un número válido (ej: 250000.00).")
            Return False
        End If

        ' txtArea / txtHabitaciones / cmbPropietario no se validan como obligatorios
        ' porque actualmente no se persisten (no existe columna en la BD).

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

    Private Sub lblStatus_Click(sender As Object, e As EventArgs) Handles lblStatus.Click

    End Sub

    Private Sub btnMejora_Click(sender As Object, e As EventArgs) Handles btnMejora.Click
        Dim frmMejoras As New Mejoras()
        frmMejoras.ShowDialog()
    End Sub
End Class
