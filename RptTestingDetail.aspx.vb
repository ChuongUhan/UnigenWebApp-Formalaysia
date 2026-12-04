
Partial Class RptTestingDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then



            Dim Input As String = Request.QueryString("ID")

            Dim Myarry() As String
            Myarry = Input.Split("^")

            Dim SDate As String = Myarry(0)
            Dim EDate As String = Myarry(1)
            Dim Wo As String = Myarry(2)
            'Response.Write(SDate & "<br>")

            'Response.Write(EDate & "<br>")

            'Response.Write(Wo & "<br>")

            Dim dsTestdataByTimeWO As System.Data.DataSet
            dsTestdataByTimeWO = TestingBD.GetTestdataByTimeWO(SDate, EDate, Wo)
            GridView1.DataSource = dsTestdataByTimeWO.Tables(0)
            GridView1.DataBind()
        End If

    End Sub
End Class
