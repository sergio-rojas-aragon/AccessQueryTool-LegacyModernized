<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class consultas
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
        Me.arbolview = New System.Windows.Forms.TreeView()
        Me.ipservidor = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.querys = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_aioempresa = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_mes = New System.Windows.Forms.TextBox()
        Me.txt_anio = New System.Windows.Forms.TextBox()
        Me.Group_empresas = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.chk_datos = New System.Windows.Forms.RadioButton()
        Me.chk_periodo = New System.Windows.Forms.RadioButton()
        Me.chk_nivelmestro = New System.Windows.Forms.RadioButton()
        Me.chk_empresa = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.chk_esinsert = New System.Windows.Forms.CheckBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txt_log = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.Group_empresas.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'arbolview
        '
        Me.arbolview.Location = New System.Drawing.Point(6, 19)
        Me.arbolview.Name = "arbolview"
        Me.arbolview.Size = New System.Drawing.Size(214, 344)
        Me.arbolview.TabIndex = 0
        '
        'ipservidor
        '
        Me.ipservidor.Location = New System.Drawing.Point(428, 6)
        Me.ipservidor.Name = "ipservidor"
        Me.ipservidor.Size = New System.Drawing.Size(108, 20)
        Me.ipservidor.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(360, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "IP Servidor:"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(786, 14)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(173, 51)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "Consultar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'querys
        '
        Me.querys.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.querys.Location = New System.Drawing.Point(6, 19)
        Me.querys.Multiline = True
        Me.querys.Name = "querys"
        Me.querys.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.querys.Size = New System.Drawing.Size(698, 183)
        Me.querys.TabIndex = 4
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.querys)
        Me.GroupBox1.Location = New System.Drawing.Point(253, 173)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(712, 236)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Querys"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 35)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Empresa:"
        '
        'txt_aioempresa
        '
        Me.txt_aioempresa.Location = New System.Drawing.Point(86, 32)
        Me.txt_aioempresa.Name = "txt_aioempresa"
        Me.txt_aioempresa.Size = New System.Drawing.Size(50, 20)
        Me.txt_aioempresa.TabIndex = 10
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(125, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Mes/Año"
        '
        'txt_mes
        '
        Me.txt_mes.Location = New System.Drawing.Point(212, 43)
        Me.txt_mes.Name = "txt_mes"
        Me.txt_mes.Size = New System.Drawing.Size(36, 20)
        Me.txt_mes.TabIndex = 14
        '
        'txt_anio
        '
        Me.txt_anio.Location = New System.Drawing.Point(254, 43)
        Me.txt_anio.Name = "txt_anio"
        Me.txt_anio.Size = New System.Drawing.Size(49, 20)
        Me.txt_anio.TabIndex = 15
        '
        'Group_empresas
        '
        Me.Group_empresas.Controls.Add(Me.GroupBox2)
        Me.Group_empresas.Controls.Add(Me.Label2)
        Me.Group_empresas.Controls.Add(Me.txt_aioempresa)
        Me.Group_empresas.Enabled = False
        Me.Group_empresas.Location = New System.Drawing.Point(253, 77)
        Me.Group_empresas.Name = "Group_empresas"
        Me.Group_empresas.Size = New System.Drawing.Size(503, 90)
        Me.Group_empresas.TabIndex = 16
        Me.Group_empresas.TabStop = False
        Me.Group_empresas.Text = "Empresas"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chk_datos)
        Me.GroupBox2.Controls.Add(Me.chk_periodo)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.txt_mes)
        Me.GroupBox2.Controls.Add(Me.txt_anio)
        Me.GroupBox2.Location = New System.Drawing.Point(142, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(338, 74)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Seleccion BD"
        '
        'chk_datos
        '
        Me.chk_datos.AutoSize = True
        Me.chk_datos.Location = New System.Drawing.Point(6, 19)
        Me.chk_datos.Name = "chk_datos"
        Me.chk_datos.Size = New System.Drawing.Size(53, 17)
        Me.chk_datos.TabIndex = 16
        Me.chk_datos.TabStop = True
        Me.chk_datos.Text = "Datos"
        Me.chk_datos.UseVisualStyleBackColor = True
        '
        'chk_periodo
        '
        Me.chk_periodo.AutoSize = True
        Me.chk_periodo.Location = New System.Drawing.Point(6, 44)
        Me.chk_periodo.Name = "chk_periodo"
        Me.chk_periodo.Size = New System.Drawing.Size(61, 17)
        Me.chk_periodo.TabIndex = 17
        Me.chk_periodo.TabStop = True
        Me.chk_periodo.Text = "Periodo"
        Me.chk_periodo.UseVisualStyleBackColor = True
        '
        'chk_nivelmestro
        '
        Me.chk_nivelmestro.AutoSize = True
        Me.chk_nivelmestro.Checked = True
        Me.chk_nivelmestro.Location = New System.Drawing.Point(253, 31)
        Me.chk_nivelmestro.Name = "chk_nivelmestro"
        Me.chk_nivelmestro.Size = New System.Drawing.Size(163, 17)
        Me.chk_nivelmestro.TabIndex = 16
        Me.chk_nivelmestro.TabStop = True
        Me.chk_nivelmestro.Text = "Nivel Principal (principal.mdb)"
        Me.chk_nivelmestro.UseVisualStyleBackColor = True
        '
        'chk_empresa
        '
        Me.chk_empresa.AutoSize = True
        Me.chk_empresa.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chk_empresa.Location = New System.Drawing.Point(253, 54)
        Me.chk_empresa.Name = "chk_empresa"
        Me.chk_empresa.Size = New System.Drawing.Size(66, 17)
        Me.chk_empresa.TabIndex = 17
        Me.chk_empresa.Text = "Empresa"
        Me.chk_empresa.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Button3)
        Me.GroupBox3.Controls.Add(Me.arbolview)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(229, 397)
        Me.GroupBox3.TabIndex = 18
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Explorador de Tablas"
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(6, 369)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(214, 23)
        Me.Button3.TabIndex = 1
        Me.Button3.Text = "Limpiar"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(786, 71)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(172, 45)
        Me.Button2.TabIndex = 19
        Me.Button2.Text = "Ver Tablas"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'chk_esinsert
        '
        Me.chk_esinsert.AutoSize = True
        Me.chk_esinsert.Location = New System.Drawing.Point(786, 146)
        Me.chk_esinsert.Name = "chk_esinsert"
        Me.chk_esinsert.Size = New System.Drawing.Size(67, 17)
        Me.chk_esinsert.TabIndex = 20
        Me.chk_esinsert.Text = "Es Insert"
        Me.chk_esinsert.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txt_log)
        Me.GroupBox4.Location = New System.Drawing.Point(18, 415)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(953, 107)
        Me.GroupBox4.TabIndex = 21
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Visor de Resultados"
        '
        'txt_log
        '
        Me.txt_log.Location = New System.Drawing.Point(6, 19)
        Me.txt_log.Multiline = True
        Me.txt_log.Name = "txt_log"
        Me.txt_log.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txt_log.Size = New System.Drawing.Size(939, 82)
        Me.txt_log.TabIndex = 0
        '
        'consultas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 524)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.chk_esinsert)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.chk_empresa)
        Me.Controls.Add(Me.Group_empresas)
        Me.Controls.Add(Me.chk_nivelmestro)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ipservidor)
        Me.Name = "consultas"
        Me.Text = "Consultas"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Group_empresas.ResumeLayout(False)
        Me.Group_empresas.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents arbolview As System.Windows.Forms.TreeView
    Friend WithEvents ipservidor As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents querys As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txt_aioempresa As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txt_mes As System.Windows.Forms.TextBox
    Friend WithEvents txt_anio As System.Windows.Forms.TextBox
    Friend WithEvents Group_empresas As System.Windows.Forms.GroupBox
    Friend WithEvents chk_empresa As System.Windows.Forms.RadioButton
    Friend WithEvents chk_nivelmestro As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents chk_periodo As System.Windows.Forms.RadioButton
    Friend WithEvents chk_datos As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents chk_esinsert As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents txt_log As System.Windows.Forms.TextBox

End Class
