Public Class FormDashboard
    Private Sub ButtonInventory_Click(sender As Object, e As EventArgs) Handles ButtonInventory.Click

        Dim f As New FormInventory

        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub ButtonReports_Click(sender As Object, e As EventArgs) Handles ButtonReports.Click

        Dim f As New FormReports

        f.MdiParent = Me
        f.Show()
    End Sub
End Class


