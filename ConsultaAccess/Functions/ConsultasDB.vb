Imports System.Data.OleDb

Public Class ConsultasDB

    Public Function string_conexion(datosFormulario As DatosFormularioStruct) As DatosFormularioStruct

        Dim rutamaestro As String = ""

        If datosFormulario.ipServer = "192.168.1.219" Or datosFormulario.ipServer = "192.168.1.27" Then

            rutamaestro = Constantes.ruta_maestro_desa

        Else
            rutamaestro = Constantes.ruta_maestro
        End If


        If datosFormulario.esMaestro = True Then
            datosFormulario.strDBnombre = "maestro.mdb"
            datosFormulario.strConexion = Constantes.str_provider & "Data Source=\\" & datosFormulario.ipServer & rutamaestro & datosFormulario.strDBnombre & ";" & Constantes.str_pass
        Else
            If datosFormulario.datos = True Then
                datosFormulario.strDBnombre = datosFormulario.aioEmpresa.Trim.ToUpper & "datos.mdb"
                datosFormulario.strConexion = Constantes.str_provider & "Data Source=\\" & datosFormulario.ipServer & rutamaestro & "\" & datosFormulario.aioEmpresa.Trim.ToUpper & "\" & datosFormulario.strDBnombre & ";" & Constantes.str_pass
            End If
            If datosFormulario.periodo = True Then
                datosFormulario.strDBnombre = datosFormulario.aioEmpresa.Trim.ToUpper & "remun" & datosFormulario.strPeriodo_mes & datosFormulario.strPeriodo_anio & ".mdb"
                datosFormulario.strConexion = Constantes.str_provider & "Data Source=\\" & datosFormulario.ipServer & rutamaestro & "\" & datosFormulario.aioEmpresa.Trim.ToUpper & "\" & datosFormulario.strDBnombre & ";" & Constantes.str_pass
            End If
        End If

        Return datosFormulario
    End Function

    Public Function consultar(str_conexion As String, query As String, esInsert As Boolean) As ResultadoConsultasStruct


        Dim retorno As New ResultadoConsultasStruct


        If esInsert = True Then

            Using ado_conexion As New OleDbConnection(str_conexion)
                Try
                    Dim command As OleDbCommand = New OleDbCommand
                    command.CommandType = CommandType.Text
                    command.CommandText = query
                    command.Connection = ado_conexion
                    ado_conexion.Open()

                    Dim recordsAffected As Integer = command.ExecuteNonQuery()
                    If recordsAffected > 0 Then 'it worked

                        retorno.status = True
                        retorno.Descripcion = query & "..." & recordsAffected & " FILAS AFECTADAS."
                        Return retorno

                    Else
                        retorno.status = False
                        retorno.Descripcion = query & "...0 FILAS AFECTADAS."
                        Return retorno
                    End If
                Catch ex As Exception
                    retorno.status = False
                    retorno.Descripcion = ex.Message
                    Return retorno

                End Try
            End Using

        Else

            Using ado_conexion As New OleDbConnection(str_conexion)
                Try
                    Dim ado_dataadapter As New OleDbDataAdapter(query, ado_conexion)
                    Dim ds As New DataSet

                    ado_dataadapter.Fill(ds)

                    Dim resultados As New resultado

                    resultados.resultadogrid.DataSource = Nothing
                    resultados.resultadogrid.Rows.Clear()
                    resultados.resultadogrid.DataSource = ds.Tables(0)
                    resultados.Text = query
                    resultados.MdiParent = MdiForm
                    resultados.Show()

                    retorno.status = True
                    retorno.Descripcion = query & "...OK"

                Catch ex As Exception
                    retorno.status = False
                    retorno.Descripcion = ex.Message
                    Return retorno
                End Try



            End Using
        End If





        'llenarTree(IpServer)

    End Function

    Public Function llenarTree(str_conexion As String, txtBD As String) As ResultadoConsultasStruct

        Dim retorno As New ResultadoConsultasStruct
        Try
            Using ado_conexion As New OleDbConnection(str_conexion)
                Dim userTables As DataTable = Nothing
                Dim ds As New DataSet
                ' We only want user tables, not system tables
                Dim restrictions() As String = New String(3) {}
                restrictions(3) = "Table"
                ado_conexion.Open()
                ' Get list of user tables
                userTables = ado_conexion.GetSchema("Tables", restrictions)
                ado_conexion.Close()
                ' Add list of table names to listBox

                Dim mainNode As New TreeNode()
                mainNode.Name = txtBD
                mainNode.Text = txtBD
                consultas.arbolview.Nodes.Add(mainNode)

                Dim i As Integer
                For i = 0 To userTables.Rows.Count - 1 Step i + 1
                    System.Console.WriteLine(userTables.Rows(i)(0).ToString() & "---" & userTables.Rows(i)(1).ToString() & "---" & userTables.Rows(i)(2).ToString() & "---" & userTables.Rows(i)(3).ToString())

                    consultas.arbolview.Nodes(txtBD).Nodes.Add(userTables.Rows(i)(2).ToString())
                Next
            End Using

        Catch ex As Exception
            retorno.status = False
            retorno.Descripcion = ex.Message
            Return retorno
        End Try

    End Function


    Public Function validaTree(datosFormulario As DatosFormularioStruct) As Boolean

        Dim resultado As New DatosFormularioStruct
        resultado = string_conexion(datosFormulario)

        llenarTree(resultado.strConexion, resultado.strDBnombre)



    End Function

    Public Function validacionesForm() As Boolean


        Return True
    End Function


    Public Function validaConsultas(datosFormulario As DatosFormularioStruct) As ResultadoConsultasStruct

        Dim resultado As New DatosFormularioStruct
        resultado = string_conexion(datosFormulario)

        Dim retorno As New ResultadoConsultasStruct

        retorno = consultar(resultado.strConexion, resultado.strQuery, resultado.esInsert)

        Return retorno

    End Function
End Class
