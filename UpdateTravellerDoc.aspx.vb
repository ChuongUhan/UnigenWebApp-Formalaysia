Imports System.data
Partial Class UpdateTravellerDoc
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim AssyNo As String = Request.QueryString("AssyNo")
            ViewState("AssyNo") = AssyNo
            If Not IsPostBack Then

                Dim dsFuzzyAssyRoute As DataSet
                dsFuzzyAssyRoute = AssemblyDB.dsFuzzyAssyTravellerRoute(AssyNo, 0)
                ViewState("AssyRouteTable") = dsFuzzyAssyRoute.Tables(0)
                GvAssy.DataSource = ViewState("AssyRouteTable")
                GvAssy.DataBind()
                Panel1.Enabled = False
                Panel1.Visible = False
            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try

    End Sub

    Protected Sub GvAssy_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GvAssy.RowCommand
        If IsPostBack Then
            Dim drwCurrentRow As System.Data.DataRow
            Dim TableAssyRoute As System.Data.DataTable
            If e.CommandName = "Select" Then
                If IsPostBack Then
                    Dim id As Integer
                    TableAssyRoute = CType(ViewState("AssyRouteTable"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableAssyRoute.Rows(id)
                    Dim TravellerID As String = drwCurrentRow.Item("TravellerID")
                    ViewState("AssyNoProfile") = drwCurrentRow.Item("AssemblyNO")
                    MyDatabind()
                    ' BindGridView(TravellerID)


                    '   Dim NewWindow As String = "window.open('UpdateAssemblyTravellerDoc.aspx?TravellerID=" & TravellerID & "','_blank','width=1000, height=600,location=1, resizable=1, scrollbars=1, toolbar=0');"

                    ''http://www.w3schools.com/jsref/met_win_open.asp
                    '   ScriptManager.RegisterStartupScript(Me, Me.GetType(), "nothing", NewWindow, True)



                    ViewState("TravellerID") = TravellerID

                    BindGridView(ViewState("TravellerID"))

                    Dim dsInstruction As DataSet = AssemblyDB.dsAssemblyTravellerInstruction(ViewState("TravellerID"))

                    If dsInstruction.Tables(0).Rows.Count > 0 Then
                        txtAssyInstruction.Text = dsInstruction.Tables(0).Rows(0).Item(0).ToString
                    Else
                        txtAssyInstruction.Text = ""
                    End If
                    Panel1.Enabled = True

                    Panel1.Visible = True

                    'Public Shared Sub RegisterStartupScript( _
                    'ByVal control As Control, _
                    'ByVal type As Type, _
                    'ByVal key As String, _
                    'ByVal script As String, _
                    'ByVal addScriptTags As Boolean _
                    ')

                End If
            End If
        End If
    End Sub


    Protected Sub GVRoute_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GVRoute.RowEditing
        If IsPostBack Then



            GVRoute.EditIndex = e.NewEditIndex
            GVRoute.Rows(e.NewEditIndex).Cells(2).BackColor = Drawing.Color.Red
            ' Dim TravellerID As String = GVRoute.Rows(e.NewEditIndex).Cells(5).Text
            BindGridView(ViewState("TravellerID"))
        End If
    End Sub

    Protected Sub GVRoute_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GVRoute.RowCancelingEdit
        If IsPostBack Then

            GVRoute.EditIndex = -1
            BindGridView(ViewState("TravellerID"))
        End If

    End Sub

    Protected Sub GVRoute_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GVRoute.RowUpdating
        If IsPostBack Then
            Try

                Dim index As Integer = e.RowIndex
                Dim dt As System.Data.DataTable = CType(ViewState("dt"), System.Data.DataTable)
                Dim SEQ As Integer = CType(dt.Rows(index)("SEQ"), Integer)
                GVRoute.Rows(e.RowIndex).Cells(2).BackColor = Drawing.Color.GreenYellow
                Dim Document As String = CType(GVRoute.Rows(e.RowIndex).FindControl("TextBox1"), System.Web.UI.WebControls.TextBox).Text
                CustomerDB.UpdateAssemblyProcessTravellerDoc(SEQ, Document)
                GVRoute.EditIndex = -1
                BindGridView(ViewState("TravellerID"))
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx")
            End Try
        End If

    End Sub


    Protected Sub BindGridView(ByVal TravellerID As String)
        Try
            Dim dsRoute As System.Data.DataSet
            dsRoute = CustomerDB.GetdsAssemblyRouteByTravellerIDForDocument(TravellerID)
            Dim dt As System.Data.DataTable = dsRoute.Tables(0)
            ViewState("dt") = dt
            GVRoute.DataSource = dt
            GVRoute.DataBind()
            GVRoute.Columns(0).ItemStyle.Width = 20
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try
            AssemblyDB.UpdateAssemblyTravellerInstruction(ViewState("TravellerID"), txtAssyInstruction.Text.Trim, RadStatus.SelectedValue, txtUserName.Text)
            Response.Redirect("UpdateTravellerDoc.aspx?AssyNO=" & ViewState("AssyNo"), False)
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try
    End Sub


    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Response.Write("<script language='javascript'> {self.close() }</script>")
    End Sub

    Protected Sub GvAssy_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GvAssy.SelectedIndexChanged

    End Sub
    ''' <summary>
    ''' For Oven setting as following 
    ''' </summary>
    ''' <remarks></remarks>
    Sub MyDatabind()
        Dim ds As DataSet
        ds = SMTOven.dsAssySMTProfile(ViewState("AssyNoProfile"))
        Gvd.DataSource = ds.Tables(0)
        Gvd.DataBind()
        BindProfileData(0)
    End Sub

    Protected Sub Gvd_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles Gvd.RowCancelingEdit
        If IsPostBack Then
            Gvd.EditIndex = -1
            MyDatabind()

        End If
    End Sub

   

    Protected Sub Gvd_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles Gvd.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim LinkTop As New System.Web.UI.WebControls.LinkButton
            Dim Blnk As New System.Web.UI.WebControls.LinkButton
            LinkTop = CType(e.Row.FindControl("LinkTop"), System.Web.UI.WebControls.LinkButton)
            Blnk = CType(e.Row.FindControl("LinkBottom"), System.Web.UI.WebControls.LinkButton)
        End If
    End Sub

    Protected Sub LinkBottom_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim link As LinkButton = CType(sender, LinkButton)
        Dim row As GridViewRow = CType(link.NamingContainer, GridViewRow)
        Dim txt1 As Label = CType(row.Cells(0).FindControl("LabelBID"), Label)
        BindProfileData(Integer.Parse(txt1.Text.Trim))
        ''get the Primary Key Value
        ' Dim RowID As Integer = row.RowIndex
        'BindData(ByVal ReciptID As Integer)
        ' Response.Write(RowID)
    End Sub





    Protected Sub LinkTop_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim link As LinkButton = CType(sender, LinkButton)
        Dim row As GridViewRow = CType(link.NamingContainer, GridViewRow)
        Dim txt1 As Label = CType(row.Cells(0).FindControl("LabelTID"), Label)

        ''get the Primary Key Value
        'Dim RowID As Integer = row.RowIndex
        BindProfileData(Integer.Parse(txt1.Text.Trim))
        '  Response.Write(RowID)
    End Sub


    Protected Sub Gvd_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles Gvd.RowEditing
        If IsPostBack Then
            Gvd.EditIndex = e.NewEditIndex
            MyDatabind()
        End If
    End Sub

    Protected Sub Gvd_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles Gvd.RowUpdating
        If IsPostBack Then
            Dim i As Integer = e.RowIndex
            Dim ddlTop As System.Web.UI.WebControls.DropDownList
            Dim ddlBottom As System.Web.UI.WebControls.DropDownList
            Dim ID As String
            ID = CType(Gvd.Rows(i).FindControl("LabelID1"), System.Web.UI.WebControls.Label).Text.Trim
            ddlTop = CType(Gvd.Rows(i).FindControl("ddlTop"), System.Web.UI.WebControls.DropDownList)
            ddlBottom = CType(Gvd.Rows(i).FindControl("ddlBottom"), System.Web.UI.WebControls.DropDownList)

            SMTOven.UpdateAssemblySMTProfile(Integer.Parse(ID), ddlTop.SelectedValue, ddlBottom.SelectedValue)
            Gvd.EditIndex = -1
            MyDatabind()
        End If
    End Sub

    Private Sub BindProfileData(ByVal ReciptID As Integer)
        Try
            Dim dsSMTOven As System.Data.DataSet
            dsSMTOven = SMTOven.dsSMTOvenTempSetting(ReciptID)
            GDVOven.DataSource = dsSMTOven.Tables(1)
            GDVOven.DataBind()
            GVRecipe.DataSource = dsSMTOven.Tables(0)
            GVRecipe.DataBind()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class
