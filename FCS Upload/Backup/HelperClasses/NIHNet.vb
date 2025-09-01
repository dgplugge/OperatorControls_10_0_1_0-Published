' Author: Donald G. Plugge
' Date: 2/12/09
' Class: NIH Network specific information
Imports System.Management
Imports System.Web.Security
Imports System.Security.Principal

Public Class NIHNet

    Public Shared UserList As ArrayList
    Public Shared wmiOptions As Management.ConnectionOptions
    Public Shared strComputerName As String = "NT-EIB-10-6B16"


    ' dgp rev 1/18/07
    Public Shared Sub Get_NCIUsers()

        Dim mCIMV2 As String = "\\" & strComputerName & "\root\cimv2:Win32_GroupUser"
        Dim mClass As ManagementClass = New ManagementClass("Win32_GroupUser")
        Dim myScope = New ManagementScope(mCIMV2, wmiOptions)

        UserList = New ArrayList

        '* connect to WMI namespace
        ' attempt connection
        Try
            myScope.Connect()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
            Exit Sub
            ' failure
        End Try

        Dim Parts As New Collection

        If myScope.IsConnected = False Then
            ' connection failed
        Else
            ' successful connection
            Dim QStr2 As String = "Select PartComponent from Win32_GroupUser where GroupComponent=""Win32_Group.Domain='NT-EIB-10-6B16',Name='Flow User'"""
            Dim mQuery As New ObjectQuery(QStr2)

            Dim mSearcher As New ManagementObjectSearcher(myScope, mQuery)

            mClass.Scope = myScope

            Dim PC() As String
            Dim mObj As ManagementObject
            ' loop thru the results and parse out the username without quotes
            For Each mObj In mSearcher.Get
                PC = mObj("PartComponent").ToString.Split("=")
                UserList.Add(PC(2).ToString.Replace("""", ""))
            Next
            If (UserList.Count > 1) Then UserList.Sort()

        End If

    End Sub
End Class
