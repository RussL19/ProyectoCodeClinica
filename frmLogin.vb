Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Utilities



Public Class frmLogin
    Inherits Form
    Dim conexion As New Conexion()
    Dim usuarioDAO As New UsuarioDAO()

    Private Sub btnCrearCuenta_Click(sender As Object, e As EventArgs) Handles btnCrearCuenta.Click
        frmCrearCuenta.Show()
        Me.Hide()
    End Sub

    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        Dim correo As String = txt_correo.Text.Trim()
        Dim password As String = txt_password.Text.Trim()

        If String.IsNullOrEmpty(correo) Or String.IsNullOrEmpty(password) Then
            MessageBox.Show("Por favor, ingrese correo y contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorLogin.SetError(txt_correo, "Ingrese el correo.")
            ErrorLogin.SetError(txt_password, "Ingrese la contraseña.")
            Return
        End If

        Dim hashContrasena As String = HashSHA256(password)

        ' DAO para verificar login
        Dim usuarioLogueado As Usuario = usuarioDAO.VerificarLogin(correo, hashContrasena)

        ' Guardamos el usuario en la sesión
        If usuarioLogueado IsNot Nothing Then
            Sesion.UsuarioActual = usuarioLogueado
            Sesion.PersonaId = usuarioDAO.ObtenerPersonaIdPorUsuarioId(usuarioLogueado.Id)
            frmDashboard.Show()
            Me.Hide()
            LimpiarCampos()
        Else
            MessageBox.Show("Correo o contraseña incorrecta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Sub LimpiarCampos()
        txt_correo.Clear()
        txt_password.Clear()
        txt_correo.Focus()
    End Sub

    'Contraseña SHA256
    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ttpLogin.SetToolTip(txt_correo, "Ingrese el correo.")
        ttpLogin.SetToolTip(txt_password, "Ingrese la contraseña.")
    End Sub
End Class

Public Class Sesion
    Public Shared UsuarioActual As Usuario
    Public Shared PersonaId As Integer
End Class
