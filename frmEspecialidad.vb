Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

Public Class frmEspecialidad
    Dim conexion As New Conexion()
    Dim especialidadDAO As New EspecialidadDAO()

    'CRUD ESPECIALIDADES 
    Private Sub btn_regresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub

        Dim descripcion As String = txtDescripcion.Text.Trim()

        Dim especialidad As New Especialidad With {
            .Descripcion = descripcion
        }

        Try
            Dim exito = especialidadDAO.Insertar(especialidad)
            If exito Then
                MessageBox.Show("Especialidad registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarEspecialidades()
            Else
                MessageBox.Show("No se pudo registrar la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar especialidad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click
        If Not ValidarCampos() Then Exit Sub

        Dim idEspecialidad As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idEspecialidad) Then
            MessageBox.Show("Seleccione una especialidad válida para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim descripcion As String = txtDescripcion.Text.Trim()

        Dim especialidad As New Especialidad With {
            .Id = idEspecialidad,
            .Descripcion = descripcion
        }

        Try
            Dim exito = especialidadDAO.Actualizar(especialidad)
            If exito Then
                MessageBox.Show("Especialidad actualizada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarEspecialidades()
            Else
                MessageBox.Show("No se pudo actualizar la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar especialidad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idEspecialidad As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idEspecialidad) Then
            MessageBox.Show("Seleccione una especialidad válida para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = especialidadDAO.Eliminar(idEspecialidad)
            If exito Then
                MessageBox.Show("Especialidad eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarEspecialidades()
            Else
                MessageBox.Show("No se pudo eliminar la especialidad.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar especialidad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub LimpiarCampos()
        txtDescripcion.Clear()
        lbl_id.Text = ""
        txtDescripcion.Focus()
        ErrorEspecialidad.Clear()
    End Sub

    Private Sub frmEspecialidades_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarEspecialidades()
        ttpEspecialidad.SetToolTip(txtDescripcion, "Ingrese la descripción de la especialidad.")
    End Sub

    Sub cargarEspecialidades()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT * FROM especialidad"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_especialidades.DataSource = dt
            dgv_especialidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_especialidades.AutoResizeColumns()
            dgv_especialidades.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar las especialidades: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgv_especialidades_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_especialidades.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_especialidades.Rows(e.RowIndex)
            Dim especialidadId As Integer = Convert.ToInt32(row.Cells("id").Value)
            Dim descripcion As String = row.Cells("descripcion").Value.ToString()
            txtDescripcion.Text = descripcion
            lbl_id.Text = especialidadId.ToString()
        End If
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        ErrorEspecialidad.Clear()

        If String.IsNullOrWhiteSpace(txtDescripcion.Text) Then
            ErrorEspecialidad.SetError(txtDescripcion, "Ingrese una descripción válida.")
            valido = False
        End If

        Return valido
    End Function

End Class
