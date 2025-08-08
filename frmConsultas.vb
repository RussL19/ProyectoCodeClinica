Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Microsoft.Office.Interop

Public Class frmConsultas
    Dim conexion As New Conexion()
    Dim consultaDAO As New ConsultaDAO()

    Private ErrorConsultas As New ErrorProvider()
    Private ttpConsultas As New ToolTip()

    'CRUD Consultas 
    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub

        Dim consulta As New Consulta With {
            .Numero = txt_numero.Text.Trim(),
            .Prioridad = cboPrioridad.Text.Trim(),
            .Fecha = dtpFecha.Value,
            .Sintomas = txt_sintomas.Text.Trim(),
            .Padecimientos = txt_padecimientos.Text.Trim(),
            .Alergias = txt_Alergias.Text.Trim(),
            .Presion = txt_Presion.Text.Trim(),
            .Temperatura = txt_Temperatura.Text.Trim(),
            .Peso = txt_Peso.Text.Trim(),
            .Estatura = txt_Estatura.Text.Trim(),
            .PersonaId = Convert.ToInt32(cboPaciente.SelectedValue),
            .DoctorId = Convert.ToInt32(cboDoctor.SelectedValue),
            .TratamientoId = Convert.ToInt32(cboTratamiento.SelectedValue)
        }

        Try
            Dim exito = consultaDAO.Insertar(consulta)
            If exito Then
                MessageBox.Show("Consulta registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarConsultas()
            Else
                MessageBox.Show("No se pudo registrar la consulta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click
        If Not ValidarCampos() Then Exit Sub

        Dim idConsulta As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idConsulta) Then
            MessageBox.Show("Seleccione una consulta válida para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim consulta As New Consulta With {
            .Id = idConsulta,
            .Numero = txt_numero.Text.Trim(),
            .Prioridad = cboPrioridad.Text.Trim(),
            .Fecha = dtpFecha.Value,
            .Sintomas = txt_sintomas.Text.Trim(),
            .Padecimientos = txt_padecimientos.Text.Trim(),
            .Alergias = txt_Alergias.Text.Trim(),
            .Presion = txt_Presion.Text.Trim(),
            .Temperatura = txt_Temperatura.Text.Trim(),
            .Peso = txt_Peso.Text.Trim(),
            .Estatura = txt_Estatura.Text.Trim(),
            .PersonaId = Convert.ToInt32(cboPaciente.SelectedValue),
            .DoctorId = Convert.ToInt32(cboDoctor.SelectedValue),
            .TratamientoId = Convert.ToInt32(cboTratamiento.SelectedValue)
        }

        Try
            Dim exito = consultaDAO.Actualizar(consulta)
            If exito Then
                MessageBox.Show("Consulta actualizada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarConsultas()
            Else
                MessageBox.Show("No se pudo actualizar la consulta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idConsulta As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idConsulta) Then
            MessageBox.Show("Seleccione una consulta válida para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = consultaDAO.Eliminar(idConsulta)
            If exito Then
                MessageBox.Show("Consulta eliminada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarConsultas()
            Else
                MessageBox.Show("No se pudo eliminar la consulta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar consulta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        ErrorConsultas.Clear()

        If String.IsNullOrWhiteSpace(txt_numero.Text) And IsNumeric(txt_numero.Text) Then
            ErrorConsultas.SetError(txt_numero, "Ingrese el número de consulta.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_sintomas.Text) And IsNumeric(txt_sintomas.Text) Then
            ErrorConsultas.SetError(txt_sintomas, "Ingrese el sintoma.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_Peso.Text) And Not IsNumeric(txt_Peso.Text) Then
            ErrorConsultas.SetError(txt_Peso, "Ingrese el peso en kilos.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_Temperatura.Text) And Not IsNumeric(txt_Temperatura.Text) Then
            ErrorConsultas.SetError(txt_Temperatura, "Ingrese la temperatura.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_Presion.Text) And Not IsNumeric(txt_Presion.Text) Then
            ErrorConsultas.SetError(txt_Presion, "Ingrese la presión.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_padecimientos.Text) And IsNumeric(txt_padecimientos.Text) Then
            ErrorConsultas.SetError(txt_padecimientos, "Ingrese los padecimientos.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_Alergias.Text) And IsNumeric(txt_Alergias.Text) Then
            ErrorConsultas.SetError(txt_Alergias, "Ingrese las alergias. N/A si no tienes")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_Estatura.Text) And Not IsNumeric(txt_Estatura.Text) Then
            ErrorConsultas.SetError(txt_Estatura, "Ingrese el peso en cm.")
            valido = False
        End If

        If cboPrioridad.SelectedIndex = -1 Then
            ErrorConsultas.SetError(cboPrioridad, "Seleccione la prioridad.")
            valido = False
        End If

        If cboPaciente.SelectedIndex = -1 Then
            ErrorConsultas.SetError(cboPaciente, "Seleccione un paciente.")
            valido = False
        End If

        If cboDoctor.SelectedIndex = -1 Then
            ErrorConsultas.SetError(cboDoctor, "Seleccione un doctor.")
            valido = False
        End If

        If cboTratamiento.SelectedIndex = -1 Then
            ErrorConsultas.SetError(cboTratamiento, "Seleccione un tratamiento.")
            valido = False
        End If

        Return valido
    End Function

    Sub LimpiarCampos()
        txt_numero.Clear()
        cboPrioridad.SelectedIndex = -1
        txt_sintomas.Clear()
        txt_padecimientos.Clear()
        txt_Alergias.Clear()
        txt_Presion.Clear()
        txt_Temperatura.Clear()
        txt_Peso.Clear()
        txt_Estatura.Clear()
        cboPaciente.SelectedIndex = -1
        cboDoctor.SelectedIndex = -1
        cboTratamiento.SelectedIndex = -1
        lbl_id.Text = ""
        txt_numero.Focus()
    End Sub

    Private Sub frmConsultas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarConsultas()
        cargarPacientes()
        cargarDoctores()
        cargarTratamiento()

        ttpConsultas.SetToolTip(txt_numero, "Número único de consulta.")
        ttpConsultas.SetToolTip(txt_sintomas, "Digite sus sintomas.")
        ttpConsultas.SetToolTip(txt_padecimientos, "Digite si padece de alguna enfermedad o discapacidad.")
        ttpConsultas.SetToolTip(txt_Alergias, "Digite la alergia si es que tiene.")
        ttpConsultas.SetToolTip(txt_Presion, "Digite la presión.")
        ttpConsultas.SetToolTip(txt_Peso, "Digite el peso en kilos.")
        ttpConsultas.SetToolTip(txt_Estatura, "Digite la estatura en cm.")
        ttpConsultas.SetToolTip(txt_Temperatura, "Digite su temperatura.")
        ttpConsultas.SetToolTip(cboPrioridad, "Seleccione la prioridad de atención.")
        ttpConsultas.SetToolTip(cboPaciente, "Seleccione el paciente de la consulta.")
        ttpConsultas.SetToolTip(cboDoctor, "Seleccione el doctor asignado.")
        ttpConsultas.SetToolTip(cboTratamiento, "Seleccione el tratamiento correspondiente.")

        If Sesion.UsuarioActual.TipoUsuario = "Paciente" Then
            'Ocultar botones de edición
            btnGuardar.Visible = False
            btnGuadarEdicion.Visible = False
            btn_eliminar.Visible = False

            'Bloquear DataGridView
            dgv_Consulta.ReadOnly = True

            'Ocultar combos y labels
            grpConsultas.Visible = False


            'Cargar solo sus consultas
            cargarConsultasPaciente(Sesion.UsuarioActual.Id)
        Else
            'Admin o Doctor
            cargarConsultas()
        End If
    End Sub

    Sub cargarConsultas()
        Try
            Dim conn = Conexion.Abrir()
            Dim query As String = "SELECT * FROM vista_consulta"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_Consulta.DataSource = dt
            dgv_Consulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Consulta.AutoResizeColumns()
            dgv_Consulta.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los doctores: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub cargarConsultasPaciente(pacienteId As Integer)
        Try
            Dim conn = conexion.Abrir()
            Dim PersonaID As Integer = Sesion.PersonaId
            Dim query As String = "SELECT * FROM vista_consulta WHERE PersonaID = @PersonaID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@PersonaID", PersonaID)

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            dgv_Consulta.DataSource = dt
            dgv_Consulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Consulta.AutoResizeColumns()
            dgv_Consulta.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar las consultas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Sub cargarPacientes()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT id, nombre FROM vista_personas WHERE `Tipo de usuario` = 'Paciente'"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cboPaciente.DataSource = dt
            cboPaciente.DisplayMember = "nombre"
            cboPaciente.ValueMember = "id"
            cboPaciente.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Error al cargar paciente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub cargarDoctores()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT id, nombre_completo FROM doctor "
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cboDoctor.DataSource = dt
            cboDoctor.DisplayMember = "nombre_completo"
            cboDoctor.ValueMember = "id"
            cboDoctor.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar doctor: " & ex.Message)
        End Try
    End Sub

    Sub cargarTratamiento()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT * FROM tratamiento "
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cboTratamiento.DataSource = dt
            cboTratamiento.DisplayMember = "Descripcion"
            cboTratamiento.ValueMember = "id"
            cboTratamiento.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar doctor: " & ex.Message)
        End Try
    End Sub

    Private Sub dgv_Consulta_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Consulta.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Consulta.Rows(e.RowIndex)
            Dim ConsultaID As Integer = Convert.ToInt32(row.Cells("id").Value)
            lbl_id.Text = ConsultaID.ToString() ' 
            dtpFecha.Value = Convert.ToDateTime(row.Cells("Fecha de consulta").Value)
            txt_numero.Text = row.Cells("numero").Value.ToString()
            txt_sintomas.Text = row.Cells("sintomas").Value.ToString()
            txt_padecimientos.Text = row.Cells("padecimientos").Value.ToString()
            cboPrioridad.Text = row.Cells("prioridad").Value.ToString()

            If row.Cells("doctorID").Value IsNot DBNull.Value Then
                cboDoctor.SelectedValue = row.Cells("doctorID").Value
            End If

            If row.Cells("personaID").Value IsNot DBNull.Value Then
                cboPaciente.SelectedValue = row.Cells("personaID").Value
            End If

            If row.Cells("tratamientoID").Value IsNot DBNull.Value Then
                cboTratamiento.SelectedValue = row.Cells("tratamientoID").Value
            End If
        End If

        If Sesion.UsuarioActual.TipoUsuario = "Paciente" Then
            dgv_Consulta.Enabled = False
        End If

    End Sub

    Private Sub btnExportarExcel_Click(sender As Object, e As EventArgs) Handles btnExportarExcel.Click
        Try
            If dgv_Consulta.Rows.Count = 0 Then
                MessageBox.Show("No hay datos para exportar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim excelApp As New Excel.Application
            Dim workbook As Excel.Workbook = excelApp.Workbooks.Add(Type.Missing)
            Dim worksheet As Excel.Worksheet = workbook.Sheets(1)

            worksheet.Name = "Consultas"

            ' Exportar encabezados
            For i As Integer = 1 To dgv_Consulta.Columns.Count
                worksheet.Cells(1, i) = dgv_Consulta.Columns(i - 1).HeaderText
            Next

            ' Exportar contenido
            For i As Integer = 0 To dgv_Consulta.Rows.Count - 1
                For j As Integer = 0 To dgv_Consulta.Columns.Count - 1
                    worksheet.Cells(i + 2, j + 1) = dgv_Consulta.Rows(i).Cells(j).Value?.ToString()
                Next
            Next

            ' Mostrar Excel
            excelApp.Visible = True

            MessageBox.Show("Reporte exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error al exportar a Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
