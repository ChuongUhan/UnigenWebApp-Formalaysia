Imports System.data
Partial Class RMATest
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Row As String = UCase(Request.QueryString("Row").ToString)
        Dim TravellerID As String = UCase(Request.QueryString("TravellerID").ToString)

        Response.Write(Row & "</br>")

        Response.Write(TravellerID & "</br>")


        'If Not IsPostBack Then


        '    Dim myds As DataSet
        '    myds = AssemblyDB.dsAllProcess

        '    CheckBoxList1.DataSource = myds.Tables(0)
        '    CheckBoxList1.DataTextField = "ProcessName"
        '    CheckBoxList1.DataValueField = "ProcessID"
        '    CheckBoxList1.DataBind()
        'End If

    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim i As Integer

        For i = 0 To CheckBoxList1.Items.Count - 1

            If CheckBoxList1.Items.Item(i).Selected Then

                Response.Write(CheckBoxList1.Items.Item(i).Value)

            Else

            End If




        Next
    End Sub
End Class
