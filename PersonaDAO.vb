Imports MySql.Data.MySqlClient

Public Class PersonaDAO
    Dim conexion As New Conexion()

    Public Function ObtenerTodas() As List(Of Persona)
        Dim lista As New List(Of Persona)
        Dim query As String = "SELECT * FROM persona"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lista.Add(New Persona With {
                                .Id = reader("id"),
                                .Identificacion = reader("identificacion").ToString(),
                                .NombreCompleto = reader("nombre_completo").ToString(),
                                .Apellidos = reader("apellidos").ToString(),
                                .Direccion = reader("direccion").ToString(),
                                .Telefono = reader("telefono").ToString(),
                                .Correo = reader("correo").ToString(),
                                .Edad = reader("edad").ToString(),
                                .Sexo = reader("sexo").ToString(),
                                .FechaNacimiento = reader("fecha_nacimiento").ToString(),
                                .TipoSangre = reader("tipo_sangre").ToString(),
                                .ContactoEmergencia = reader("contacto_emergencia").ToString(),
                                .UsuariosId = Convert.ToInt32(reader("usuarios_id"))})
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener personas: " & ex.Message)
        End Try

        Return lista
    End Function
    ' Insertar
    Public Function Insertar(persona As Persona) As Boolean
        Dim query As String = "INSERT INTO persona (identificacion, nombre_completo, apellidos, direccion, telefono, correo, edad, sexo, fecha_nacimiento, tipo_sangre, contacto_emer, usuarios_id) " &
                          "VALUES (@identificacion, @nombre_completo, @apellidos, @direccion, @telefono, @correo, @edad, @sexo, @fecha_nacimiento, @tipo_sangre, @contacto_emer, @usuarios_id)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", persona.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", persona.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", persona.Telefono)
                    cmd.Parameters.AddWithValue("@correo", persona.Correo)
                    cmd.Parameters.AddWithValue("@edad", persona.Edad)
                    cmd.Parameters.AddWithValue("@sexo", persona.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", persona.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", persona.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emer", persona.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", persona.UsuariosId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar persona: " & ex.Message)
            Return False
        End Try
    End Function

    ' Actualizar
    Public Function Actualizar(persona As Persona) As Boolean
        Dim query As String = "UPDATE persona SET identificacion=@identificacion, nombre_completo=@nombre_completo, apellidos=@apellidos, direccion=@direccion, telefono=@telefono, correo=@correo, edad=@edad, sexo=@sexo, fecha_nacimiento=@fecha_nacimiento, tipo_sangre=@tipo_sangre, contacto_emer=@contacto_emer, usuarios_id=@usuarios_id WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@identificacion", persona.Identificacion)
                    cmd.Parameters.AddWithValue("@nombre_completo", persona.NombreCompleto)
                    cmd.Parameters.AddWithValue("@apellidos", persona.Apellidos)
                    cmd.Parameters.AddWithValue("@direccion", persona.Direccion)
                    cmd.Parameters.AddWithValue("@telefono", persona.Telefono)
                    cmd.Parameters.AddWithValue("@correo", persona.Correo)
                    cmd.Parameters.AddWithValue("@edad", persona.Edad)
                    cmd.Parameters.AddWithValue("@sexo", persona.Sexo)
                    cmd.Parameters.AddWithValue("@fecha_nacimiento", persona.FechaNacimiento)
                    cmd.Parameters.AddWithValue("@tipo_sangre", persona.TipoSangre)
                    cmd.Parameters.AddWithValue("@contacto_emer", persona.ContactoEmergencia)
                    cmd.Parameters.AddWithValue("@usuarios_id", persona.UsuariosId)
                    cmd.Parameters.AddWithValue("@id", persona.Id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar persona: " & ex.Message)
            Return False
        End Try
    End Function

    ' Eliminar
    Public Function Eliminar(id As Integer) As Boolean
        Dim deletequery As String = "DELETE FROM persona WHERE id = @id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(deletequery, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar persona: " & ex.Message)
            Return False
        End Try
    End Function

End Class
