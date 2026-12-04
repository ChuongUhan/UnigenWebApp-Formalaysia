
Partial Class UploadMPI
    Inherits System.Web.UI.Page
    Dim dsCust As System.Data.DataSet
    Dim dsAssy As System.Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dsCustomer As System.Data.DataSet
            dsCustomer = CustomerDB.GetActiveCustomer

            ddlCustomer.DataSource = dsCustomer.Tables(0)
            ddlCustomer.DataTextField = "CustomerName"
            ddlCustomer.DataValueField = "CustomerCode"
            ddlCustomer.SelectedIndex = 0
            ddlCustomer.DataBind()

        End If
    End Sub

    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged

        If IsPostBack Then
            Try
                dsAssy = AssemblyDB.dsCustomerAssembly(ddlCustomer.SelectedValue)
                If CType(ViewState("dsAssy"), System.Data.DataSet) Is Nothing Then
                    ViewState("dsAssy") = dsAssy
                    ddlAssembly.DataSource = CType(ViewState("dsAssy"), System.Data.DataSet).Tables(0)
                    ddlAssembly.DataTextField = "AssemblyNO"
                    ddlAssembly.DataValueField = "AssemblyNO"
                    ddlAssembly.SelectedIndex = 0
                    ddlAssembly.DataBind()
                End If
            Catch ex As Exception
                Throw ex

            End Try
        End If

    End Sub

 
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        If IsPostBack Then
            If ddlAssembly.SelectedValue = "Select One" Then
                lblErr2.Text = "Select Assembly Please!"
                lblErr2.ForeColor = Drawing.Color.Red
                Exit Sub
            ElseIf ddlAssembly.Text = "" Then

                lblErr2.Text = "Select Assembly Please!"
                lblErr2.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

        End If


        If FileUpload1.HasFile Then
            Try
                Dim FileName As String
                Dim FileSize As String
                Dim FileType As String

                ' Dim StorDir As String = "\\192.168.1.70\D:\Uploads\"
                Dim StorDir As String = "G:\WebMPI\"
                If FileUpload1.HasFile Then
                    Try
                        Dim RootFileName() As String

                        FileUpload1.SaveAs(StorDir & FileUpload1.FileName)

                        FileName = FileUpload1.PostedFile.FileName
                        RootFileName = FileName.Split("\")
                        FileName = RootFileName(UBound(RootFileName))
                        FileSize = FileUpload1.PostedFile.ContentLength
                        FileType = FileUpload1.PostedFile.ContentType
                        AssemblyDB.InsertNewNewMPI(StorDir, FileType, FileName, FileSize, ddlAssembly.SelectedValue)
                        Response.Redirect("DataHome.aspx")

                    Catch ex As Exception
                        lblErr2.Text = "ERROR: " & ex.Message.ToString()
                        lblErr2.ForeColor = Drawing.Color.Red

                        Exit Sub
                    End Try
                Else
                    lblErr2.Text = "You have not specified a file."
                    lblErr2.ForeColor = Drawing.Color.Red

                    Exit Sub
                End If
            Catch ex As Exception
                lblErr2.Text = "ERROR: " & ex.Message.ToString()
                lblErr2.ForeColor = Drawing.Color.Red

                Exit Sub
            End Try
        Else
            lblErr2.Text = "You have not specified the upload file."
            lblErr2.ForeColor = Drawing.Color.Red

            Exit Sub
        End If

    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub
End Class
