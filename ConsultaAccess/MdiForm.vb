Public Class MdiForm

    Private Sub MdiForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        consultas.MdiParent = Me
        consultas.Show()


    End Sub
End Class