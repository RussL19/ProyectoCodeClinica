<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPersonas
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
        dgv_Personas = New DataGridView()
        GroupBox1 = New GroupBox()
        Label12 = New Label()
        cbo_usuario = New ComboBox()
        txt_contactoEmer = New TextBox()
        Label11 = New Label()
        cbo_Sexo = New ComboBox()
        Label10 = New Label()
        dtp_fechaNacimiento = New DateTimePicker()
        btnGuadarEdicion = New Button()
        btn_eliminar = New Button()
        btnGuardar = New Button()
        btnRegresar = New Button()
        cbo_TipoSangre = New ComboBox()
        Label9 = New Label()
        Label8 = New Label()
        txt_edad = New TextBox()
        Label4 = New Label()
        txt_direccion = New TextBox()
        Label7 = New Label()
        txt_identificacion = New TextBox()
        Label6 = New Label()
        txt_apellidos = New TextBox()
        Label5 = New Label()
        txt_nombre = New TextBox()
        Label3 = New Label()
        txt_telefono = New TextBox()
        txt_correo = New TextBox()
        Label2 = New Label()
        label1 = New Label()
        lbl_id = New Label()
        ErrorPersonas = New ErrorProvider(components)
        ttpPersona = New ToolTip(components)
        CType(dgv_Personas, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(ErrorPersonas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_Personas
        ' 
        dgv_Personas.BackgroundColor = Color.White
        dgv_Personas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_Personas.Location = New Point(24, 208)
        dgv_Personas.Name = "dgv_Personas"
        dgv_Personas.Size = New Size(1057, 271)
        dgv_Personas.TabIndex = 7
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label12)
        GroupBox1.Controls.Add(cbo_usuario)
        GroupBox1.Controls.Add(txt_contactoEmer)
        GroupBox1.Controls.Add(Label11)
        GroupBox1.Controls.Add(cbo_Sexo)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(dtp_fechaNacimiento)
        GroupBox1.Controls.Add(btnGuadarEdicion)
        GroupBox1.Controls.Add(btn_eliminar)
        GroupBox1.Controls.Add(btnGuardar)
        GroupBox1.Controls.Add(btnRegresar)
        GroupBox1.Controls.Add(cbo_TipoSangre)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(txt_edad)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txt_direccion)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(txt_identificacion)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(txt_apellidos)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txt_nombre)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(txt_telefono)
        GroupBox1.Controls.Add(txt_correo)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(label1)
        GroupBox1.Location = New Point(24, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1057, 176)
        GroupBox1.TabIndex = 6
        GroupBox1.TabStop = False
        GroupBox1.Text = "Ingrese los datos requeridos"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(535, 101)
        Label12.Name = "Label12"
        Label12.Size = New Size(47, 15)
        Label12.TabIndex = 33
        Label12.Text = "Usuario"
        ' 
        ' cbo_usuario
        ' 
        cbo_usuario.FormattingEnabled = True
        cbo_usuario.Location = New Point(595, 98)
        cbo_usuario.Name = "cbo_usuario"
        cbo_usuario.Size = New Size(166, 23)
        cbo_usuario.TabIndex = 32
        ' 
        ' txt_contactoEmer
        ' 
        txt_contactoEmer.Location = New Point(682, 129)
        txt_contactoEmer.Name = "txt_contactoEmer"
        txt_contactoEmer.Size = New Size(196, 23)
        txt_contactoEmer.TabIndex = 31
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(536, 132)
        Label11.Name = "Label11"
        Label11.Size = New Size(140, 15)
        Label11.TabIndex = 30
        Label11.Text = "Contacto de emergencia:"
        ' 
        ' cbo_Sexo
        ' 
        cbo_Sexo.FormattingEnabled = True
        cbo_Sexo.Items.AddRange(New Object() {"Masculino", "Femenino", "No identificado"})
        cbo_Sexo.Location = New Point(595, 60)
        cbo_Sexo.Name = "cbo_Sexo"
        cbo_Sexo.Size = New Size(166, 23)
        cbo_Sexo.TabIndex = 29
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(13, 133)
        Label10.Name = "Label10"
        Label10.Size = New Size(122, 15)
        Label10.TabIndex = 28
        Label10.Text = "Fecha de Nacimiento:"
        ' 
        ' dtp_fechaNacimiento
        ' 
        dtp_fechaNacimiento.Format = DateTimePickerFormat.Short
        dtp_fechaNacimiento.Location = New Point(141, 129)
        dtp_fechaNacimiento.Name = "dtp_fechaNacimiento"
        dtp_fechaNacimiento.Size = New Size(122, 23)
        dtp_fechaNacimiento.TabIndex = 27
        ' 
        ' btnGuadarEdicion
        ' 
        btnGuadarEdicion.BackColor = Color.YellowGreen
        btnGuadarEdicion.ForeColor = Color.White
        btnGuadarEdicion.Location = New Point(904, 57)
        btnGuadarEdicion.Name = "btnGuadarEdicion"
        btnGuadarEdicion.Size = New Size(135, 30)
        btnGuadarEdicion.TabIndex = 25
        btnGuadarEdicion.Text = "Guardar Cambio"
        btnGuadarEdicion.UseVisualStyleBackColor = False
        ' 
        ' btn_eliminar
        ' 
        btn_eliminar.BackColor = Color.DarkOrange
        btn_eliminar.ForeColor = Color.White
        btn_eliminar.Location = New Point(904, 93)
        btn_eliminar.Name = "btn_eliminar"
        btn_eliminar.Size = New Size(135, 30)
        btn_eliminar.TabIndex = 23
        btn_eliminar.Text = "Eliminar Registro"
        btn_eliminar.UseVisualStyleBackColor = False
        ' 
        ' btnGuardar
        ' 
        btnGuardar.BackColor = Color.ForestGreen
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(904, 21)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(135, 30)
        btnGuardar.TabIndex = 26
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnRegresar
        ' 
        btnRegresar.BackColor = Color.Maroon
        btnRegresar.ForeColor = Color.White
        btnRegresar.Location = New Point(904, 129)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(135, 30)
        btnRegresar.TabIndex = 24
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = False
        ' 
        ' cbo_TipoSangre
        ' 
        cbo_TipoSangre.FormattingEnabled = True
        cbo_TipoSangre.Items.AddRange(New Object() {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"})
        cbo_TipoSangre.Location = New Point(357, 129)
        cbo_TipoSangre.Name = "cbo_TipoSangre"
        cbo_TipoSangre.Size = New Size(166, 23)
        cbo_TipoSangre.TabIndex = 22
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(263, 133)
        Label9.Name = "Label9"
        Label9.Size = New Size(88, 15)
        Label9.TabIndex = 19
        Label9.Text = "Tipo de Sangre:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(536, 63)
        Label8.Name = "Label8"
        Label8.Size = New Size(35, 15)
        Label8.TabIndex = 18
        Label8.Text = "Sexo:"
        ' 
        ' txt_edad
        ' 
        txt_edad.Location = New Point(595, 26)
        txt_edad.Name = "txt_edad"
        txt_edad.Size = New Size(167, 23)
        txt_edad.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(535, 29)
        Label4.Name = "Label4"
        Label4.Size = New Size(36, 15)
        Label4.TabIndex = 15
        Label4.Text = "Edad:"
        ' 
        ' txt_direccion
        ' 
        txt_direccion.Location = New Point(357, 94)
        txt_direccion.Name = "txt_direccion"
        txt_direccion.Size = New Size(166, 23)
        txt_direccion.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(263, 97)
        Label7.Name = "Label7"
        Label7.Size = New Size(60, 15)
        Label7.TabIndex = 13
        Label7.Text = "Direccion:"
        ' 
        ' txt_identificacion
        ' 
        txt_identificacion.Location = New Point(357, 60)
        txt_identificacion.Name = "txt_identificacion"
        txt_identificacion.Size = New Size(166, 23)
        txt_identificacion.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(263, 63)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 15)
        Label6.TabIndex = 11
        Label6.Text = "Identificación:"
        ' 
        ' txt_apellidos
        ' 
        txt_apellidos.Location = New Point(357, 26)
        txt_apellidos.Name = "txt_apellidos"
        txt_apellidos.Size = New Size(166, 23)
        txt_apellidos.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(263, 34)
        Label5.Name = "Label5"
        Label5.Size = New Size(59, 15)
        Label5.TabIndex = 9
        Label5.Text = "Apellidos:"
        ' 
        ' txt_nombre
        ' 
        txt_nombre.Location = New Point(75, 31)
        txt_nombre.Name = "txt_nombre"
        txt_nombre.Size = New Size(167, 23)
        txt_nombre.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(15, 34)
        Label3.Name = "Label3"
        Label3.Size = New Size(54, 15)
        Label3.TabIndex = 5
        Label3.Text = "Nombre:"
        ' 
        ' txt_telefono
        ' 
        txt_telefono.Location = New Point(75, 90)
        txt_telefono.Name = "txt_telefono"
        txt_telefono.Size = New Size(167, 23)
        txt_telefono.TabIndex = 3
        ' 
        ' txt_correo
        ' 
        txt_correo.Location = New Point(75, 60)
        txt_correo.Name = "txt_correo"
        txt_correo.Size = New Size(167, 23)
        txt_correo.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 15)
        Label2.TabIndex = 1
        Label2.Text = "Telefono:"
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Location = New Point(14, 63)
        label1.Name = "label1"
        label1.Size = New Size(46, 15)
        label1.TabIndex = 0
        label1.Text = "Correo:"
        ' 
        ' lbl_id
        ' 
        lbl_id.AutoSize = True
        lbl_id.ForeColor = Color.White
        lbl_id.Location = New Point(297, 9)
        lbl_id.Name = "lbl_id"
        lbl_id.Size = New Size(18, 15)
        lbl_id.TabIndex = 32
        lbl_id.Text = "ID"
        ' 
        ' ErrorPersonas
        ' 
        ErrorPersonas.ContainerControl = Me
        ' 
        ' ttpPersona
        ' 
        ttpPersona.BackColor = Color.White
        ' 
        ' frmPersonas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1115, 510)
        Controls.Add(lbl_id)
        Controls.Add(dgv_Personas)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmPersonas"
        Text = "Personas"
        CType(dgv_Personas, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(ErrorPersonas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgv_Personas As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbo_TipoSangre As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_edad As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_direccion As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_identificacion As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_apellidos As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_nombre As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_telefono As TextBox
    Friend WithEvents txt_correo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents label1 As Label
    Friend WithEvents btnGuadarEdicion As Button
    Friend WithEvents btn_eliminar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnRegresar As Button
    Friend WithEvents cbo_Sexo As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents dtp_fechaNacimiento As DateTimePicker
    Friend WithEvents txt_contactoEmer As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents cbo_usuario As ComboBox
    Friend WithEvents lbl_id As Label
    Friend WithEvents ErrorPersonas As ErrorProvider
    Friend WithEvents ttpPersona As ToolTip
End Class
