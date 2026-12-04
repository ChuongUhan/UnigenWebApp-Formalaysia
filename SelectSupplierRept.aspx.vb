Imports System.data

Partial Class SelectSupplierRept
    Inherits System.Web.UI.Page
    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            LblStart.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Sdate") = LblStart.Text
            FillSupplier(Session("Sdate"), Session("Edate"))

            FillMfger(Session("Sdate"), Session("Edate"))
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Edate") = lblEnd.Text
            FillSupplier(Session("Sdate"), Session("Edate"))
            FillMfger(Session("Sdate"), Session("Edate"))

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try
                LblStart.Text = Date.Now.ToShortDateString
                lblEnd.Text = Date.Now.ToShortDateString
                Session("Sdate") = LblStart.Text
                Session("Edate") = lblEnd.Text
                FillSupplier(Session("Sdate"), Session("Edate"))
                FillMfger(Session("Sdate"), Session("Edate"))
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If RtnSupplier.Checked = True Then

            If ddlSupplier.SelectedIndex = 0 Then


             
                lblErr.Text = "Need to select a supplier!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            Else
                lblErr.Text = ""
                Response.Redirect("RptSuplierSummary.aspx?ID=" & ddlSupplier.SelectedValue & "^" & ddlSupplier.SelectedItem.ToString & "^", False)
            End If


        ElseIf RbtnManufacturer.Checked = True Then

            If ddlMfger.SelectedIndex = 0 Then
                lblErr.Text = "Need to select a manufacturer!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            Else
                lblErr.Text = ""
                Response.Redirect("RptMfgerSummary.aspx?ID=" & ddlMfger.SelectedValue & "^" & ddlMfger.SelectedItem.ToString & "^", False)
            End If


            End If




    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click

        Response.Redirect("DataHome.aspx", False)
    End Sub


    Private Sub FillSupplier(ByVal Sdate As String, ByVal Edate As String)
        Dim dsSupplier As DataSet
        dsSupplier = ReceivingDB.GetSupplierForRpt(Sdate, Edate)
        ddlSupplier.DataSource = dsSupplier.Tables(0)
        ddlSupplier.DataValueField = "SupplierID"
        ddlSupplier.DataTextField = "Supplier"
        ddlSupplier.DataBind()
    End Sub



    Private Sub FillMfger(ByVal Sdate As String, ByVal Edate As String)
        Dim dsMfger As DataSet
        dsMfger = ReceivingDB.GetMfgerForRpt(Sdate, Edate)
        ddlMfger.DataSource = dsMfger.Tables(0)
        ddlMfger.DataValueField = "MfgerID"
        ddlMfger.DataTextField = "Manufacturer"
        ddlMfger.DataBind()
    End Sub


    Protected Sub RbtnManufacturer_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RbtnManufacturer.CheckedChanged
        If IsPostBack Then



            If RbtnManufacturer.Checked = True Then
                RtnSupplier.Checked = False
            Else
                RtnSupplier.Checked = True
            End If

        End If
    End Sub

    Protected Sub RtnSupplier_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RtnSupplier.CheckedChanged
        If IsPostBack Then



            If RtnSupplier.Checked = True Then
                RbtnManufacturer.Checked = False
            Else
                RbtnManufacturer.Checked = True
            End If
        End If
    End Sub
End Class
