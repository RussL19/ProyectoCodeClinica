Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

Public Class frmTratamientos
    Dim conexion As New Conexion()
    Dim tratamientoDAO As New TratamientoDAO()

    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub

        Dim descripcion As String = txtDescripcion.Text.Trim()

        Dim tratamiento As New Tratamiento With {
            .Descripcion = descripcion
        }

        Try
            Dim exito = tratamientoDAO.Insertar(tratamiento)
            If exito Then
                MessageBox.Show("Tratamiento registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarTratamientos()
            Else
                MessageBox.Show("No se pudo registrar el tratamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar tratamiento: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click
        If Not ValidarCampos() Then Exit Sub

        Dim idTratamiento As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idTratamiento) Then
            MessageBox.Show("Seleccione un tratamiento válido para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim descripcion As String = txtDescripcion.Text.Trim()

        Dim tratamiento As New Tratamiento With {
            .Id = idTratamiento,
            .Descripcion = descripcion
        }

        Try
            Dim exito = tratamientoDAO.Actualizar(tratamiento)
            If exito Then
                MessageBox.Show("Tratamiento actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarTratamientos()
            Else
                MessageBox.Show("No se pudo actualizar el tratamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar tratamiento: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idTratamiento As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idTratamiento) Then
            MessageBox.Show("Seleccione un tratamiento válido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = tratamientoDAO.Eliminar(idTratamiento)
            If exito Then
                MessageBox.Show("Tratamiento eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarTratamientos()
            Else
                MessageBox.Show("No se pudo eliminar el tratamiento.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar tratamiento: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub LimpiarCampos()
        txtDescripcion.Clear()
        lbl_id.Text = ""
        txtDescripcion.Focus()
    End Sub

    Private Sub frmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarTratamientos()

        ttpTratamiento.SetToolTip(txtDescripcion, "Ingrese la descripción del tratamiento.")
    End Sub

    Sub cargarTratamientos()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT * FROM tratamiento"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_Tratamientos.DataSource = dt
            dgv_Tratamientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Tratamientos.AutoResizeColumns()
            dgv_Tratamientos.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los tratamientos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub dgv_Tratamientos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Tratamientos.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Tratamientos.Rows(e.RowIndex)
            Dim TratamientoID As Integer = Convert.ToInt32(row.Cells("id").Value)
            lbl_id.Text = TratamientoID.ToString()
            txtDescripcion.Text = row.Cells("descripcion").Value.ToString()
        End If
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        ErrorTratamiento.Clear()

        If String.IsNullOrWhiteSpace(txtDescripcion.Text) Then
            ErrorTratamiento.SetError(txtDescripcion, "Ingrese la descripción del tratamiento.")
            valido = False
        End If

        Return valido
    End Function

End Class
