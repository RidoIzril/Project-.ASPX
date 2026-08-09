Namespace uas
    Partial Class home
        Inherits System.Web.UI.Page

        Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
            ' Redirect to login if session is not set
            If Session("username") Is Nothing Then
                Response.Redirect("index.aspx")
            End If
        End Sub
    End Class
End Namespace
