Imports MySql.Data.MySqlClient

Public Class EspecialidadDAO
    Dim conexion As New Conexion()

    Public Function ObtenerTodas() As List(Of Especialidad)
        Dim lista As New List(Of Especialidad)
        Dim query As String = "SELECT * FROM especialidad"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lista.Add(New Especialidad With {
                                .Id = reader("id"),
                                .Descripcion = reader("descripcion").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener especialidades: " & ex.Message)
        End Try

        Return lista
    End Function

    Public Function Insertar(especialidad As Especialidad) As Boolean
        Dim query As String = "INSERT INTO especialidad (descripcion) VALUES (@descripcion)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar especialidad: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(especialidad As Especialidad) As Boolean
        Dim query As String = "UPDATE especialidad SET descripcion = @descripcion WHERE id = @id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", especialidad.Descripcion)
                    cmd.Parameters.AddWithValue("@id", especialidad.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar especialidad: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM especialidad WHERE id = @id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar especialidad: " & ex.Message)
            Return False
        End Try
    End Function

End Class
