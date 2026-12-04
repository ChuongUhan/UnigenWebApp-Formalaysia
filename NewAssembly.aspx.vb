Imports System.Collections
Partial Class PCBAssembly_NewAssembly
    Inherits System.Web.UI.Page
    Dim MyHashTable As New Hashtable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dsCustomer As System.Data.DataSet
            dsCustomer = CustomerDB.GetActiveCustomer

            ddlCustomer.DataSource = dsCustomer.Tables(0)
            ddlCustomer.DataTextField = "CustomerName"
            ddlCustomer.DataValueField = "CustomerCode"
            ddlCustomer.SelectedIndex = 0
            ddlCustomer.DataBind()

            Dim mydsProcess As System.Data.DataSet
            mydsProcess = AssemblyDB.dsAllProcess
            ListBox1.DataSource = mydsProcess.Tables(0)
            ListBox1.DataTextField = "ProcessName"
            ListBox1.DataValueField = "ProcessID"
            ListBox1.DataBind()
        End If
    End Sub

    Protected Sub BtnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnSave.Click
        If IsPostBack Then
            Try


                If ddlCustomer.SelectedIndex = 0 Then
                    lblErr.Text = "*"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                End If

                If txtAssemblyNO.Text.Trim = "" Then
                    lblErr2.Text = "Assembly No is missing!"
                    lblErr2.ForeColor = Drawing.Color.Red
                    txtAssemblyNO.Focus()
                    Exit Sub
                End If

                If txtAssemblyName.Text.Trim = "" Then
                    lblErr2.Text = "Assembly Description is missing!"
                    lblErr2.ForeColor = Drawing.Color.Red
                    txtAssemblyName.Focus()
                    Exit Sub
                End If


                If lstSelectedProcess.Items.Count = 0 Then
                    lblErr2.Text = "Please select process name from the list!"
                    lblErr2.ForeColor = Drawing.Color.Red
                    lstSelectedProcess.Focus()
                    Exit Sub
                End If


                Dim I As Integer


                For I = 0 To lstSelectedProcess.Items.Count - 1
                    ' AssemblyDB.InsertNewAssembly(txtAssemblyName.Text.Trim, txtAssemblyNO.Text.Trim, txtRev.Text.Trim, ViewState("CustomerID").ToString.Trim, I, lstSelectedProcess.Items(I).Value)
                    AssemblyDB.InsertNewAssembly(txtAssemblyName.Text.Trim, txtAssemblyNO.Text.Trim, txtRev.Text.Trim, ViewState("CustomerID").ToString.Trim, I, MyListBox.Items(I).Text, ddlSides.SelectedValue)
                    'Response.Write(lstSelectedProcess.Items(I).Text)
                    'Response.Write("<br>")
                    'Response.Write(lstSelectedProcess.Items(I).Value)
                    'Response.Write("<br>")
                Next
                Response.Redirect("DataHome.aspx")
            Catch ex As Exception
                Throw ex
            End Try

        End If
    End Sub

    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged
        If IsPostBack Then
            ViewState("CustomerID") = ddlCustomer.SelectedValue
        End If

    End Sub


    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub btnUp_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnUp.Click
        If IsPostBack Then


            Dim SelectedIndex As Integer = lstSelectedProcess.SelectedIndex
            If (SelectedIndex = -1) Then '' nothing selected
                Exit Sub
            End If
            If (SelectedIndex = 0) Then '' // already at top of list  
                Exit Sub
            End If
            Dim Temp As ListItem
            Dim Temp1 As ListItem

            Temp = lstSelectedProcess.SelectedItem
            Temp1 = MyListBox.Items(SelectedIndex)

            lstSelectedProcess.Items.Remove(Temp)
            lstSelectedProcess.Items.Insert(SelectedIndex - 1, Temp)

            MyListBox.Items.Remove(Temp1)
            MyListBox.Items.Insert(SelectedIndex - 1, Temp1)
        End If
    End Sub

  

    Protected Sub btnDown_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnDown.Click
        If IsPostBack Then
            Dim SelectedIndex As Integer = lstSelectedProcess.SelectedIndex
            If (SelectedIndex = -1) Then
                Exit Sub
            End If
            '' // nothing selected
            If (SelectedIndex = lstSelectedProcess.Items.Count - 1) Then
                Exit Sub
            End If
            ' already at top of list            
            Dim Temp As ListItem
            Dim Temp1 As ListItem
            Temp = lstSelectedProcess.SelectedItem
            Temp1 = MyListBox.Items(SelectedIndex)
            SelectedIndex = lstSelectedProcess.SelectedIndex

            lstSelectedProcess.Items.Remove(Temp)
            lstSelectedProcess.Items.Insert(SelectedIndex + 1, Temp)


            MyListBox.Items.Remove(Temp1)
            MyListBox.Items.Insert(SelectedIndex + 1, Temp1)

        End If
    End Sub

   
    Protected Sub btnRigth_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnRigth.Click

        If IsPostBack Then
            Try
                If Not ListBox1.SelectedItem Is Nothing Then
                    lstSelectedProcess.Items.Add(ListBox1.SelectedItem)
                    MyListBox.Items.Add(ListBox1.SelectedValue)
                    lstSelectedProcess.SelectedIndex = -1
                    MyListBox.SelectedIndex = -1
                End If
            Catch ex As Exception
                Throw ex
            End Try
        End If
    End Sub

    Protected Sub btnLeft_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnLeft.Click

        If IsPostBack Then
            If lstSelectedProcess.SelectedIndex > -1 Then
                Dim SelectedIndex As Integer = lstSelectedProcess.SelectedIndex
                Dim Temp As ListItem
                Dim Temp1 As ListItem
                Temp = lstSelectedProcess.Items(SelectedIndex)
                Temp1 = MyListBox.Items(SelectedIndex)
                lstSelectedProcess.Items.Remove(Temp)
                MyListBox.Items.Remove(Temp1)
            End If
        End If

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
