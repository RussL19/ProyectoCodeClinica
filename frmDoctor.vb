Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Imports Microsoft.Office.Interop
Public Class frmDoctores
    Dim conexion As New Conexion()
    Dim doctorDAO As New DoctorDAO()

    Private ErrorDoctores As New ErrorProvider()
    Private ttpDoctores As New ToolTip()

    'CRUD DE DOCTOR
    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub

        Dim doctor As New Doctor With {
            .Identificacion = txt_identificacion.Text.Trim(),
            .NombreCompleto = txt_nombre.Text.Trim(),
            .Apellidos = txt_apellidos.Text.Trim(),
            .Direccion = txt_direccion.Text.Trim(),
            .Telefono = txt_telefono.Text.Trim(),
            .Correo = txt_correo.Text.Trim(),
            .Edad = txt_edad.Text.Trim(),
            .Sexo = cbo_Sexo.Text.Trim(),
            .UsuariosId = Convert.ToInt32(cbo_usuario.SelectedValue),
            .IdPersona = Convert.ToInt32(cbo_persona.SelectedValue),
            .EspecialidadId = Convert.ToInt32(cbo_especialidad.SelectedValue)
        }

        Try
            Dim exito = doctorDAO.Insertar(doctor)
            If exito Then
                MessageBox.Show("Doctor registrado exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarDoctores()
            Else
                MessageBox.Show("No se pudo registrar el doctor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar doctor: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click
        If Not ValidarCampos() Then Exit Sub

        Dim idDoctor As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idDoctor) Then
            MessageBox.Show("Seleccione un doctor válido para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim doctor As New Doctor With {
            .Id = idDoctor,
            .Identificacion = txt_identificacion.Text.Trim(),
            .NombreCompleto = txt_nombre.Text.Trim(),
            .Apellidos = txt_apellidos.Text.Trim(),
            .Direccion = txt_direccion.Text.Trim(),
            .Telefono = txt_telefono.Text.Trim(),
            .Correo = txt_correo.Text.Trim(),
            .Edad = txt_edad.Text.Trim(),
            .Sexo = cbo_Sexo.Text.Trim(),
            .UsuariosId = Convert.ToInt32(cbo_usuario.SelectedValue),
            .IdPersona = Convert.ToInt32(cbo_persona.SelectedValue),
            .EspecialidadId = Convert.ToInt32(cbo_especialidad.SelectedValue)
        }

        Try
            Dim exito = doctorDAO.Actualizar(doctor)
            If exito Then
                MessageBox.Show("Doctor actualizado exitosamente.", "Edición Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarDoctores()
            Else
                MessageBox.Show("No se pudo actualizar el doctor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar doctor: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idDoctor As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idDoctor) Then
            MessageBox.Show("Seleccione un doctor válido para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = doctorDAO.Eliminar(idDoctor)
            If exito Then
                MessageBox.Show("Doctor eliminado exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarDoctores()
            Else
                MessageBox.Show("No se pudo eliminar el doctor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar doctor: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        ErrorDoctores.Clear()

        If String.IsNullOrWhiteSpace(txt_identificacion.Text) And Not IsNumeric(txt_identificacion.Text) Then
            ErrorDoctores.SetError(txt_identificacion, "Ingrese la identificación.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_nombre.Text) And IsNumeric(txt_nombre.Text) Then
            ErrorDoctores.SetError(txt_nombre, "Ingrese el nombre del doctor.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_apellidos.Text) And IsNumeric(txt_apellidos.Text) Then
            ErrorDoctores.SetError(txt_apellidos, "Ingrese los apellidos.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_correo.Text) Then
            ErrorDoctores.SetError(txt_correo, "Ingrese el correo electrónico.")
            valido = False
        End If
        If cbo_usuario.SelectedIndex = -1 Then
            ErrorDoctores.SetError(cbo_usuario, "Seleccione un usuario.")
            valido = False
        End If
        If cbo_persona.SelectedIndex = -1 Then
            ErrorDoctores.SetError(cbo_persona, "Seleccione una persona.")
            valido = False
        End If
        If cbo_especialidad.SelectedIndex = -1 Then
            ErrorDoctores.SetError(cbo_especialidad, "Seleccione una especialidad.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_direccion.Text) Then
            ErrorDoctores.SetError(txt_direccion, "Ingrese la dirección.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_telefono.Text) And Not IsNumeric(txt_telefono.Text) Then
            ErrorDoctores.SetError(txt_telefono, "Ingrese el número de teléfono.")
            valido = False
        End If
        If String.IsNullOrWhiteSpace(txt_edad.Text) OrElse Not IsNumeric(txt_edad.Text) Then
            ErrorDoctores.SetError(txt_edad, "Ingrese una edad válida.")
            valido = False
        End If
        If cbo_Sexo.SelectedIndex = -1 Then
            ErrorDoctores.SetError(cbo_Sexo, "Seleccione el sexo del doctor.")
            valido = False
        End If

        Return valido
    End Function

    Sub LimpiarCampos()
        txt_identificacion.Clear()
        txt_nombre.Clear()
        txt_apellidos.Clear()
        txt_direccion.Clear()
        txt_telefono.Clear()
        txt_correo.Clear()
        txt_edad.Clear()
        cbo_Sexo.SelectedIndex = -1
        cbo_especialidad.SelectedIndex = -1
        cbo_usuario.SelectedIndex = -1
        cbo_persona.SelectedIndex = -1
        lbl_id.Text = ""
    End Sub

    Private Sub frmDoctor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarDoctores()
        cargarEspecialidades()
        cargarUsuariosDoctores()
        CargarPersonas()

        ttpDoctores.SetToolTip(txt_identificacion, "Ingrese el número de identificación.")
        ttpDoctores.SetToolTip(txt_nombre, "Nombre del doctor.")
        ttpDoctores.SetToolTip(txt_apellidos, "Apellidos del doctor.")
        ttpDoctores.SetToolTip(txt_correo, "Correo electrónico.")
        ttpDoctores.SetToolTip(cbo_usuario, "Seleccione el usuario asociado al doctor.")
        ttpDoctores.SetToolTip(cbo_persona, "Seleccione una persona para vincular al doctor.")
        ttpDoctores.SetToolTip(cbo_especialidad, "Seleccione la especialidad médica.")
        ttpDoctores.SetToolTip(txt_direccion, "Ingrese la dirección del doctor.")
        ttpDoctores.SetToolTip(txt_telefono, "Ingrese el número de teléfono.")
        ttpDoctores.SetToolTip(txt_edad, "Ingrese la edad del doctor.")
        ttpDoctores.SetToolTip(cbo_Sexo, "Seleccione el sexo del doctor.")

    End Sub
    Sub cargarDoctores()
        Try
            Dim conn = Conexion.Abrir()
            Dim query As String = "SELECT * FROM vista_doctor_usuario"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgv_Doctores.DataSource = dt
            dgv_Doctores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Doctores.AutoResizeColumns()
            dgv_Doctores.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los doctores: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Sub cargarEspecialidades()
        Try
            Dim conn = Conexion.Abrir()
            Dim query As String = "SELECT id, descripcion FROM especialidad"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cbo_especialidad.DataSource = dt
            cbo_especialidad.DisplayMember = "descripcion"
            cbo_especialidad.ValueMember = "id"
            cbo_especialidad.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Error al cargar especialidades: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub cargarUsuariosDoctores()
        Try
            Dim conn = Conexion.Abrir()
            Dim query As String = "SELECT id, nombre FROM usuarios WHERE tipo_usuario = 'doctor'"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cbo_usuario.DataSource = dt
            cbo_usuario.DisplayMember = "nombre"
            cbo_usuario.ValueMember = "id"
            cbo_usuario.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar usuarios: " & ex.Message)
        End Try
    End Sub

    Sub CargarPersonas()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT id, CONCAT(nombre_completo, ' ', apellidos) AS nombre FROM persona"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            cbo_persona.DataSource = dt
            cbo_persona.DisplayMember = "nombre"
            cbo_persona.ValueMember = "id"
            cbo_persona.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar personas: " & ex.Message)
        End Try
    End Sub




    Private Sub dgv_Doctores_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Doctores.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Doctores.Rows(e.RowIndex)
            Dim doctorID As Integer = Convert.ToInt32(row.Cells("id").Value)
            lbl_id.Text = doctorID.ToString() ' 

            ' También puedes cargar los demás datos:
            txt_nombre.Text = row.Cells("nombre").Value.ToString()
            txt_apellidos.Text = row.Cells("apellidos").Value.ToString()
            txt_correo.Text = row.Cells("correo").Value.ToString()
            txt_telefono.Text = row.Cells("telefono").Value.ToString()
            txt_direccion.Text = row.Cells("direccion").Value.ToString()
            txt_identificacion.Text = row.Cells("identificacion").Value.ToString()
            txt_edad.Text = row.Cells("edad").Value.ToString()
            cbo_Sexo.Text = row.Cells("sexo").Value.ToString()


            'Seleccionar en el combo la especialidad correspondiente (si el campo existe en el DataGridView)
            If row.Cells("EspecialidadID").Value IsNot DBNull.Value Then
                cbo_especialidad.SelectedValue = row.Cells("EspecialidadID").Value
            End If

            ' Lo mismo para el usuario, si está en la vista
            If row.Cells("UsuarioID").Value IsNot DBNull.Value Then
                cbo_usuario.SelectedValue = row.Cells("UsuarioID").Value
            End If

            If row.Cells("PersonaID").Value IsNot DBNull.Value Then
                cbo_persona.SelectedValue = row.Cells("PersonaID").Value
            End If
        End If
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class