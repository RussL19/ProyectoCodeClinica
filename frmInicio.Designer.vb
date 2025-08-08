<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInicio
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInicio))
        btnComenzar = New Button()
        Label1 = New Label()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' btnComenzar
        ' 
        btnComenzar.BackColor = Color.White
        btnComenzar.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnComenzar.ForeColor = Color.IndianRed
        btnComenzar.Location = New Point(202, 292)
        btnComenzar.Name = "btnComenzar"
        btnComenzar.Size = New Size(165, 48)
        btnComenzar.TabIndex = 1
        btnComenzar.Text = "Comenzar"
        btnComenzar.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.IndianRed
        Label1.Location = New Point(153, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(264, 32)
        Label1.TabIndex = 2
        Label1.Text = "¡Bienvenido al sistema!"
        Label1.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(223, 263)
        Label2.Name = "Label2"
        Label2.Size = New Size(128, 17)
        Label2.TabIndex = 3
        Label2.Text = "¡Da clic en el botón!"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmInicio
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Center
        ClientSize = New Size(594, 398)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnComenzar)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmInicio"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmInicio"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnComenzar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
End Class
