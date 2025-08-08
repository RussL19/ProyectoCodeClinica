Public Class frmDashboard

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Sesion.UsuarioActual IsNot Nothing Then

            If Sesion.UsuarioActual.TipoUsuario <> "Administrador" AndAlso Sesion.UsuarioActual.TipoUsuario <> "Soporte técnico" Then
                Usuarios_Menu.Visible = False
                Doctores_Menu.Visible = False
                Especialidades_Menu.Visible = False
            End If

            If Sesion.UsuarioActual.TipoUsuario = "Doctor" Then
                tratamiento_Menu.Visible = True
                Consulta_Menu.Visible = True
                Personas_Menu.Visible = True

            ElseIf Sesion.UsuarioActual.TipoUsuario = "Recepción" Then
                Personas_Menu.Visible = True
                tratamiento_Menu.Visible = True
                Consulta_Menu.Visible = True

            ElseIf Sesion.UsuarioActual.TipoUsuario = "Paciente" Then
                Consulta_Menu.Visible = True
                tratamiento_Menu.Visible = False
                Personas_Menu.Visible = False
            End If

        Else
            MessageBox.Show("Error: No hay sesión activa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If
    End Sub


    Private FormActual As Form = Nothing
    Private Sub abrirFormHijo(formHijo As Form)
        If FormActual IsNot Nothing Then FormActual.Close()
        FormActual = formHijo
        formHijo.TopLevel = False
        formHijo.FormBorderStyle = FormBorderStyle.None
        formHijo.Dock = DockStyle.Fill
        PanelContenedor.Controls.Add(formHijo)
        PanelContenedor.Tag = formHijo
        formHijo.BringToFront()
        formHijo.Show()
    End Sub

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dim respuesta = MessageBox.Show("¿Está seguro que desea salir?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If respuesta = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
    Private Sub DoctoresMenu_Click(sender As Object, e As EventArgs) Handles Doctores_Menu.Click
        abrirFormHijo(New frmDoctores)
    End Sub

    Private Sub EspecialidadesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Especialidades_Menu.Click
        abrirFormHijo(New frmEspecialidad)
    End Sub

    Private Sub UsuariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Usuarios_Menu.Click
        abrirFormHijo(New frmUsuarios)
    End Sub

    Private Sub Personas_Menu_Click(sender As Object, e As EventArgs) Handles Personas_Menu.Click
        abrirFormHijo(New frmPersonas)
    End Sub
    Private Sub ConsultasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Consulta_Menu.Click
        abrirFormHijo(New frmConsultas)
    End Sub

    Private Sub TratamientosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles tratamiento_Menu.Click
        abrirFormHijo(New frmTratamientos)
    End Sub

    Private Sub CerrarSesionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CerrarSesionToolStripMenuItem.Click
        frmLogin.Show()
        Me.Close()
    End Sub

    Private Sub Inicio_Menu_Click(sender As Object, e As EventArgs) Handles Inicio_Menu.Click
        abrirFormHijo(New frmDashboardInicio)
    End Sub

End Class