<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDashboard))
        btnSalir = New Button()
        MenuStrip1 = New MenuStrip()
        Inicio_Menu = New ToolStripMenuItem()
        Doctores_Menu = New ToolStripMenuItem()
        Especialidades_Menu = New ToolStripMenuItem()
        Personas_Menu = New ToolStripMenuItem()
        Usuarios_Menu = New ToolStripMenuItem()
        Consulta_Menu = New ToolStripMenuItem()
        tratamiento_Menu = New ToolStripMenuItem()
        CerrarSesionToolStripMenuItem = New ToolStripMenuItem()
        PanelContenedor = New Panel()
        Label1 = New Label()
        pbDashboard = New PictureBox()
        MenuStrip1.SuspendLayout()
        PanelContenedor.SuspendLayout()
        CType(pbDashboard, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnSalir
        ' 
        btnSalir.BackColor = Color.Red
        btnSalir.ForeColor = Color.White
        btnSalir.Location = New Point(1042, 559)
        btnSalir.Name = "btnSalir"
        btnSalir.Size = New Size(104, 33)
        btnSalir.TabIndex = 5
        btnSalir.Text = "Salir"
        btnSalir.UseVisualStyleBackColor = False
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.DodgerBlue
        MenuStrip1.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        MenuStrip1.GripMargin = New Padding(5, 0, 5, 0)
        MenuStrip1.Items.AddRange(New ToolStripItem() {Inicio_Menu, Doctores_Menu, Especialidades_Menu, Personas_Menu, Usuarios_Menu, Consulta_Menu, tratamiento_Menu, CerrarSesionToolStripMenuItem})
        MenuStrip1.LayoutStyle = ToolStripLayoutStyle.Flow
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Margin = New Padding(15, 0, 15, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(10, 0, 10, 0)
        MenuStrip1.Size = New Size(1168, 21)
        MenuStrip1.TabIndex = 1
        MenuStrip1.Text = "Menu"
        ' 
        ' Inicio_Menu
        ' 
        Inicio_Menu.BackColor = Color.DodgerBlue
        Inicio_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Inicio_Menu.ForeColor = Color.White
        Inicio_Menu.Margin = New Padding(15, 0, 15, 0)
        Inicio_Menu.Name = "Inicio_Menu"
        Inicio_Menu.Padding = New Padding(5, 0, 5, 0)
        Inicio_Menu.Size = New Size(57, 21)
        Inicio_Menu.Text = "Inicio"
        Inicio_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' Doctores_Menu
        ' 
        Doctores_Menu.BackColor = Color.DodgerBlue
        Doctores_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Doctores_Menu.ForeColor = Color.White
        Doctores_Menu.Margin = New Padding(15, 0, 15, 0)
        Doctores_Menu.Name = "Doctores_Menu"
        Doctores_Menu.Padding = New Padding(5, 0, 5, 0)
        Doctores_Menu.Size = New Size(78, 21)
        Doctores_Menu.Text = "Doctores"
        Doctores_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' Especialidades_Menu
        ' 
        Especialidades_Menu.BackColor = Color.DodgerBlue
        Especialidades_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Especialidades_Menu.ForeColor = Color.White
        Especialidades_Menu.Margin = New Padding(15, 0, 15, 0)
        Especialidades_Menu.Name = "Especialidades_Menu"
        Especialidades_Menu.Padding = New Padding(5, 0, 5, 0)
        Especialidades_Menu.Size = New Size(111, 21)
        Especialidades_Menu.Text = "Especialidades"
        Especialidades_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' Personas_Menu
        ' 
        Personas_Menu.BackColor = Color.DodgerBlue
        Personas_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Personas_Menu.ForeColor = Color.White
        Personas_Menu.Margin = New Padding(15, 0, 15, 0)
        Personas_Menu.Name = "Personas_Menu"
        Personas_Menu.Padding = New Padding(5, 0, 5, 0)
        Personas_Menu.Size = New Size(79, 21)
        Personas_Menu.Text = "Personas"
        Personas_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' Usuarios_Menu
        ' 
        Usuarios_Menu.BackColor = Color.DodgerBlue
        Usuarios_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Usuarios_Menu.ForeColor = Color.White
        Usuarios_Menu.Margin = New Padding(15, 0, 15, 0)
        Usuarios_Menu.Name = "Usuarios_Menu"
        Usuarios_Menu.Padding = New Padding(5, 0, 5, 0)
        Usuarios_Menu.Size = New Size(77, 21)
        Usuarios_Menu.Text = "Usuarios"
        Usuarios_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' Consulta_Menu
        ' 
        Consulta_Menu.BackColor = Color.DodgerBlue
        Consulta_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        Consulta_Menu.ForeColor = Color.White
        Consulta_Menu.Margin = New Padding(15, 0, 15, 0)
        Consulta_Menu.Name = "Consulta_Menu"
        Consulta_Menu.Padding = New Padding(5, 0, 5, 0)
        Consulta_Menu.Size = New Size(82, 21)
        Consulta_Menu.Text = "Consultas"
        Consulta_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' tratamiento_Menu
        ' 
        tratamiento_Menu.BackColor = Color.DodgerBlue
        tratamiento_Menu.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        tratamiento_Menu.ForeColor = Color.White
        tratamiento_Menu.Margin = New Padding(15, 0, 15, 0)
        tratamiento_Menu.Name = "tratamiento_Menu"
        tratamiento_Menu.Padding = New Padding(5, 0, 5, 0)
        tratamiento_Menu.Size = New Size(105, 21)
        tratamiento_Menu.Text = "Tratamientos"
        tratamiento_Menu.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' CerrarSesionToolStripMenuItem
        ' 
        CerrarSesionToolStripMenuItem.BackColor = Color.DodgerBlue
        CerrarSesionToolStripMenuItem.Font = New Font("Segoe UI Black", 9.75F, FontStyle.Bold)
        CerrarSesionToolStripMenuItem.ForeColor = Color.White
        CerrarSesionToolStripMenuItem.Margin = New Padding(15, 0, 15, 0)
        CerrarSesionToolStripMenuItem.Name = "CerrarSesionToolStripMenuItem"
        CerrarSesionToolStripMenuItem.Padding = New Padding(5, 0, 5, 0)
        CerrarSesionToolStripMenuItem.Size = New Size(105, 21)
        CerrarSesionToolStripMenuItem.Text = "Cerrar sesion"
        CerrarSesionToolStripMenuItem.TextDirection = ToolStripTextDirection.Horizontal
        ' 
        ' PanelContenedor
        ' 
        PanelContenedor.BackgroundImageLayout = ImageLayout.Zoom
        PanelContenedor.Controls.Add(pbDashboard)
        PanelContenedor.Controls.Add(Label1)
        PanelContenedor.Location = New Point(31, 39)
        PanelContenedor.Name = "PanelContenedor"
        PanelContenedor.Size = New Size(1115, 510)
        PanelContenedor.TabIndex = 6
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.IndianRed
        Label1.Location = New Point(248, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(619, 21)
        Label1.TabIndex = 0
        Label1.Text = "¡Bienvenido estimado usuario, por favor seleccione una opción de la barra superior!"
        ' 
        ' pbDashboard
        ' 
        pbDashboard.BackgroundImage = CType(resources.GetObject("pbDashboard.BackgroundImage"), Image)
        pbDashboard.BackgroundImageLayout = ImageLayout.Zoom
        pbDashboard.Location = New Point(362, 149)
        pbDashboard.Name = "pbDashboard"
        pbDashboard.Size = New Size(407, 311)
        pbDashboard.TabIndex = 1
        pbDashboard.TabStop = False
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1168, 600)
        Controls.Add(btnSalir)
        Controls.Add(PanelContenedor)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.None
        MainMenuStrip = MenuStrip1
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        PanelContenedor.ResumeLayout(False)
        PanelContenedor.PerformLayout()
        CType(pbDashboard, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnSalir As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents Inicio_Menu As ToolStripMenuItem
    Friend WithEvents Doctores_Menu As ToolStripMenuItem
    Friend WithEvents Especialidades_Menu As ToolStripMenuItem
    Friend WithEvents Usuarios_Menu As ToolStripMenuItem
    Friend WithEvents Personas_Menu As ToolStripMenuItem
    Friend WithEvents CerrarSesionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PanelContenedor As Panel
    Friend WithEvents Consulta_Menu As ToolStripMenuItem
    Friend WithEvents tratamiento_Menu As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents pbDashboard As PictureBox
End Class
