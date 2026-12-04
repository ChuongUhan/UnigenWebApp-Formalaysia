Imports System.Data.DataTable
Imports System.Data
Partial Class Assy_Profile
    Inherits System.Web.UI.Page

    '''http://www.williablog.net/williablog/post/2009/06/18/Working-with-Buttons-inside-a-GridView-Control.aspx


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then
            MyDatabind()
        End If


    End Sub

    Sub MyDatabind()
        Dim ds As DataSet
        ds = SMTOven.dsLinkAssySMTProfile(txtAssy.Text.Trim)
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

    'Protected Sub Gvd_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles Gvd.RowCommand
    '    '  Dim drwCurrentRow As System.Data.DataRow
    '    '  Dim TableReceivingRecordSession As System.Data.DataTable

    '    If e.CommandName = "SelectT" Then
    '        If IsPostBack Then

    '<ItemTemplate>
    '    <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="SelectT" CommandArgument='<%# Gvd.Rows.Count.ToString() %>'
    '        Text='<%# Bind("T_Recipe_Name") %>'></asp:LinkButton>
    '</ItemTemplate>

    '            Dim id As Integer

    '            'id = Convert.ToInt32(e.CommandArgument)
    '            Response.Write(e.CommandArgument)
    '            '   TableReceivingRecordSession = CType(ViewState("ReceivingRecord"), System.Data.DataTable)

    '            'drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
    '            ''id = drwCurrentRow.Item(0)
    '            '' Response.Redirect("RptFQA.aspx?ID=" & drwCurrentRow.Item("ReceivingID"))
    '            'Dim dsReceivingDetail As System.Data.DataSet
    '            'dsReceivingDetail = RPT.GetdsReceivingRecordDetail(drwCurrentRow.Item("ReceivingID"))

    '            'GridView1.DataSource = dsReceivingDetail.Tables(0)
    '            Response.Write("T")
    '        End If
    '    End If



    '    If e.CommandName = "SelectB" Then


    '<asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" CommandName="SelectB" CommandArgument='<%# Gvd.Rows.Count.ToString() %>'
    '    Text='<%# Bind("B_Recipe_Name") %>'></asp:LinkButton>
    '        If IsPostBack Then


    '            '  Dim wo As String
    '            ' Dim id As Integer

    '            ' TableReceivingRecordSession = CType(ViewState("ReceivingRecord"), System.Data.DataTable)

    '            '  id = Convert.ToInt32(e.CommandArgument)
    '            'drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
    '            ''id = drwCurrentRow.Item(0)
    '            '' Response.Redirect("RptFQA.aspx?ID=" & drwCurrentRow.Item("ReceivingID"))
    '            'Dim dsReceivingDetail As System.Data.DataSet
    '            'dsReceivingDetail = RPT.GetdsReceivingRecordDetail(drwCurrentRow.Item("ReceivingID"))

    '            'GridView1.DataSource = dsReceivingDetail.Tables(0)


    '            Response.Write("b")
    '        End If
    '    End If



    'End Sub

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


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
