Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class frmUsuarios
    Dim conexion As New Conexion()
    Dim usuarioDAO As New UsuarioDAO()

    'CRUD DE USUARIOS
    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        '  Validar campos antes de continuar   
        If Not ValidarCampos() Then Exit Sub

        Dim nombre As String = txt_nombre.Text.Trim()
        Dim correo As String = txt_correo.Text.Trim()
        Dim password As String = txt_password.Text.Trim()
        Dim tipoUsuario As String = cbo_tipoUsuario.Text.Trim()

        If String.IsNullOrEmpty(nombre) OrElse String.IsNullOrEmpty(correo) OrElse String.IsNullOrEmpty(password) OrElse String.IsNullOrEmpty(tipoUsuario) Then
            MessageBox.Show("Por favor, complete todos los campos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim passwordHash As String = HashSHA256(password)

        Dim usuario As New Usuario With {
            .Nombre = nombre,
            .Correo = correo,
            .Password = passwordHash,
            .TipoUsuario = tipoUsuario
        }

        Try
            Dim exito = usuarioDAO.Insertar(usuario)
            If exito Then
                MessageBox.Show("Usuario registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarUsuarios()
            Else
                MessageBox.Show("No se pudo registrar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar usuario: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click
        '  Validar campos antes de continuar   
        If Not ValidarCampos() Then Exit Sub

        Dim idUsuario As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idUsuario) Then
            MessageBox.Show("Seleccione un usuario válido para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim nombre As String = txt_nombre.Text.Trim()
        Dim correo As String = txt_correo.Text.Trim()
        Dim password As String = txt_password.Text.Trim()
        Dim tipoUsuario As String = cbo_tipoUsuario.Text.Trim()

        If String.IsNullOrEmpty(nombre) OrElse String.IsNullOrEmpty(correo) OrElse String.IsNullOrEmpty(tipoUsuario) Then
            MessageBox.Show("Por favor, complete todos los campos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim passwordHash As String = If(String.IsNullOrEmpty(password), Nothing, HashSHA256(password))

        Dim usuario As New Usuario With {
            .Id = idUsuario,
            .Nombre = nombre,
            .Correo = correo,
            .Password = passwordHash,
            .TipoUsuario = tipoUsuario
        }

        Try
            Dim exito = usuarioDAO.Actualizar(usuario)
            If exito Then
                MessageBox.Show("Usuario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarUsuarios()
            Else
                MessageBox.Show("No se pudo actualizar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar usuario: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idUsuario As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idUsuario) Then
            MessageBox.Show("Seleccione un usuario válido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = usuarioDAO.Eliminar(idUsuario)
            If exito Then
                MessageBox.Show("Usuario eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarUsuarios()
            Else
                MessageBox.Show("No se pudo eliminar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar usuario: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function HashSHA256(texto As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Sub LimpiarCampos()
        txt_nombre.Clear()
        txt_correo.Clear()
        txt_password.Clear()
        cbo_tipoUsuario.SelectedIndex = -1
        lbl_id.Text = ""
        txt_nombre.Focus()
    End Sub
    Private Sub frmUsuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'MANDAR A LLAMAR AL METODO QUE CARGA LOS DATOS
        cargarUsuarios()
        ttpUsuarios.SetToolTip(txt_nombre, "Ingrese el nombre completo del usuario.")
        ttpUsuarios.SetToolTip(txt_correo, "Debe ingresar un correo válido.")
        ttpUsuarios.SetToolTip(txt_password, "Mínimo 6 caracteres, se recomienda usar símbolos.")
        ttpUsuarios.SetToolTip(cbo_tipoUsuario, "Seleccione el rol: Administrador, Doctor, etc.")
    End Sub
    Sub cargarUsuarios()
        Try
            'ANTES DE REALIZAR EL INSERT  HACE U SELECT, SE TRAEN EL ULTIMO ID Y LE SUMAN 1
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT * FROM vista_usuarios"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            ' Asignar el DataTable a un DataGridView o similar para mostrar los datos
            dgv_Usuarios.DataSource = dt
            dgv_Usuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Usuarios.AutoResizeColumns()
            dgv_Usuarios.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los usuarios: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgv_Usuarios_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Usuarios.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Usuarios.Rows(e.RowIndex)
            Dim usuariosID As Integer = Convert.ToInt32(row.Cells("ID").Value) ' Asegúrate de que "id" es el nombre correcto de la columna
            lbl_id.Text = usuariosID.ToString()
            txt_nombre.Text = row.Cells("nombre").Value.ToString()
            txt_correo.Text = row.Cells("correo").Value.ToString()
            cbo_tipoUsuario.Text = row.Cells("Tipo Usuario").Value.ToString()

        End If
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        ErrorUsuarios.Clear()

        If String.IsNullOrWhiteSpace(txt_nombre.Text) Then
            ErrorUsuarios.SetError(txt_nombre, "Ingrese el nombre.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_correo.Text) Then
            ErrorUsuarios.SetError(txt_correo, "Ingrese el correo.")
            valido = False
        ElseIf Not txt_correo.Text.Contains("@") Then
            ErrorUsuarios.SetError(txt_correo, "Correo inválido.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_password.Text) Then
            ErrorUsuarios.SetError(txt_password, "Ingrese la contraseña.")
            valido = False
        End If

        If cbo_tipoUsuario.SelectedIndex = -1 Then
            ErrorUsuarios.SetError(cbo_tipoUsuario, "Seleccione el tipo de usuario.")
            valido = False
        End If

        Return valido
    End Function
End Class