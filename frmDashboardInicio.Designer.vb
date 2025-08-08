<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboardInicio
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDashboardInicio))
        pbDashboard = New PictureBox()
        Label1 = New Label()
        CType(pbDashboard, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbDashboard
        ' 
        pbDashboard.BackgroundImage = CType(resources.GetObject("pbDashboard.BackgroundImage"), Image)
        pbDashboard.BackgroundImageLayout = ImageLayout.Zoom
        pbDashboard.Location = New Point(362, 136)
        pbDashboard.Name = "pbDashboard"
        pbDashboard.Size = New Size(407, 311)
        pbDashboard.TabIndex = 3
        pbDashboard.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.IndianRed
        Label1.Location = New Point(248, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(619, 21)
        Label1.TabIndex = 2
        Label1.Text = "¡Bienvenido estimado usuario, por favor seleccione una opción de la barra superior!"
        ' 
        ' frmDashboardInicio
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1115, 510)
        Controls.Add(pbDashboard)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmDashboardInicio"
        Text = "frmDashboardInicio"
        CType(pbDashboard, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbDashboard As PictureBox
    Friend WithEvents Label1 As Label
End Class
