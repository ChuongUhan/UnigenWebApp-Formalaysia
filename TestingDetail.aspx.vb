
Partial Class TestingDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then


            Dim Sdate As String = Request.QueryString("Sdate")

            Dim Edate As String = Request.QueryString("Edate")

            Dim WO As String = Request.QueryString("WO")

            Dim ProcessID As Integer = Request.QueryString("ProcessID")
           

            Dim dsTestdataByTimeWO As System.Data.DataSet
            dsTestdataByTimeWO = TestingBD.GetTestdataByTimeWOProcessID(SDate, EDate, Wo, ProcessID)
            GridView1.DataSource = dsTestdataByTimeWO.Tables(0)
            GridView1.DataBind()
        End If

    End Sub
End Class
