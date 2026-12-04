Imports System.data
Imports System.IO
''Imports Microsoft.Office.Interop.Owc11
Partial Class HDDEraseDetail
    Inherits System.Web.UI.Page
    Dim dsHDDSO As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       
        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("ID")
            ViewState("Summary") = Input
            Try
                ' Dim dsHDDSO As DataSetate

                dsHDDSO = HDDSN.GetdsHDDProcessDetail(Input)
                ViewState("SO") = dsHDDSO
                Dim dt As System.Data.DataTable
                dt = dsHDDSO.Tables(0)
                ' ViewState("SO") = dt
                HDDGDVDetail.DataSource = dsHDDSO.Tables(0)
                HDDGDVDetail.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    'Protected Sub BtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click


    '    Dim objExcel As New Microsoft.Office.Interop.Owc11.Spreadsheet 'Referencing Microsoft Office Web Compenents 11 office 2003'

    '    Dim myRow As DataRow
    '    Dim myColumn As New DataColumn
    '    Dim RowCount As Integer
    '    Dim ColumnCount As Integer
    '    Dim FileName As String = CType(ViewState("Summary"), String) & "_Detail.xls"
    '    Dim FileAndPath As String = "G:\HDDSN\" & FileName
    '    Dim m_dsBOM As DataSet

    '    m_dsBOM = CType(ViewState("SO"), DataSet)
    '    Dim myTable As DataTable = m_dsBOM.Tables(0)
    '    Try


    '        'Add the column headers to the excel sheet'
    '        For Each myColumn In myTable.Columns
    '            ColumnCount += 1
    '            objExcel.ActiveSheet.Cells(1, ColumnCount) = myColumn.ColumnName
    '        Next

    '        ColumnCount = 0
    '        RowCount = 0

    '        'Add the data to the excel sheet'
    '        For Each myColumn In myTable.Columns
    '            ColumnCount += 1
    '            RowCount = 1
    '            For Each myRow In myTable.Rows
    '                RowCount += 1
    '                If ColumnCount = 1 Then
    '                    objExcel.ActiveSheet.Cells(RowCount, ColumnCount) = CType((myRow(myColumn)).ToString, String)
    '                Else
    '                    objExcel.ActiveSheet.Cells(RowCount, ColumnCount) = CType((myRow(myColumn)).ToString, String)
    '                End If
    '            Next
    '        Next

    '        ColumnCount = 0


    '        objExcel.Export(FileAndPath, Microsoft.Office.Interop.Owc11.SheetExportActionEnum.ssExportActionNone)




    '        '-----------------
    '        Response.Clear()
    '        '  Response.ContentType = "application/octet-stream"
    '        Response.ContentType = "application/vnd.ms-excel"
    '        Response.AddHeader("Content-Disposition", "attachment; filename=" & FileName)
    '        '   This command actually transfers the file'
    '        Response.WriteFile(FileAndPath)
    '        'Response.Write(FileName)
    '        Response.Flush()
    '        Response.End()


    '        ''-----------





    '    Catch ex As Exception
    '        '  Session("Exception") = ex
    '        Response.Write(ex.Message)
    '        ' Response.Redirect("ErrorPage.aspx", False)
    '    End Try
    'End Sub


   
End Class
