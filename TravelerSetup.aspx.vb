Imports System.data
Partial Class TravelerSetup
    Inherits System.Web.UI.Page

    ''' <summary>
    ''' http://geekswithblogs.net/dotNETvinz/archive/2009/02/22/gridview-insert-edit-update-and-delete--the-ado.net-way.aspx
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then



            Dim dsFuzzyAssyRoute As DataSet
            dsFuzzyAssyRoute = AssemblyDB.dsFuzzyAssyTravellerRoute(txtAssy.Text.Trim, ddlClass.SelectedValue)
            ViewState("AssyRouteTable") = dsFuzzyAssyRoute.Tables(0)
            GvAssy.DataSource = ViewState("AssyRouteTable")
            GvAssy.DataBind()
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then


            'Dim dsCustomer As System.Data.DataSet
            'dsCustomer = CustomerDB.GetActiveCustomer()
            'ddlCustomer.DataSource = dsCustomer.Tables("ActiveCustomer")
            'ddlCustomer.DataValueField = "CustomerCode"
            'ddlCustomer.DataTextField = "CustomerName"
            'ddlCustomer.DataBind()
            'ddlCustomer.SelectedIndex = 1

            Dim TClass As System.Data.DataTable
            TClass = WOWIP.GetOrderClass
            ddlClass.DataSource = TClass
            ddlClass.DataValueField = "ClassID"
            ddlClass.DataTextField = "ClassName"
            ddlClass.DataBind()
            ddlClass.SelectedIndex = 0

        End If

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
                    ' BindGridView(TravellerID)


                    Dim NewWindow As String = "window.open('ShowAssemblyRoute.aspx?TravellerID=" & TravellerID & "','_blank','width=1000, height=500,location=1, resizable=1, scrollbars=1, toolbar=0');"

                    ''http://www.w3schools.com/jsref/met_win_open.asp
                    



                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "nothing", NewWindow, True)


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

    Protected Sub GvAssy_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvAssy.RowDataBound
        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
        End If

        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            If e.Row.RowState = DataControlRowState.Normal Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
            ElseIf e.Row.RowState = DataControlRowState.Alternate Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
            End If
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim RowIndex As Integer
            RowIndex = e.Row.RowIndex




            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim MyDescription As String = e.Row.DataItem("AssyDescription").ToString
            If MyDescription.Trim.Length > 30 Then
                MyDescription = MyDescription.Trim.Substring(0, 30)
            End If

            Dim mysides As Integer = CType(e.Row.DataItem("SideCnt"), Integer)

       
            '    Dim myCust As String = e.Row.DataItem("CustomerName")
            '   Dim myCustCode As String = e.Row.DataItem("CustomerCode")
            Dim MyRev As String
            If Not (e.Row.DataItem("AssemblyRev").ToString.Trim = "") Then
                MyRev = e.Row.DataItem("AssemblyRev")
            Else
                MyRev = "N/A"
            End If


            Dim TravellerID As String = e.Row.DataItem("TravellerID")

            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "TravellerSetup4.aspx?Assy=" & myAssyNo & "&Rev=" & MyRev & "&Des=" & MyDescription & "&Sides=" & mysides & "&TravellerID=" & TravellerID

            ' myLink.NavigateUrl = "RMATest.aspx?Row=" & I & "&TravellerID=" & TravellerID

        End If

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

  
    Protected Sub GvAssy_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GvAssy.SelectedIndexChanged

    End Sub
End Class
