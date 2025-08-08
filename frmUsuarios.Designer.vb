<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUsuarios
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        dgv_Usuarios = New DataGridView()
        GroupBox1 = New GroupBox()
        lbl_id = New Label()
        btnGuadarEdicion = New Button()
        btn_eliminar = New Button()
        btnGuardar = New Button()
        btnRegresar = New Button()
        cbo_tipoUsuario = New ComboBox()
        Label4 = New Label()
        txt_nombre = New TextBox()
        Label3 = New Label()
        txt_password = New TextBox()
        txt_correo = New TextBox()
        Label2 = New Label()
        label1 = New Label()
        ErrorUsuarios = New ErrorProvider(components)
        ttpUsuarios = New ToolTip(components)
        CType(dgv_Usuarios, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(ErrorUsuarios, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_Usuarios
        ' 
        dgv_Usuarios.BackgroundColor = Color.White
        dgv_Usuarios.BorderStyle = BorderStyle.None
        dgv_Usuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_Usuarios.GridColor = Color.White
        dgv_Usuarios.Location = New Point(64, 210)
        dgv_Usuarios.Name = "dgv_Usuarios"
        dgv_Usuarios.Size = New Size(1016, 267)
        dgv_Usuarios.TabIndex = 7
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lbl_id)
        GroupBox1.Controls.Add(btnGuadarEdicion)
        GroupBox1.Controls.Add(btn_eliminar)
        GroupBox1.Controls.Add(btnGuardar)
        GroupBox1.Controls.Add(btnRegresar)
        GroupBox1.Controls.Add(cbo_tipoUsuario)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txt_nombre)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(txt_password)
        GroupBox1.Controls.Add(txt_correo)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(label1)
        GroupBox1.Location = New Point(64, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1016, 175)
        GroupBox1.TabIndex = 8
        GroupBox1.TabStop = False
        GroupBox1.Text = "Ingresar Usuarios Nuevos"
        ' 
        ' lbl_id
        ' 
        lbl_id.AutoSize = True
        lbl_id.ForeColor = Color.White
        lbl_id.Location = New Point(46, 128)
        lbl_id.Name = "lbl_id"
        lbl_id.Size = New Size(18, 15)
        lbl_id.TabIndex = 13
        lbl_id.Text = "ID"
        ' 
        ' btnGuadarEdicion
        ' 
        btnGuadarEdicion.BackColor = Color.YellowGreen
        btnGuadarEdicion.ForeColor = Color.White
        btnGuadarEdicion.Location = New Point(850, 56)
        btnGuadarEdicion.Name = "btnGuadarEdicion"
        btnGuadarEdicion.Size = New Size(135, 30)
        btnGuadarEdicion.TabIndex = 11
        btnGuadarEdicion.Text = "Guardar Cambio"
        btnGuadarEdicion.UseVisualStyleBackColor = False
        ' 
        ' btn_eliminar
        ' 
        btn_eliminar.BackColor = Color.DarkOrange
        btn_eliminar.ForeColor = Color.White
        btn_eliminar.Location = New Point(850, 92)
        btn_eliminar.Name = "btn_eliminar"
        btn_eliminar.Size = New Size(135, 30)
        btn_eliminar.TabIndex = 9
        btn_eliminar.Text = "Eliminar Registro"
        btn_eliminar.UseVisualStyleBackColor = False
        ' 
        ' btnGuardar
        ' 
        btnGuardar.BackColor = Color.ForestGreen
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(850, 20)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(135, 30)
        btnGuardar.TabIndex = 12
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnRegresar
        ' 
        btnRegresar.BackColor = Color.Maroon
        btnRegresar.ForeColor = Color.White
        btnRegresar.Location = New Point(850, 128)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(135, 30)
        btnRegresar.TabIndex = 10
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = False
        ' 
        ' cbo_tipoUsuario
        ' 
        cbo_tipoUsuario.FormattingEnabled = True
        cbo_tipoUsuario.Items.AddRange(New Object() {"Administrador", "Soporte técnico", "Paciente ", "Doctor", "Recepción"})
        cbo_tipoUsuario.Location = New Point(487, 70)
        cbo_tipoUsuario.Name = "cbo_tipoUsuario"
        cbo_tipoUsuario.Size = New Size(166, 23)
        cbo_tipoUsuario.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(366, 73)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 15)
        Label4.TabIndex = 7
        Label4.Text = "Tipo de usuario:"
        ' 
        ' txt_nombre
        ' 
        txt_nombre.Location = New Point(167, 32)
        txt_nombre.Name = "txt_nombre"
        txt_nombre.Size = New Size(166, 23)
        txt_nombre.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(47, 41)
        Label3.Name = "Label3"
        Label3.Size = New Size(54, 15)
        Label3.TabIndex = 5
        Label3.Text = "Nombre:"
        ' 
        ' txt_password
        ' 
        txt_password.Location = New Point(487, 32)
        txt_password.Name = "txt_password"
        txt_password.PasswordChar = "*"c
        txt_password.Size = New Size(166, 23)
        txt_password.TabIndex = 3
        ' 
        ' txt_correo
        ' 
        txt_correo.Location = New Point(167, 70)
        txt_correo.Name = "txt_correo"
        txt_correo.Size = New Size(166, 23)
        txt_correo.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(366, 35)
        Label2.Name = "Label2"
        Label2.Size = New Size(115, 15)
        Label2.TabIndex = 1
        Label2.Text = "Ingresar Contraseña:"
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Location = New Point(46, 78)
        label1.Name = "label1"
        label1.Size = New Size(89, 15)
        label1.TabIndex = 0
        label1.Text = "Ingresar correo:"
        ' 
        ' ErrorUsuarios
        ' 
        ErrorUsuarios.ContainerControl = Me
        ' 
        ' frmUsuarios
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1115, 510)
        Controls.Add(GroupBox1)
        Controls.Add(dgv_Usuarios)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmUsuarios"
        Text = "Usuarios"
        CType(dgv_Usuarios, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(ErrorUsuarios, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgv_Usuarios As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbo_tipoUsuario As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_nombre As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_password As TextBox
    Friend WithEvents txt_correo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents label1 As Label
    Friend WithEvents btnGuadarEdicion As Button
    Friend WithEvents btn_eliminar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnRegresar As Button
    Friend WithEvents lbl_id As Label
    Friend WithEvents ErrorUsuarios As ErrorProvider
    Friend WithEvents ttpUsuarios As ToolTip
End Class
