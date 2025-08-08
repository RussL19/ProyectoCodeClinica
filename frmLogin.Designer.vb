<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        btnIngresar = New Button()
        GroupBox1 = New GroupBox()
        btnCrearCuenta = New Button()
        txt_password = New TextBox()
        txt_correo = New TextBox()
        Label2 = New Label()
        label1 = New Label()
        ttpLogin = New ToolTip(components)
        ErrorLogin = New ErrorProvider(components)
        Label3 = New Label()
        GroupBox1.SuspendLayout()
        CType(ErrorLogin, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnIngresar
        ' 
        btnIngresar.BackColor = Color.MediumTurquoise
        btnIngresar.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        btnIngresar.ForeColor = Color.White
        btnIngresar.Location = New Point(303, 234)
        btnIngresar.Name = "btnIngresar"
        btnIngresar.Size = New Size(126, 38)
        btnIngresar.TabIndex = 0
        btnIngresar.Text = "Ingresar"
        btnIngresar.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(btnCrearCuenta)
        GroupBox1.Controls.Add(btnIngresar)
        GroupBox1.Controls.Add(txt_password)
        GroupBox1.Controls.Add(txt_correo)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(label1)
        GroupBox1.Location = New Point(24, 21)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(576, 344)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        ' 
        ' btnCrearCuenta
        ' 
        btnCrearCuenta.BackColor = Color.MediumTurquoise
        btnCrearCuenta.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        btnCrearCuenta.ForeColor = Color.White
        btnCrearCuenta.Location = New Point(142, 234)
        btnCrearCuenta.Name = "btnCrearCuenta"
        btnCrearCuenta.Size = New Size(126, 38)
        btnCrearCuenta.TabIndex = 4
        btnCrearCuenta.Text = "Crear Cuenta"
        btnCrearCuenta.UseVisualStyleBackColor = False
        btnCrearCuenta.UseWaitCursor = True
        ' 
        ' txt_password
        ' 
        txt_password.Location = New Point(213, 148)
        txt_password.Name = "txt_password"
        txt_password.PasswordChar = "*"c
        txt_password.Size = New Size(176, 23)
        txt_password.TabIndex = 3
        ' 
        ' txt_correo
        ' 
        txt_correo.Location = New Point(213, 104)
        txt_correo.Name = "txt_correo"
        txt_correo.Size = New Size(176, 23)
        txt_correo.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        Label2.Location = New Point(109, 154)
        Label2.Name = "Label2"
        Label2.Size = New Size(80, 17)
        Label2.TabIndex = 1
        Label2.Text = "Contraseña:"
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        label1.Location = New Point(109, 105)
        label1.Name = "label1"
        label1.Size = New Size(52, 17)
        label1.TabIndex = 0
        label1.Text = "Correo:"
        ' 
        ' ErrorLogin
        ' 
        ErrorLogin.ContainerControl = Me
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold)
        Label3.ForeColor = Color.IndianRed
        Label3.Location = New Point(118, 30)
        Label3.Name = "Label3"
        Label3.Size = New Size(348, 17)
        Label3.TabIndex = 5
        Label3.Text = "Ingresa tus datos. ¿No tienes cuenta? ¡Regístrate ahora!"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(625, 397)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inicio de Sesion"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(ErrorLogin, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnIngresar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txt_password As TextBox
    Friend WithEvents txt_correo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents label1 As Label
    Friend WithEvents btnCrearCuenta As Button
    Friend WithEvents ttpLogin As ToolTip
    Friend WithEvents ErrorLogin As ErrorProvider
    Friend WithEvents Label3 As Label

End Class
