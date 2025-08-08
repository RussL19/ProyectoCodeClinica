<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCrearCuenta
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
        label1 = New Label()
        Label2 = New Label()
        txt_correo = New TextBox()
        txt_password = New TextBox()
        btnGuardar = New Button()
        btnRegresar = New Button()
        Label3 = New Label()
        txtnombre = New TextBox()
        Label4 = New Label()
        GroupBox1 = New GroupBox()
        cbo_tipoUsuario = New ComboBox()
        ttpCrearCuenta = New ToolTip(components)
        ErrorCrearCuenta = New ErrorProvider(components)
        GroupBox1.SuspendLayout()
        CType(ErrorCrearCuenta, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        label1.Location = New Point(83, 83)
        label1.Name = "label1"
        label1.Size = New Size(104, 17)
        label1.TabIndex = 0
        label1.Text = "Ingresar correo:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        Label2.Location = New Point(83, 127)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 17)
        Label2.TabIndex = 1
        Label2.Text = "Ingresar Contraseña:"
        ' 
        ' txt_correo
        ' 
        txt_correo.Location = New Point(224, 82)
        txt_correo.Name = "txt_correo"
        txt_correo.Size = New Size(166, 23)
        txt_correo.TabIndex = 2
        ' 
        ' txt_password
        ' 
        txt_password.Location = New Point(224, 126)
        txt_password.Name = "txt_password"
        txt_password.PasswordChar = "*"c
        txt_password.Size = New Size(166, 23)
        txt_password.TabIndex = 3
        ' 
        ' btnGuardar
        ' 
        btnGuardar.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(192))
        btnGuardar.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(295, 237)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(119, 44)
        btnGuardar.TabIndex = 0
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnRegresar
        ' 
        btnRegresar.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(192))
        btnRegresar.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        btnRegresar.ForeColor = Color.White
        btnRegresar.Location = New Point(128, 237)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(119, 44)
        btnRegresar.TabIndex = 4
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = False
        btnRegresar.UseWaitCursor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        Label3.Location = New Point(83, 40)
        Label3.Name = "Label3"
        Label3.Size = New Size(61, 17)
        Label3.TabIndex = 5
        Label3.Text = "Nombre:"
        ' 
        ' txtnombre
        ' 
        txtnombre.Location = New Point(224, 39)
        txtnombre.Name = "txtnombre"
        txtnombre.Size = New Size(166, 23)
        txtnombre.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        Label4.Location = New Point(82, 168)
        Label4.Name = "Label4"
        Label4.Size = New Size(105, 17)
        Label4.TabIndex = 7
        Label4.Text = "Tipo de usuario:"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(cbo_tipoUsuario)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtnombre)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(btnRegresar)
        GroupBox1.Controls.Add(btnGuardar)
        GroupBox1.Controls.Add(txt_password)
        GroupBox1.Controls.Add(txt_correo)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(label1)
        GroupBox1.Location = New Point(29, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(551, 329)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "Ingresa tus datos para registrate"
        ' 
        ' cbo_tipoUsuario
        ' 
        cbo_tipoUsuario.FormattingEnabled = True
        cbo_tipoUsuario.Items.AddRange(New Object() {"Paciente "})
        cbo_tipoUsuario.Location = New Point(224, 167)
        cbo_tipoUsuario.Name = "cbo_tipoUsuario"
        cbo_tipoUsuario.Size = New Size(166, 23)
        cbo_tipoUsuario.TabIndex = 8
        ' 
        ' ErrorCrearCuenta
        ' 
        ErrorCrearCuenta.ContainerControl = Me
        ' 
        ' frmCrearCuenta
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(609, 358)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmCrearCuenta"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CrearCuenta"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(ErrorCrearCuenta, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_correo As TextBox
    Friend WithEvents txt_password As TextBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnRegresar As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents txtnombre As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cbo_tipoUsuario As ComboBox
    Friend WithEvents ttpCrearCuenta As ToolTip
    Friend WithEvents ErrorCrearCuenta As ErrorProvider
End Class
