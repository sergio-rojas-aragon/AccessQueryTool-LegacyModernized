<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class resultado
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
        Me.resultadogrid = New System.Windows.Forms.DataGridView()
        CType(Me.resultadogrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'resultadogrid
        '
        Me.resultadogrid.AllowUserToDeleteRows = False
        Me.resultadogrid.AllowUserToOrderColumns = True
        Me.resultadogrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.resultadogrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.resultadogrid.Location = New System.Drawing.Point(0, 0)
        Me.resultadogrid.Name = "resultadogrid"
        Me.resultadogrid.Size = New System.Drawing.Size(953, 498)
        Me.resultadogrid.TabIndex = 5
        '
        'resultado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(953, 498)
        Me.Controls.Add(Me.resultadogrid)
        Me.Name = "resultado"
        Me.Text = "resultado"
        CType(Me.resultadogrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents resultadogrid As System.Windows.Forms.DataGridView
End Class
