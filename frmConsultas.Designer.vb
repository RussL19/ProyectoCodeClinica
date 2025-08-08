<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConsultas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConsultas))
        dgv_Consulta = New DataGridView()
        grpConsultas = New GroupBox()
        btnExportarExcel = New Button()
        Label13 = New Label()
        cboTratamiento = New ComboBox()
        dtpFecha = New DateTimePicker()
        cboDoctor = New ComboBox()
        Label12 = New Label()
        Label11 = New Label()
        cboPaciente = New ComboBox()
        txt_Estatura = New TextBox()
        txt_Peso = New TextBox()
        cboPrioridad = New ComboBox()
        txt_padecimientos = New TextBox()
        Label10 = New Label()
        lbl_id = New Label()
        btnGuadarEdicion = New Button()
        btn_eliminar = New Button()
        btnGuardar = New Button()
        btnRegresar = New Button()
        Label9 = New Label()
        Label8 = New Label()
        txt_sintomas = New TextBox()
        Label4 = New Label()
        txt_Temperatura = New TextBox()
        Label7 = New Label()
        txt_Presion = New TextBox()
        Label6 = New Label()
        txt_Alergias = New TextBox()
        Label5 = New Label()
        txt_numero = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        label1 = New Label()
        ErrorConsulta = New ErrorProvider(components)
        ttpConsulta = New ToolTip(components)
        CType(dgv_Consulta, ComponentModel.ISupportInitialize).BeginInit()
        grpConsultas.SuspendLayout()
        CType(ErrorConsulta, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_Consulta
        ' 
        dgv_Consulta.BackgroundColor = Color.White
        dgv_Consulta.BorderStyle = BorderStyle.None
        dgv_Consulta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_Consulta.GridColor = Color.White
        dgv_Consulta.Location = New Point(21, 200)
        dgv_Consulta.Name = "dgv_Consulta"
        dgv_Consulta.Size = New Size(1069, 278)
        dgv_Consulta.TabIndex = 7
        ' 
        ' grpConsultas
        ' 
        grpConsultas.Controls.Add(btnExportarExcel)
        grpConsultas.Controls.Add(Label13)
        grpConsultas.Controls.Add(cboTratamiento)
        grpConsultas.Controls.Add(dtpFecha)
        grpConsultas.Controls.Add(cboDoctor)
        grpConsultas.Controls.Add(Label12)
        grpConsultas.Controls.Add(Label11)
        grpConsultas.Controls.Add(cboPaciente)
        grpConsultas.Controls.Add(txt_Estatura)
        grpConsultas.Controls.Add(txt_Peso)
        grpConsultas.Controls.Add(cboPrioridad)
        grpConsultas.Controls.Add(txt_padecimientos)
        grpConsultas.Controls.Add(Label10)
        grpConsultas.Controls.Add(lbl_id)
        grpConsultas.Controls.Add(btnGuadarEdicion)
        grpConsultas.Controls.Add(btn_eliminar)
        grpConsultas.Controls.Add(btnGuardar)
        grpConsultas.Controls.Add(btnRegresar)
        grpConsultas.Controls.Add(Label9)
        grpConsultas.Controls.Add(Label8)
        grpConsultas.Controls.Add(txt_sintomas)
        grpConsultas.Controls.Add(Label4)
        grpConsultas.Controls.Add(txt_Temperatura)
        grpConsultas.Controls.Add(Label7)
        grpConsultas.Controls.Add(txt_Presion)
        grpConsultas.Controls.Add(Label6)
        grpConsultas.Controls.Add(txt_Alergias)
        grpConsultas.Controls.Add(Label5)
        grpConsultas.Controls.Add(txt_numero)
        grpConsultas.Controls.Add(Label3)
        grpConsultas.Controls.Add(Label2)
        grpConsultas.Controls.Add(label1)
        grpConsultas.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grpConsultas.Location = New Point(21, 12)
        grpConsultas.Name = "grpConsultas"
        grpConsultas.Size = New Size(1069, 167)
        grpConsultas.TabIndex = 6
        grpConsultas.TabStop = False
        grpConsultas.Text = "Ingrese los datos requeridos"
        ' 
        ' btnExportarExcel
        ' 
        btnExportarExcel.BackColor = Color.Transparent
        btnExportarExcel.BackgroundImage = CType(resources.GetObject("btnExportarExcel.BackgroundImage"), Image)
        btnExportarExcel.BackgroundImageLayout = ImageLayout.Stretch
        btnExportarExcel.FlatStyle = FlatStyle.Flat
        btnExportarExcel.ForeColor = Color.Transparent
        btnExportarExcel.Location = New Point(837, 13)
        btnExportarExcel.Name = "btnExportarExcel"
        btnExportarExcel.Size = New Size(64, 54)
        btnExportarExcel.TabIndex = 45
        btnExportarExcel.UseVisualStyleBackColor = False
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(557, 112)
        Label13.Name = "Label13"
        Label13.Size = New Size(73, 15)
        Label13.TabIndex = 44
        Label13.Text = "Tratamiento:"
        ' 
        ' cboTratamiento
        ' 
        cboTratamiento.FormattingEnabled = True
        cboTratamiento.Location = New Point(636, 108)
        cboTratamiento.Name = "cboTratamiento"
        cboTratamiento.Size = New Size(166, 23)
        cboTratamiento.TabIndex = 43
        ' 
        ' dtpFecha
        ' 
        dtpFecha.Format = DateTimePickerFormat.Short
        dtpFecha.Location = New Point(94, 83)
        dtpFecha.Name = "dtpFecha"
        dtpFecha.Size = New Size(166, 23)
        dtpFecha.TabIndex = 42
        ' 
        ' cboDoctor
        ' 
        cboDoctor.FormattingEnabled = True
        cboDoctor.Location = New Point(379, 105)
        cboDoctor.Name = "cboDoctor"
        cboDoctor.Size = New Size(166, 23)
        cboDoctor.TabIndex = 41
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(299, 108)
        Label12.Name = "Label12"
        Label12.Size = New Size(46, 15)
        Label12.TabIndex = 40
        Label12.Text = "Doctor:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(558, 84)
        Label11.Name = "Label11"
        Label11.Size = New Size(55, 15)
        Label11.TabIndex = 39
        Label11.Text = "Paciente:"
        ' 
        ' cboPaciente
        ' 
        cboPaciente.FormattingEnabled = True
        cboPaciente.Location = New Point(636, 79)
        cboPaciente.Name = "cboPaciente"
        cboPaciente.Size = New Size(166, 23)
        cboPaciente.TabIndex = 38
        ' 
        ' txt_Estatura
        ' 
        txt_Estatura.Location = New Point(636, 51)
        txt_Estatura.Name = "txt_Estatura"
        txt_Estatura.Size = New Size(166, 23)
        txt_Estatura.TabIndex = 37
        ' 
        ' txt_Peso
        ' 
        txt_Peso.Location = New Point(636, 22)
        txt_Peso.Name = "txt_Peso"
        txt_Peso.Size = New Size(166, 23)
        txt_Peso.TabIndex = 36
        ' 
        ' cboPrioridad
        ' 
        cboPrioridad.FormattingEnabled = True
        cboPrioridad.Items.AddRange(New Object() {"Alta", "Media", "Baja"})
        cboPrioridad.Location = New Point(94, 51)
        cboPrioridad.Name = "cboPrioridad"
        cboPrioridad.Size = New Size(166, 23)
        cboPrioridad.TabIndex = 35
        ' 
        ' txt_padecimientos
        ' 
        txt_padecimientos.Location = New Point(131, 138)
        txt_padecimientos.Name = "txt_padecimientos"
        txt_padecimientos.Size = New Size(400, 23)
        txt_padecimientos.TabIndex = 34
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(558, 54)
        Label10.Name = "Label10"
        Label10.Size = New Size(52, 15)
        Label10.TabIndex = 33
        Label10.Text = "Estatura:"
        ' 
        ' lbl_id
        ' 
        lbl_id.AutoSize = True
        lbl_id.ForeColor = Color.White
        lbl_id.Location = New Point(283, 16)
        lbl_id.Name = "lbl_id"
        lbl_id.Size = New Size(18, 15)
        lbl_id.TabIndex = 31
        lbl_id.Text = "ID"
        ' 
        ' btnGuadarEdicion
        ' 
        btnGuadarEdicion.BackColor = Color.YellowGreen
        btnGuadarEdicion.ForeColor = Color.White
        btnGuadarEdicion.Location = New Point(928, 49)
        btnGuadarEdicion.Name = "btnGuadarEdicion"
        btnGuadarEdicion.Size = New Size(135, 30)
        btnGuadarEdicion.TabIndex = 29
        btnGuadarEdicion.Text = "Guardar Cambio"
        btnGuadarEdicion.UseVisualStyleBackColor = False
        ' 
        ' btn_eliminar
        ' 
        btn_eliminar.BackColor = Color.DarkOrange
        btn_eliminar.ForeColor = Color.White
        btn_eliminar.Location = New Point(928, 85)
        btn_eliminar.Name = "btn_eliminar"
        btn_eliminar.Size = New Size(135, 30)
        btn_eliminar.TabIndex = 27
        btn_eliminar.Text = "Eliminar Registro"
        btn_eliminar.UseVisualStyleBackColor = False
        ' 
        ' btnGuardar
        ' 
        btnGuardar.BackColor = Color.ForestGreen
        btnGuardar.ForeColor = Color.White
        btnGuardar.Location = New Point(928, 13)
        btnGuardar.Name = "btnGuardar"
        btnGuardar.Size = New Size(135, 30)
        btnGuardar.TabIndex = 30
        btnGuardar.Text = "Guardar"
        btnGuardar.UseVisualStyleBackColor = False
        ' 
        ' btnRegresar
        ' 
        btnRegresar.BackColor = Color.Maroon
        btnRegresar.ForeColor = Color.White
        btnRegresar.Location = New Point(928, 121)
        btnRegresar.Name = "btnRegresar"
        btnRegresar.Size = New Size(135, 30)
        btnRegresar.TabIndex = 28
        btnRegresar.Text = "Regresar"
        btnRegresar.UseVisualStyleBackColor = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(558, 25)
        Label9.Name = "Label9"
        Label9.Size = New Size(35, 15)
        Label9.TabIndex = 19
        Label9.Text = "Peso:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(37, 144)
        Label8.Name = "Label8"
        Label8.Size = New Size(88, 15)
        Label8.TabIndex = 18
        Label8.Text = "Padecimientos:"
        ' 
        ' txt_sintomas
        ' 
        txt_sintomas.Location = New Point(94, 112)
        txt_sintomas.Name = "txt_sintomas"
        txt_sintomas.Size = New Size(167, 23)
        txt_sintomas.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(33, 113)
        Label4.Name = "Label4"
        Label4.Size = New Size(59, 15)
        Label4.TabIndex = 15
        Label4.Text = "Sintomas:"
        ' 
        ' txt_Temperatura
        ' 
        txt_Temperatura.Location = New Point(379, 80)
        txt_Temperatura.Name = "txt_Temperatura"
        txt_Temperatura.Size = New Size(166, 23)
        txt_Temperatura.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(297, 84)
        Label7.Name = "Label7"
        Label7.Size = New Size(76, 15)
        Label7.TabIndex = 13
        Label7.Text = "Temperatura:"
        ' 
        ' txt_Presion
        ' 
        txt_Presion.Location = New Point(379, 51)
        txt_Presion.Name = "txt_Presion"
        txt_Presion.Size = New Size(166, 23)
        txt_Presion.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(299, 54)
        Label6.Name = "Label6"
        Label6.Size = New Size(49, 15)
        Label6.TabIndex = 11
        Label6.Text = "Presion:"
        ' 
        ' txt_Alergias
        ' 
        txt_Alergias.Location = New Point(379, 22)
        txt_Alergias.Name = "txt_Alergias"
        txt_Alergias.Size = New Size(166, 23)
        txt_Alergias.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(299, 25)
        Label5.Name = "Label5"
        Label5.Size = New Size(52, 15)
        Label5.TabIndex = 9
        Label5.Text = "Alergias:"
        ' 
        ' txt_numero
        ' 
        txt_numero.Location = New Point(94, 22)
        txt_numero.Name = "txt_numero"
        txt_numero.Size = New Size(167, 23)
        txt_numero.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(34, 25)
        Label3.Name = "Label3"
        Label3.Size = New Size(54, 15)
        Label3.TabIndex = 5
        Label3.Text = "Número:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(34, 84)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 15)
        Label2.TabIndex = 1
        Label2.Text = "Fecha:"
        ' 
        ' label1
        ' 
        label1.AutoSize = True
        label1.Location = New Point(33, 54)
        label1.Name = "label1"
        label1.Size = New Size(58, 15)
        label1.TabIndex = 0
        label1.Text = "Prioridad:"
        ' 
        ' ErrorConsulta
        ' 
        ErrorConsulta.ContainerControl = Me
        ' 
        ' frmConsultas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1115, 510)
        Controls.Add(dgv_Consulta)
        Controls.Add(grpConsultas)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmConsultas"
        Text = "Consultas"
        CType(dgv_Consulta, ComponentModel.ISupportInitialize).EndInit()
        grpConsultas.ResumeLayout(False)
        grpConsultas.PerformLayout()
        CType(ErrorConsulta, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgv_Consulta As DataGridView
    Friend WithEvents grpConsultas As GroupBox
    Friend WithEvents Label10 As Label
    Friend WithEvents lbl_id As Label
    Friend WithEvents btnGuadarEdicion As Button
    Friend WithEvents btn_eliminar As Button
    Friend WithEvents btnGuardar As Button
    Friend WithEvents btnRegresar As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_sintomas As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_Temperatura As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_Presion As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_Alergias As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_numero As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents label1 As Label
    Friend WithEvents txt_padecimientos As TextBox
    Friend WithEvents cboPrioridad As ComboBox
    Friend WithEvents txt_Estatura As TextBox
    Friend WithEvents txt_Peso As TextBox
    Friend WithEvents cboPaciente As ComboBox
    Friend WithEvents cboDoctor As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents dtpFecha As DateTimePicker
    Friend WithEvents Label13 As Label
    Friend WithEvents cboTratamiento As ComboBox
    Friend WithEvents btnExportarExcel As Button
    Friend WithEvents ErrorConsulta As ErrorProvider
    Friend WithEvents ttpConsulta As ToolTip
End Class
