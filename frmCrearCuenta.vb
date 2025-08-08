Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

Public Class frmCrearCuenta
    Dim conexion As New Conexion()


    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Dim nombre As String = txtnombre.Text.Trim()
        Dim correo As String = txt_correo.Text.Trim()
        Dim password As String = txt_password.Text.Trim()
        Dim tipo_usuario As String = cbo_tipoUsuario.Text.Trim()

        ' Validaciones básicas
        If String.IsNullOrEmpty(nombre) OrElse String.IsNullOrEmpty(password) OrElse String.IsNullOrEmpty(correo) OrElse String.IsNullOrEmpty(tipo_usuario) Then
            MessageBox.Show("Por favor, ingrese un nombre de usuario y una contraseña.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ErrorCrearCuenta.SetError(txtnombre, "Ingrese el nombre de usuario.")
            ErrorCrearCuenta.SetError(txt_correo, "Ingrese el correo.")
            ErrorCrearCuenta.SetError(txt_password, "Ingrese la contraseña.")
            ErrorCrearCuenta.SetError(cbo_tipoUsuario, "Seleccione Paciente por favor.")
            Return ' Salir del sub si los campos están vacíos
        End If

        Try
            Dim conn = conexion.Abrir()
            Dim insertQuery As String = "INSERT INTO usuarios (nombre, correo, password, tipo_usuario) VALUES (@nombre,@correo, @password,@tipo_usuario)"
            Using command As New MySqlCommand(insertQuery, conn)
                ' Añadir parámetros para evitar inyección SQL
                command.Parameters.AddWithValue("@nombre", nombre)
                command.Parameters.AddWithValue("@correo", correo)
                command.Parameters.AddWithValue("@password", Hashsha256(password))
                command.Parameters.AddWithValue("@tipo_usuario", tipo_usuario) ' ¡Recordatorio: en una app real, hashea las contraseñas!

                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Usuario '" & nombre & "' registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' Opcional: Limpiar los campos después de un registro exitoso
                    txt_correo.Clear()
                    txtnombre.Clear()
                    cbo_tipoUsuario.SelectedIndex = -1
                    txt_password.Clear()
                    txtnombre.Focus() ' Poner el foco en el campo de usuario
                Else
                    MessageBox.Show("No se pudo registrar el usuario. Inténtelo de nuevo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As MySqlException
            MessageBox.Show("Error de base de datos al registrar usuario: " & ex.Message, "Error MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmLogin.Show()
        Me.Close()
    End Sub
    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub frmCrearCuenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ttpCrearCuenta.SetToolTip(txtnombre, "Ingrese el nombre de usuario.")
        ttpCrearCuenta.SetToolTip(txt_correo, "Ingrese el correo.")
        ttpCrearCuenta.SetToolTip(txt_password, "Ingrese la contraseña.")
        ttpCrearCuenta.SetToolTip(cbo_tipoUsuario, "Seleccione Paciente por favor.")
    End Sub

End Class
