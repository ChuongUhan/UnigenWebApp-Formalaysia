
Partial Class Receiving
    Inherits System.Web.UI.Page
    'Dim dsPackage As System.Data.DataSet
    'Dim dsReviving As System.Data.DataSet

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    '    If Not IsPostBack Then

    '        Try
    '            '  Session("UserID") = txtUserID.Text.Trim
    '            'Session("User") = dsUser.Tables(0).Rows(0).Item(1)


    '            lblUser.Text = Session("User")
    '            ViewState("GuideID") = Date.Now.Ticks.ToString + "."
    '            dsPackage = ReceivingDB.GetSMDPackage()

    '            ddlPackage.DataSource = dsPackage.Tables(0)
    '            ddlPackage.DataTextField = "PackageName"
    '            ddlPackage.DataValueField = "PackageID"
    '            ddlPackage.SelectedIndex = 0
    '            ViewState("PacakgeSelected") = ddlPackage.SelectedValue
    '            ddlPackage.DataBind()
    '            dsReviving = ReceivingDB.GetReceivingInspectionDetailTemplate
    '            gvReceiving.DataSource = dsReviving.Tables(0)
    '            gvReceiving.DataBind()
    '            txtDateReceived.Text = Date.Today
    '            txtDeteInspected.Text = Date.Today
    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try
    '    End If
    'End Sub
    'Protected Sub Page_Error(ByVal sender As Object, _
    '    ByVal e As System.EventArgs) Handles Me.Error
    '    Dim ex As Exception
    '    ex = Server.GetLastError
    '    Session("Exception") = ex
    '    Response.Redirect("ErrorPage.aspx", False)
    'End Sub


    'Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
    '    If IsPostBack Then

    '        Try




    '            Dim userID As String = lblUser.Text
    '            Dim PO As String = txtPO.Text.Trim


    '            Dim POQTY As Integer
    '            If txtPOQTY.Text.Trim = "" Then
    '                POQTY = 0
    '            Else
    '                POQTY = CType(txtPOQTY.Text, Integer)
    '            End If


    '            Dim ReceivedQty As Integer
    '            If txtQtyReceived.Text = "" Then
    '                ReceivedQty = 0
    '            Else
    '                ReceivedQty = CType(txtQtyReceived.Text, Integer)
    '            End If



    '            Dim AQLQty As Integer
    '            If txtAQLQty.Text = "" Then
    '                AQLQty = 0
    '            Else
    '                AQLQty = CType(txtAQLQty.Text, Integer)
    '            End If




    '            Dim DateCode As String = txtDateCode.Text.Trim

    '            Dim ROHS As Boolean
    '            If ddlROHS.SelectedValue = 1 Then
    '                ROHS = True
    '            Else
    '                ROHS = False
    '            End If
    '            Dim Pass As String
    '            If ddlPf.SelectedValue = 1 Then
    '                Pass = "P"
    '            Else
    '                Pass = "F"
    '            End If

    '            Dim Rev As String = txtRev.Text.Trim
    '            If Rev = "" Then

    '            End If
    '            Dim NCR As String = txtNCR.Text.Trim
    '            Dim ReceivedDate As String = txtDateReceived.Text.Trim
    '            Dim InspectedDete As String = txtDeteInspected.Text.Trim
    '            Dim UnigenPN As String = txtUnigenPN.Text.Trim
    '            Dim SupplierPN As String = txtSupplierPN.Text.Trim
    '            Dim Supplier As String = txtSupplier.Text.Trim
    '            Dim Vendor As String = txtVendor.Text.Trim

    '            Dim Description As String = txtDescription.Text.Trim

    '            Dim Value As String = txtValue.Text.Trim

    '            Dim Package As String = ddlPackage.SelectedItem.ToString
    '            ' Response.Write(Package)
    '            Dim TotalRejected As Integer
    '            If txtTotalRejected.Text.Trim = "" Then
    '                TotalRejected = 0
    '            Else
    '                TotalRejected = CType(txtTotalRejected.Text.Trim, Integer)
    '            End If
    '            Dim Comments As String = txtComments.Text.Trim
    '            For Each row As GridViewRow In gvReceiving.Rows
    '                Dim Demension As String
    '                Dim TolPlus As String
    '                Dim TolMinus As String
    '                Dim sample1 As String
    '                Dim sample2 As String
    '                Dim sample3 As String
    '                Dim AcceptOrReject As String
    '                Dim CaseName As String
    '                Dim Accept As Boolean
    '                CaseName = (CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
    '                Demension = (CType(CType(row.FindControl("txtDimension"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                TolPlus = (CType(CType(row.FindControl("txtTolPlus"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                TolMinus = CType(CType(row.FindControl("txtTolMinus"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
    '                sample1 = (CType(CType(row.FindControl("txtSample1"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                sample2 = (CType(CType(row.FindControl("txtSample2"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                sample3 = (CType(CType(row.FindControl("txtSample3"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                AcceptOrReject = CType(CType(row.FindControl("ddlAcc"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString

    '                If Demension.Trim <> "" And AcceptOrReject = 0 Then
    '                    lblError.Text = "Please select Accept/Reject for case " & CaseName
    '                    lblError.ForeColor = Drawing.Color.Red
    '                    Exit Sub
    '                Else
    '                    lblError.Text = ""
    '                End If

    '                If AcceptOrReject = 1 Then
    '                    Accept = True
    '                Else
    '                    Accept = False
    '                End If
    '            Next


    '            For Each row As GridViewRow In gvReceiving.Rows
    '                Dim Demension As String
    '                Dim TolPlus As String
    '                Dim TolMinus As String
    '                Dim sample1 As String
    '                Dim sample2 As String
    '                Dim sample3 As String
    '                Dim AcceptOrReject As String
    '                Dim CaseName As String
    '                Dim Accept As String
    '                CaseName = (CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text).ToString.Trim
    '                Demension = (CType(CType(row.FindControl("txtDimension"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                TolPlus = (CType(CType(row.FindControl("txtTolPlus"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                TolMinus = CType(CType(row.FindControl("txtTolMinus"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
    '                sample1 = (CType(CType(row.FindControl("txtSample1"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                sample2 = (CType(CType(row.FindControl("txtSample2"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                sample3 = (CType(CType(row.FindControl("txtSample3"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
    '                AcceptOrReject = CType(CType(row.FindControl("ddlAcc"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString
    '                If AcceptOrReject = 1 Then
    '                    Accept = "Accept"
    '                Else
    '                    Accept = "Reject"
    '                End If



    '                ReceivingDB.InsertReceivingInspectionALL(Session("User"), ReceivedDate, PO, _
    '                             POQTY, _
    '                             UnigenPN, _
    '                             Rev, _
    '                             Description, _
    '                             Value, _
    '                             InspectedDete, _
    '                             ReceivedQty, _
    '                             Package, _
    '                             AQLQty, _
    '                             Pass, _
    '                             Vendor, _
    '                             Supplier, _
    '                             SupplierPN, _
    '                             DateCode, _
    '                             ROHS, _
    '                             NCR, _
    '                             Comments, _
    '                              ViewState("GuideID") & PO, _
    '                             Demension, _
    '                             TolPlus, _
    '                             TolMinus, _
    '                             sample1, _
    '                             sample2, _
    '                             sample3, _
    '                            Accept)
    '            Next
    '            Response.Redirect("BounceReceiving.aspx", False)

    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try


    '    End If
    'End Sub

   
End Class
