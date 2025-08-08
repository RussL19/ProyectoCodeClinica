Imports MySql.Data.MySqlClient

Public Class UsuarioDAO
    Dim conexion As New Conexion()

    Public Function VerificarLogin(correo As String, passwordHash As String) As Usuario
        Dim usuario As Usuario = Nothing
        Dim query As String = "SELECT * FROM usuarios WHERE correo = @correo AND password = @password"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@correo", correo)
                    cmd.Parameters.AddWithValue("@password", passwordHash)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            usuario = New Usuario() With {
                                .Id = reader("id"),
                                .Nombre = reader("nombre").ToString(),
                                .Correo = reader("correo").ToString(),
                                .TipoUsuario = reader("tipo_usuario").ToString()
                            }
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error en el login: " & ex.Message)
        End Try

        Return usuario
    End Function

    Public Function Insertar(usuario As Usuario) As Boolean
        Dim query As String = "INSERT INTO usuarios (nombre, correo, password, tipo_usuario) VALUES (@nombre, @correo, @password, @tipo_usuario)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre)
                    cmd.Parameters.AddWithValue("@correo", usuario.Correo)
                    cmd.Parameters.AddWithValue("@password", usuario.Password)
                    cmd.Parameters.AddWithValue("@tipo_usuario", usuario.TipoUsuario)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(usuario As Usuario) As Boolean
        Dim query As String = If(usuario.Password IsNot Nothing,
            "UPDATE usuarios SET nombre=@nombre, correo=@correo, password=@password, tipo_usuario=@tipo_usuario WHERE id=@id",
            "UPDATE usuarios SET nombre=@nombre, correo=@correo, tipo_usuario=@tipo_usuario WHERE id=@id")
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre)
                    cmd.Parameters.AddWithValue("@correo", usuario.Correo)
                    cmd.Parameters.AddWithValue("@tipo_usuario", usuario.TipoUsuario)
                    cmd.Parameters.AddWithValue("@id", usuario.Id)
                    If usuario.Password IsNot Nothing Then
                        cmd.Parameters.AddWithValue("@password", usuario.Password)
                    End If
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM usuarios WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar usuario: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function ObtenerPersonaIdPorUsuarioId(usuarioId As Integer) As Integer
        Dim personaId As Integer = -1
        Dim query As String = "SELECT id FROM persona WHERE usuarios_id = @usuarioId"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@usuarioId", usuarioId)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            personaId = Convert.ToInt32(reader("id"))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener Persona ID: " & ex.Message)
        End Try

        Return personaId
    End Function



End Class
