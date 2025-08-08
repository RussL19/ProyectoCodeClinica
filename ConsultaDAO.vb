Imports MySql.Data.MySqlClient

Public Class ConsultaDAO
    Dim conexion As New Conexion()

    Public Function ObtenerTodas() As List(Of Consulta)
        Dim lista As New List(Of Consulta)
        Dim query As String = "SELECT * FROM consulta"

        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            lista.Add(New Consulta With {
                                .Id = reader("id"),
                                .Numero = reader("numero").ToString(),
                                .Prioridad = reader("prioridad").ToString(),
                                .Fecha = Convert.ToDateTime(reader("fecha")),
                                .Sintomas = reader("sintomas").ToString(),
                                .Padecimientos = reader("padecimientos").ToString(),
                                .Alergias = reader("alergias").ToString(),
                                .Presion = reader("presion").ToString(),
                                .Temperatura = reader("temperatura").ToString(),
                                .Peso = reader("peso").ToString(),
                                .Estatura = reader("estatura").ToString(),
                                .PersonaId = reader("persona_id"),
                                .DoctorId = reader("doctor_id"),
                                .TratamientoId = reader("tratamiento_Id")
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener consultas: " & ex.Message)
        End Try

        Return lista
    End Function

    Public Function Insertar(consulta As Consulta) As Boolean
        Dim query As String = "INSERT INTO consulta " &
    "(numero, prioridad, fecha, sintomas, padecimientos, alergias, presion, temperatura, peso, estatura, persona_id, doctor_id, tratamiento_id) " &
    "VALUES (@numero, @prioridad, @fecha, @sintomas, @padecimientos, @alergias, @presion, @temperatura, @peso, @estatura, @persona_id, @doctor_id, @tratamiento_id)"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@numero", consulta.Numero)
                    cmd.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
                    cmd.Parameters.AddWithValue("@fecha", consulta.Fecha)
                    cmd.Parameters.AddWithValue("@sintomas", consulta.Sintomas)
                    cmd.Parameters.AddWithValue("@padecimientos", consulta.Padecimientos)
                    cmd.Parameters.AddWithValue("@alergias", consulta.Alergias)
                    cmd.Parameters.AddWithValue("@presion", consulta.Presion)
                    cmd.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
                    cmd.Parameters.AddWithValue("@peso", consulta.Peso)
                    cmd.Parameters.AddWithValue("@estatura", consulta.Estatura)
                    cmd.Parameters.AddWithValue("@persona_id", consulta.PersonaId)
                    cmd.Parameters.AddWithValue("@doctor_id", consulta.DoctorId)
                    cmd.Parameters.AddWithValue("@tratamiento_id", consulta.TratamientoId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al insertar consulta: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Actualizar(consulta As Consulta) As Boolean
        Dim query As String = "UPDATE consulta SET numero=@numero, prioridad=@prioridad, fecha=@fecha, sintomas=@sintomas, padecimientos=@padecimientos, alergias=@alergias, presion=@presion, temperatura=@temperatura, peso=@peso, estatura=@estatura, persona_id=@persona_id, doctor_id=@doctor_id, tratamiento_id=@tratamiento_id WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@numero", consulta.Numero)
                    cmd.Parameters.AddWithValue("@prioridad", consulta.Prioridad)
                    cmd.Parameters.AddWithValue("@fecha", consulta.Fecha)
                    cmd.Parameters.AddWithValue("@sintomas", consulta.Sintomas)
                    cmd.Parameters.AddWithValue("@padecimientos", consulta.Padecimientos)
                    cmd.Parameters.AddWithValue("@alergias", consulta.Alergias)
                    cmd.Parameters.AddWithValue("@presion", consulta.Presion)
                    cmd.Parameters.AddWithValue("@temperatura", consulta.Temperatura)
                    cmd.Parameters.AddWithValue("@peso", consulta.Peso)
                    cmd.Parameters.AddWithValue("@estatura", consulta.Estatura)
                    cmd.Parameters.AddWithValue("@persona_id", consulta.PersonaId)
                    cmd.Parameters.AddWithValue("@doctor_id", consulta.DoctorId)
                    cmd.Parameters.AddWithValue("@id", consulta.Id)
                    cmd.Parameters.AddWithValue("@tratamiento_id", consulta.TratamientoId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al actualizar consulta: " & ex.Message)
            Return False
        End Try
    End Function

    Public Function Eliminar(id As Integer) As Boolean
        Dim query As String = "DELETE FROM consulta WHERE id=@id"
        Try
            Using conn = conexion.Abrir()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al eliminar consulta: " & ex.Message)
            Return False
        End Try
    End Function

End Class