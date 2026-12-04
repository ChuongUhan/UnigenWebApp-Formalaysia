
Partial Class MonthlyRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then


            Try


                Dim Myarry() As String
                Dim Input As String = Request.QueryString("ID")
                Myarry = Input.Split("^")

                Dim ProcessId As Integer = Myarry(0)
                Dim WO As String = Myarry(1)
                Dim AssyNo As String = Myarry(2)
                Dim Qty As Integer = Myarry(3)
                Dim ControlStation As String = Myarry(4)
                Dim Pqty As Integer = Myarry(5)
                Dim FQty As Integer = Myarry(6)
                Dim Cust As String = Myarry(7)
                Dim SDate As String = Myarry(8)
                Dim EDate As String = Myarry(9)

                lblCustomer.Text = Cust
                lblAssy.Text = AssyNo
                lblTotalPass.Text = Pqty
                lblTotalFail.Text = FQty
                lblControlPoint.Text = ControlStation
                lblWO.Text = WO
                lblQty.Text = Qty
                lblTimeRange.Text = "From " + SDate + " To " + EDate
                lblAllYield.Text = FormatPercent(Pqty / (Pqty + FQty))

                Dim dsRpt As New System.Data.DataSet
                dsRpt = RPT.GetTopNDefectCrossTable(WO, ProcessId, SDate, EDate)
                gvCrossTable.DataSource = dsRpt.Tables(0)
                gvCrossTable.DataBind()

            Catch ex As Exception
                Throw ex

            End Try
        End If
    End Sub
End Class
