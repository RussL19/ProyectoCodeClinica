Imports MySql.Data.MySqlClient

Public Class TratamientoDAO
    Dim conexion As New Conexion()

    Public Function ObtenerTodos() As List(Of Tratamiento)
        Dim lista As New List(Of Tratamiento)
        Dim query As String = "SELECT * FROM tratamiento"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lista.Add(New Tratamiento With {
                                .Id = reader("id"),
                                .Descripcion = reader("descripcion").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener tratamientos: " & ex.Message)
        End Try

        Return lista
    End Function

    Public Function Insertar(tratamiento As Tratamiento) As Boolean
        Dim query As String = "INSERT INTO tratamiento (descripcion) VALUES (@descripcion)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", tratamiento.Descripcion)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar tratamiento: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(tratamiento As Tratamiento) As Boolean
        Dim query As String = "UPDATE tratamiento SET descripcion=@descripcion WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@descripcion", tratamiento.Descripcion)
                    cmd.Parameters.AddWithValue("@id", tratamiento.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar tratamiento: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM tratamiento WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar tratamiento: " & ex.Message)
            Return False
        End Try
    End Function

End Class
