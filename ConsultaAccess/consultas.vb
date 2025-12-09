Imports System.Data.OleDb

Public Class consultas

    Dim consultaDB As ConsultasDB

    Public Sub New()
        InitializeComponent()
        consultaDB = New ConsultasDB()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


        If validacionesForm() = True Then
            Dim datosFormulario As New DatosFormularioStruct
            Dim retorno As New ResultadoConsultasStruct
            datosFormulario = recogeform()

            retorno = consultaDB.validaConsultas(datosFormulario)

            txt_log.Text = retorno.Descripcion & vbCrLf & txt_log.Text


        End If

    End Sub

    Private Sub querys_KeyDown(sender As Object, e As KeyEventArgs) Handles querys.KeyDown
        If e.KeyCode = Keys.F5 Then
            If validacionesForm() = True Then

            End If
        End If
    End Sub




    Private Sub arbolview_DoubleClick(sender As Object, e As EventArgs) Handles arbolview.DoubleClick
        querys.Text &= arbolview.SelectedNode.Text

    End Sub




    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If validacionesForm() = True Then
            Dim datosFormulario As New DatosFormularioStruct


            datosFormulario = recogeForm()

            consultaDB.validaTree(datosFormulario)

        End If


    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles chk_empresa.CheckedChanged
        If chk_empresa.Checked = True Then
            Group_empresas.Enabled = True
        Else
            Group_empresas.Enabled = False

        End If
    End Sub

    Public Function validacionesForm() As Boolean


        Return True
    End Function


    Public Function recogeForm() As DatosFormularioStruct
        Dim datosFormulario As New DatosFormularioStruct
        datosFormulario.esMaestro = chk_nivelmestro.Checked
        datosFormulario.datos = chk_datos.Checked
        datosFormulario.periodo = chk_periodo.Checked
        datosFormulario.ipServer = ipservidor.Text
        datosFormulario.aioEmpresa = txt_aioempresa.Text
        datosFormulario.strPeriodo_mes = txt_mes.Text
        datosFormulario.strPeriodo_anio = txt_anio.Text
        datosFormulario.strQuery = querys.Text
        datosFormulario.esInsert = chk_esinsert.Checked
        Return datosFormulario

    End Function

    Private Sub chk_datos_CheckedChanged(sender As Object, e As EventArgs) Handles chk_datos.CheckedChanged

    End Sub
End Class
