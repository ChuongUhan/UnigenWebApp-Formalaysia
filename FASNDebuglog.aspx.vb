
Partial Class FASNDebuglog
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then


            Dim Input As String = UCase(Request.QueryString("id"))
            Dim IDs() As String
            IDs = Input.Split("^")

            Dim mdsFADebugdetail As System.Data.DataSet
            mdsFADebugdetail = FALabDB.GetdsFASNDebugdetailInfo(IDs(0), IDs(1))
            If mdsFADebugdetail.Tables(0).Rows.Count = 0 Then
                Response.Write("<F4 > No Debug Data </F4>")
            Else
                GVDebugDetail.DataSource = mdsFADebugdetail.Tables(0)
                GVDebugDetail.DataBind()
            End If

        End If
    End Sub


End Class
