Imports MySql.Data.MySqlClient

Public Class DoctorDAO
    Dim conexion As New Conexion()

    Public Function ObtenerTodos() As List(Of Doctor)
        Dim lista As New List(Of Doctor)
        Dim query As String = "SELECT * FROM doctor"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lista.Add(New Doctor With {
                                .Id = reader("id"),
                                .Identificacion = reader("identificacion").ToString(),
                                .NombreCompleto = reader("nombre_completo").ToString(),
                                .Apellidos = reader("apellidos").ToString(),
                                .Direccion = reader("direccion").ToString(),
                                .Telefono = reader("telefono").ToString(),
                                .Correo = reader("correo").ToString(),
                                .EspecialidadId = reader("especialidad_id")
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener doctores: " & ex.Message)
        End Try

        Return lista
    End Function


    Public Function Insertar(doctor As Doctor) As Boolean
        Dim query As String = "INSERT INTO doctor (identificacion, nombre_completo, apellidos, direccion, telefono, correo, edad, sexo, usuarios_id, especialidad_id) " &
                              "VALUES (@identificacion, @nombre_completo, @apellidos, @direccion, @telefono, @correo, @edad, @sexo, @usuarios_id, @especialidad_id)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", doctor.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", doctor.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", doctor.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", doctor.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", doctor.Telefono)
                    cmd.Parameters.AddWithValue("@correo", doctor.Correo)
                    cmd.Parameters.AddWithValue("@edad", doctor.Edad)
                    cmd.Parameters.AddWithValue("@sexo", doctor.Sexo)
                    cmd.Parameters.AddWithValue("@usuarios_id", doctor.UsuariosId)
                    cmd.Parameters.AddWithValue("@especialidad_id", doctor.EspecialidadId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar doctor: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(doctor As Doctor) As Boolean
        Dim query As String = "UPDATE doctor SET identificacion=@identificacion, nombre_completo=@nombre_completo, apellidos=@apellidos, direccion=@direccion, telefono=@telefono, correo=@correo, edad=@edad, sexo=@sexo, usuarios_id=@usuarios_id, especialidad_id=@especialidad_id WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", doctor.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", doctor.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", doctor.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", doctor.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", doctor.Telefono)
                    cmd.Parameters.AddWithValue("@correo", doctor.Correo)
                    cmd.Parameters.AddWithValue("@edad", doctor.Edad)
                    cmd.Parameters.AddWithValue("@sexo", doctor.Sexo)
                    cmd.Parameters.AddWithValue("@usuarios_id", doctor.UsuariosId)
                    cmd.Parameters.AddWithValue("@especialidad_id", doctor.EspecialidadId)
                    cmd.Parameters.AddWithValue("@id", doctor.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar doctor: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM doctor WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar doctor: " & ex.Message)
            Return False
        End Try
    End Function
End Class
