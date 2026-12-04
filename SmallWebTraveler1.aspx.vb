
Partial Class SmallWebTraveler1
    Inherits System.Web.UI.Page

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    '    Try
    '        If Not IsPostBack Then
    '            '' lblDate.Text = Date.Now
    '            lblDue2.Text = Session("DueDate")
    '            lblSdate2.Text = Session("SDate")
    '            lblPN2.Text = Session("AssyNo").ToString.ToUpper
    '            lblDesc2.Text = Session("Description")
    '            lblWo2.Text = Session("WO").ToString.ToUpper
    '            Label8.Text = ""

    '            lblDue1.Text = Session("DueDate")
    '            lblSdate1.Text = Session("SDate")
    '            lblPN1.Text = Session("AssyNo").ToString.ToUpper
    '            lblDesc1.Text = Session("Description")
    '            lblWo1.Text = Session("WO").ToString.ToUpper
    '            Label8.Text = ""






    '            Dim dsTravel As System.Data.DataSet
    '            dsTravel = WOWIP.GetProductionTraveller(Session("AssyNo").ToString)
    '            gvTraveler2.DataSource = dsTravel.Tables("ProductionTravler")
    '            gvTraveler2.DataBind()

    '            gvTraveler1.DataSource = dsTravel.Tables("ProductionTravler")
    '            gvTraveler1.DataBind()




    '        End If
    '    Catch ex As Exception
    '        Session("Exception") = ex
    '        Response.Redirect("ErrorPage.aspx")
    '    End Try
    'End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub
End Class
