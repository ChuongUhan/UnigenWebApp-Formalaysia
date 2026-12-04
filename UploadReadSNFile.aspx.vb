Imports System.IO
Imports System.Data
Partial Class UploadReadSNFile
    Inherits System.Web.UI.Page

    Protected Sub NextClick(ByVal sender As Object, ByVal e As System.EventArgs)

        If HiddenField1.Value = 0 Then
            Literal2.Text = "<div style='background-color:Transparent;color:Red'>Need select process for Shop floor control</div>"
            Exit Sub
        End If
        MultiView1.ActiveViewIndex += 1
    End Sub
    Protected Sub PreviousClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MultiView1.ActiveViewIndex -= 1
    End Sub

    Protected Sub UpdateCheckListBox()
        ShopFloorSNScan.Items.Clear()
        For I As Integer = 0 To lstNewRoute.Items.Count - 1
            Dim MyCheckBoxItem As New ListItem
            MyCheckBoxItem.Text = lstNewRoute.Items(I).Text
            MyCheckBoxItem.Value = lstNewRoute.Items(I).Value
            ShopFloorSNScan.Items.Add(MyCheckBoxItem)
        Next
        HiddenField1.Value = ShopFloorSNScan.Items.Count
    End Sub
    Protected Sub Upload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Upload.Click


        Dim FileName As String
        lblStatus.Text = ""
        txtSNs.Text = ""
        If FileUpload1.HasFile = True Then

            'Dim FileSize As String
            Dim FileType As String
            'Dim SONumber() As String

            ' Dim StorDir As String = "\\192.168.1.70\D:\Uploads\"
            Dim StorDir As String = "G:\TempUploadFiles\"
            Try

                '' upload file to server
                Dim RootFileName() As String

                FileUpload1.SaveAs(StorDir & FileUpload1.FileName)

                FileName = FileUpload1.PostedFile.FileName
                RootFileName = FileName.Split("\")
                FileName = RootFileName(UBound(RootFileName))
                FileType = FileUpload1.PostedFile.ContentType

                If FileType <> "text/plain" Then
                    lblStatus.Text = "File Type has to be *.txt"
                    ViewState("Upload") = 0
                    Exit Sub

                End If
                '' read data from file 
                Dim fp As StreamReader
                fp = File.OpenText("G:\TempUploadFiles\" & FileName)
                '   fp = File.OpenText(Server.MapPath("C:\") & "test.txt")
                txtSNs.Text = fp.ReadToEnd()
                lblStatus.Text = "File Succesfully Read!"
                fp.Close()
                ViewState("Upload") = 1


            Catch err As Exception
                ViewState("Upload") = 0
                lblStatus.Text = "File Read failed. Reason is as follows <br><br>" & err.ToString()
            Finally

            End Try
        Else
            lblStatus.Text = "You have not specified a file."

        End If

    End Sub



    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then

            HiddenField1.Value = 0

            MultiView1.ActiveViewIndex = 0

            Dim mydsProcess As System.Data.DataSet
            mydsProcess = AssemblyDB.dsAllProcess
            lstprocess.DataSource = mydsProcess.Tables(0)
            lstprocess.DataTextField = "ProcessName"
            lstprocess.DataValueField = "ProcessID"
            lstprocess.DataBind()


            Dim Mydata As New WOWIP
            Dim dsNameList As DataSet
            dsNameList = Mydata.dsElephantAssyNamelist()
            DropDownNameList.DataSource = dsNameList.Tables(0)
            DropDownNameList.DataTextField = "NameList"
            DropDownNameList.DataValueField = "NameID"
            DropDownNameList.SelectedIndex = 0
            DropDownNameList.DataBind()

        End If
    End Sub

    Protected Sub imbtnRemove_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles imbtnRemove.Click
        If IsPostBack Then
            Try
                Dim i As Integer
                i = lstNewRoute.Items.Count
                If Not lstprocess.SelectedItem Is Nothing Then
                    Dim SelectItem As New ListItem
                    SelectItem.Text = lstprocess.SelectedItem.Text
                    SelectItem.Value = lstprocess.SelectedItem.Value


                    For Each lstNewRouteItem As ListItem In lstNewRoute.Items
                        If lstNewRouteItem.Value = SelectItem.Value Then
                            Literal2.Text = "<div style='background-color:Transparent;color:Red'>Item has been selected</div>"

                            Exit Sub
                        End If
                    Next
                    Literal2.Text = ""
                    lstNewRoute.Items.Add(SelectItem)
                    lstNewRoute.SelectedIndex = -1
                    UpdateCheckListBox()
                End If

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If

    End Sub

    Protected Sub ImbtnAdd_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImbtnAdd.Click

        If IsPostBack Then
            Try


                If lstNewRoute.SelectedIndex > -1 Then
                    Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                    Dim Temp As ListItem
                    Temp = lstNewRoute.Items(SelectedIndex)
                    lstNewRoute.Items.Remove(Temp)
                End If
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub btnUp_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnUp.Click
        If IsPostBack Then
            Try
                Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                If (SelectedIndex = -1) Then '' nothing selected
                    Exit Sub
                End If
                If (SelectedIndex = 0) Then '' // already at top of list  
                    Exit Sub
                End If
                Dim Temp As ListItem
                Temp = lstNewRoute.SelectedItem

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex - 1, Temp)
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub btnDown_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnDown.Click
        If IsPostBack Then


            Try


                Dim SelectedIndex As Integer = lstNewRoute.SelectedIndex
                If (SelectedIndex = -1) Then
                    Exit Sub
                End If
                '' // nothing selected
                If (SelectedIndex = lstNewRoute.Items.Count - 1) Then
                    Exit Sub
                End If
                ' already at top of list            
                Dim Temp As ListItem
                ' Dim Temp1 As ListItem
                Temp = lstNewRoute.SelectedItem
                '  Temp1 = lstbuffer.Items(SelectedIndex)
                SelectedIndex = lstNewRoute.SelectedIndex

                lstNewRoute.Items.Remove(Temp)
                lstNewRoute.Items.Insert(SelectedIndex + 1, Temp)
                UpdateCheckListBox()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Try


            Dim Mydata As New WOWIP

            Dim StrProcessID As String = ""

            For I As Integer = 0 To ShopFloorSNScan.Items.Count - 1
                StrProcessID = String.Concat(StrProcessID, "," & ShopFloorSNScan.Items(I).Value)

            Next
            If StrProcessID.Length > 1 Then StrProcessID = StrProcessID.Substring(1, StrProcessID.Length - 1)

            Mydata.InsertWOProcess(txtWO.Text.Trim.ToUpper, StrProcessID)
            '   Response.Write(DropDownNameList.SelectedItem.ToString & "<br />")
            '  Save(Sn)
            Dim str() As String
            str = txtSNs.Text.Split(Chr(10))

            Dim MyMessage As String

            For J As Integer = 0 To UBound(str)

                ' Response.Write(str(J).ToUpper.Trim)

                MyMessage = Mydata.InsertNewSNWO(txtWO.Text.Trim.ToUpper, str(J).ToUpper.Trim, DropDownNameList.SelectedItem.ToString)
                If MyMessage <> "OK" Then
                    '   Response.Write(MyMessage & "<br />")
                    TextBox1.Text = TextBox1.Text & vbCrLf & MyMessage
                End If
            Next
            txtSNs.Text = ""

            If TextBox1.Text = "" Then
                Response.Redirect("DataHome.aspx", False)
            End If
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub
End Class
