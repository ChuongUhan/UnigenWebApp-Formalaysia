
Partial Class AssemblyYieldInAWeek
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim Input As String = Request.QueryString("ID")
            Dim Myarry() As String
            Myarry = Input.Split("^")

            Dim Week As String = Myarry(0)
            Dim ProcessID As Integer = Myarry(1)
            'Response.Write(Month & "<br>")
            'Response.Write(ProcessID & "<br>")
            Dim Process As String = Myarry(2)
            Label1.Text = Process & "Assembly Yield  in " & Week
            Dim dsAssemblyYieldInWeek As System.Data.DataSet
            dsAssemblyYieldInWeek = RPT.GetGivenWeekAssemblyYield(Week, ProcessID)

            GridView1.DataSource = dsAssemblyYieldInWeek.Tables(0)
            GridView1.DataBind()
        Catch ex As Exception

        End Try
    End Sub


End Class
