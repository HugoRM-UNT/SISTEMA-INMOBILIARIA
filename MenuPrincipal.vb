Imports System
Imports System.Windows.Forms

Public Class MenuPrincipal
    Inherits Form

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub MenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' La imagen se asigna aquí (y no en el Designer) para que el diseñador
        ' visual no falle si el recurso 'dp2' todavía no existe en My.Resources.
        Try
            pictureBox1.Image = My.Resources.Resources.dp2
        Catch ex As Exception
            ' Si el recurso aún no está agregado, simplemente no se muestra imagen
            ' en vez de romper la carga del formulario.
        End Try
    End Sub

    Private Sub label1_Click(sender As Object, e As EventArgs) Handles label1.Click

    End Sub

    Private Sub button1_Click(sender As Object, e As EventArgs) Handles btnPersonas.Click
        Dim frmPersona As New Persona()
        frmPersona.ShowDialog()
    End Sub

    Private Sub button2_Click(sender As Object, e As EventArgs) Handles btnOperaciones.Click
        Dim frmOperacion As New Operacion()
        frmOperacion.ShowDialog()
    End Sub

    Private Sub button3_Click(sender As Object, e As EventArgs) Handles btnLegal.Click
        Dim frmLegal As New GestionLegal()
        frmLegal.ShowDialog()
    End Sub

    Private Sub button4_Click(sender As Object, e As EventArgs) Handles btnAdmin.Click
        Dim frmAdmin As New AdministracionReportes()
        frmAdmin.ShowDialog()
    End Sub

    Private Sub pictureBox1_Click(sender As Object, e As EventArgs) Handles pictureBox1.Click

    End Sub

    Private Sub btnInmuebles_Click(sender As Object, e As EventArgs) Handles btnInmuebles.Click
        Dim frmInmueble As New Inmueble()
        frmInmueble.ShowDialog()
    End Sub
End Class