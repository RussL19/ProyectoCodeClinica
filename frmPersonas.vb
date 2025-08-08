Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient
Public Class frmPersonas
    Dim conexion As New Conexion()
    Dim personaDAO As New PersonaDAO()

    Private errorPersona As New ErrorProvider()

    'CRUD DE PERSONAS
    Private Sub btnRegresar_Click(sender As Object, e As EventArgs) Handles btnRegresar.Click
        frmDashboard.Show()
        Me.Close()
    End Sub
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If Not ValidarCampos() Then Exit Sub
        Dim persona As New Persona With {
            .Identificacion = txt_identificacion.Text.Trim(),
            .NombreCompleto = txt_nombre.Text.Trim(),
            .Apellidos = txt_apellidos.Text.Trim(),
            .Direccion = txt_direccion.Text.Trim(),
            .Telefono = txt_telefono.Text.Trim(),
            .Correo = txt_correo.Text.Trim(),
            .Edad = txt_edad.Text.Trim(),
            .Sexo = cbo_Sexo.Text.Trim(),
            .FechaNacimiento = dtp_fechaNacimiento.Value.ToString("yyyy-MM-dd"),
            .TipoSangre = cbo_TipoSangre.Text.Trim(),
            .ContactoEmergencia = txt_contactoEmer.Text.Trim(),
            .UsuariosId = Convert.ToInt32(cbo_usuario.SelectedValue)
        }

        Try
            Dim exito = personaDAO.Insertar(persona)
            If exito Then
                MessageBox.Show("Persona registrada exitosamente.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarPersonas()
            Else
                MessageBox.Show("No se pudo registrar la persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al registrar persona: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGuadarEdicion_Click(sender As Object, e As EventArgs) Handles btnGuadarEdicion.Click

        Dim idPersona As Integer

        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idPersona) Then
            MessageBox.Show("Por favor, seleccione una persona válida para editar.", "Datos Incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf Not ValidarCampos() Then
            Exit Sub
        End If

        Dim persona As New Persona With {
            .Id = idPersona,
            .Identificacion = txt_identificacion.Text.Trim(),
            .NombreCompleto = txt_nombre.Text.Trim(),
            .Apellidos = txt_apellidos.Text.Trim(),
            .Direccion = txt_direccion.Text.Trim(),
            .Telefono = txt_telefono.Text.Trim(),
            .Correo = txt_correo.Text.Trim(),
            .Edad = txt_edad.Text.Trim(),
            .Sexo = cbo_Sexo.Text.Trim(),
            .FechaNacimiento = dtp_fechaNacimiento.Value.ToString("yyyy-MM-dd"),
            .TipoSangre = cbo_TipoSangre.Text.Trim(),
            .ContactoEmergencia = txt_contactoEmer.Text.Trim(),
            .UsuariosId = Convert.ToInt32(cbo_usuario.SelectedValue)
        }

        Try
            Dim exito = personaDAO.Actualizar(persona)
            If exito Then
                MessageBox.Show("Persona actualizada exitosamente.", "Edición Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarPersonas()
            Else
                MessageBox.Show("No se pudo actualizar la persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al actualizar persona: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eliminar_Click(sender As Object, e As EventArgs) Handles btn_eliminar.Click
        Dim idPersona As Integer
        If String.IsNullOrEmpty(lbl_id.Text) OrElse Not Integer.TryParse(lbl_id.Text, idPersona) Then
            MessageBox.Show("Por favor, seleccione una persona válida para eliminar.", "Selección Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim exito = personaDAO.Eliminar(idPersona)
            If exito Then
                MessageBox.Show("Persona eliminada exitosamente.", "Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarCampos()
                cargarPersonas()
            Else
                MessageBox.Show("No se pudo eliminar la persona.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error al eliminar persona: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim valido As Boolean = True
        errorPersona.Clear()

        If String.IsNullOrWhiteSpace(txt_nombre.Text) And IsNumeric(txt_apellidos.Text) Then
            errorPersona.SetError(txt_nombre, "El nombre es obligatorio.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_apellidos.Text) And IsNumeric(txt_apellidos.Text) Then
            errorPersona.SetError(txt_apellidos, "Los apellidos son obligatorios.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_identificacion.Text) And Not IsNumeric(txt_telefono.Text) Then
            errorPersona.SetError(txt_identificacion, "La identificación es obligatoria.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_correo.Text) Then
            errorPersona.SetError(txt_correo, "El correo es obligatorio.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_telefono.Text) And Not IsNumeric(txt_telefono.Text) Then
            errorPersona.SetError(txt_telefono, "El teléfono es obligatorio.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_edad.Text) OrElse Not IsNumeric(txt_edad.Text) Then
            errorPersona.SetError(txt_edad, "Ingrese una edad válida.")
            valido = False
        End If

        If cbo_Sexo.SelectedIndex = -1 Then
            errorPersona.SetError(cbo_Sexo, "Seleccione el sexo.")
            valido = False
        End If

        If cbo_TipoSangre.SelectedIndex = -1 Then
            errorPersona.SetError(cbo_TipoSangre, "Seleccione el tipo de sangre.")
            valido = False
        End If

        If String.IsNullOrWhiteSpace(txt_contactoEmer.Text) Then
            errorPersona.SetError(txt_contactoEmer, "El contacto de emergencia es obligatorio.")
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
        cbo_TipoSangre.SelectedIndex = -1
        txt_contactoEmer.Clear()
        txt_nombre.Focus()
        lbl_id.Text = ""
    End Sub
    Private Sub frmPersonas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'MANDAR A LLAMAR AL METODO QUE CARGA LOS DATOS
        cargarPersonas()
        cargarUsuariosPersonas()
        ttpPersona.SetToolTip(txt_nombre, "Ingrese el nombre de la persona.")
        ttpPersona.SetToolTip(txt_apellidos, "Ingrese los apellidos.")
        ttpPersona.SetToolTip(txt_identificacion, "Ingrese una identificación válida.")
        ttpPersona.SetToolTip(txt_correo, "Ingrese el correo electrónico.")
        ttpPersona.SetToolTip(txt_telefono, "Ingrese el número de teléfono.")
        ttpPersona.SetToolTip(txt_edad, "Ingrese la edad.")
        ttpPersona.SetToolTip(cbo_Sexo, "Seleccione el sexo.")
        ttpPersona.SetToolTip(cbo_TipoSangre, "Seleccione el tipo de sangre.")
        ttpPersona.SetToolTip(txt_contactoEmer, "Ingrese el contacto de emergencia.")

    End Sub
    Sub cargarPersonas()
        Try
            'ANTES DE REALIZAR EL INSERT  HACE U SELECT, SE TRAEN EL ULTIMO ID Y LE SUMAN 1
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT *  FROM vista_personas"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            ' Asignar el DataTable a un DataGridView o similar para mostrar los datos
            dgv_Personas.DataSource = dt
            dgv_Personas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            dgv_Personas.AutoResizeColumns()
            dgv_Personas.AutoResizeRows()
        Catch ex As Exception
            MessageBox.Show("Error al cargar a las personas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub cargarUsuariosPersonas()
        Try
            Dim conn = conexion.Abrir()
            Dim query As String = "SELECT id, nombre FROM usuarios WHERE tipo_usuario NOT LIKE 'Administrador'"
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
    Private Sub dgv_Personas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_Personas.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgv_Personas.Rows(e.RowIndex)
            Dim personaID As Integer = Convert.ToInt32(row.Cells("id").Value)
            lbl_id.Text = personaID.ToString() ' 

            'Cargar los demás datos:
            txt_nombre.Text = row.Cells("nombre").Value.ToString()
            txt_apellidos.Text = row.Cells("apellidos").Value.ToString()
            txt_correo.Text = row.Cells("correo").Value.ToString()
            txt_direccion.Text = row.Cells("direccion").Value.ToString()
            txt_identificacion.Text = row.Cells("identificacion").Value.ToString()
            txt_telefono.Text = row.Cells("telefono").Value.ToString()
            txt_contactoEmer.Text = row.Cells("contacto de Emergencia").Value.ToString()
            txt_edad.Text = row.Cells("edad").Value.ToString()
            cbo_Sexo.Text = row.Cells("sexo").Value.ToString()
            cbo_TipoSangre.Text = row.Cells("tipo de sangre").Value.ToString()
            dtp_fechaNacimiento.Value = Convert.ToDateTime(row.Cells("fecha de nacimiento").Value)


            If row.Cells("UsuarioID").Value IsNot DBNull.Value Then
                cbo_usuario.SelectedValue = row.Cells("UsuarioID").Value
            End If
        End If
    End Sub

End Class