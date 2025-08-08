<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEspecialidad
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
        GroupBox1 = New GroupBox()
        btnGuadarEdicion = New Button()
        lbl_id = New Label()
        btn_eliminar = New Button()
        btnGuardar = New Button()
        btnRegresar = New Button()
        txtDescripcion = New TextBox()
        Label1 = New Label()
        dgv_especialidades = New DataGridView()
        ErrorEspecialidad = New ErrorProvider(components)
        ttpEspecialidad = New ToolTip(components)
        GroupBox1.SuspendLayout()
        CType(dgv_especialidades, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorEspecialidad, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnGuadarEdicion)
        GroupBox1.Controls.Add(lbl_id)
        GroupBox1.Controls.Add(btn_eliminar)
        GroupBox1.Controls.Add(btnGuardar)
        GroupBox1.Controls.Add(btnRegresar)
        GroupBox1.Controls.Add(txtDescripcion)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(28, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1035, 154)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Introduzca su especialidad"
        ' 
        ' btnGuadarEdicion
        ' 
        btnGuadarEdicion.BackColor = Color.YellowGreen
        btnGuadarEdicion.ForeColor = Color.White
        btnGuadarEdicion.Location = New Point(894, 47)
        btnGuadarEdicion.Name = "btnGuadarEdicion"
        btnGuadarEdicion.Size = New Size(135, 30)
        btnGuadarEdicion.TabIndex = 3
        btnGuadarEdicion.Text = "Guardar Cambio"
        btnGuadarEdicion.UseVisualStyleBackColor = False
        ' 
        ' lbl_id
        ' 
        lbl_id.AutoSize = True
        lbl_id.ForeColor = Color.White
        lbl_id.Location = New Point(319, 45)
        lbl_id.Name = "lbl_id"
        lbl_id.Size = New Size(18, 15)
        lbl_id.TabIndex = 4
        lbl_id.Text = "ID"
        ' 
        ' btn_eliminar
        ' 
        btn_eliminar.BackColor = Color.DarkOrange
        btn_eliminar.ForeColor = Color.White
        btn_eliminar.Location = New Point(894, 83)
        btn_eliminar.Name = "btn_eliminar"
        btn_eliminar.Size = New Size(135, 30)
        btn_eliminar.TabIndex = 2
        btn_eliminar.Text = "Eliminar Registro"
        btn_eliminar.UseVisualStyleBackColor = False
        ' 
        ' btnGuardar
        ' 
        btnGuardar.BackColor = Color.ForestGreen
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(894, 11)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(135, 30)
        btnGuardar.TabIndex = 3
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnRegresar
        ' 
        btnRegresar.BackColor = Color.Maroon
        btnRegresar.ForeColor = Color.White
        btnRegresar.Location = New Point(894, 119)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(135, 30)
        btnRegresar.TabIndex = 2
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = False
        ' 
        ' txtDescripcion
        ' 
        txtDescripcion.Location = New Point(124, 42)
        txtDescripcion.Name = "txtDescripcion"
        txtDescripcion.Size = New Size(157, 23)
        txtDescripcion.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(31, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(72, 15)
        Label1.TabIndex = 0
        Label1.Text = "Especialidad"
        ' 
        ' dgv_especialidades
        ' 
        dgv_especialidades.BackgroundColor = Color.White
        dgv_especialidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_especialidades.GridColor = Color.White
        dgv_especialidades.Location = New Point(28, 201)
        dgv_especialidades.Name = "dgv_especialidades"
        dgv_especialidades.Size = New Size(1035, 270)
        dgv_especialidades.TabIndex = 1
        ' 
        ' ErrorEspecialidad
        ' 
        ErrorEspecialidad.ContainerControl = Me
        ' 
        ' frmEspecialidad
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1115, 510)
        Controls.Add(dgv_especialidades)
        Controls.Add(GroupBox1)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmEspecialidad"
        Text = "Especialidad"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(dgv_especialidades, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorEspecialidad, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnRegresar As Button
    Friend WithEvents txtDescripcion As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents dgv_especialidades As DataGridView
    Friend WithEvents lbl_id As Label
    Friend WithEvents btn_eliminar As Button
    Friend WithEvents btnGuadarEdicion As Button
    Friend WithEvents ErrorEspecialidad As ErrorProvider
    Friend WithEvents ttpEspecialidad As ToolTip
End Class
