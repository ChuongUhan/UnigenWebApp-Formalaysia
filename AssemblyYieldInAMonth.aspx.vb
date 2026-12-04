
Partial Class AssemblyYieldInAMonth
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim Input As String = Request.QueryString("ID")
            Dim Myarry() As String
            Myarry = Input.Split("^")

            Dim Month As String = Myarry(0)
            Dim ProcessID As Integer = Myarry(1)
            'Response.Write(Month & "<br>")
            'Response.Write(ProcessID & "<br>")
            Dim Process As String = Myarry(2)
            Label1.Text = Process & "Assembly Yield  in " & Month
            Dim dsAssemblyYieldInMonth As System.Data.DataSet
            dsAssemblyYieldInMonth = RPT.GetGivenMonthAssemblyYield(Month, ProcessID)

            GridView1.DataSource = dsAssemblyYieldInMonth.Tables(0)
            GridView1.DataBind()
        Catch ex As Exception

        End Try
    End Sub

End Class
