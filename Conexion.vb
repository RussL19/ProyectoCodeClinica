Imports MySql.Data.MySqlClient

Public Class Conexion
    Private cadena As String = "server=localhost;user=root;password=RUSS1903;database=clinica;"

    Public Function Abrir() As MySqlConnection
        Try
            Dim conn As New MySqlConnection(cadena)
            conn.Open()
            Return conn
        Catch ex As Exception
            MessageBox.Show("Error al conectar a la base de datos: " & ex.Message)
            Return Nothing
        End Try
    End Function
End Class

