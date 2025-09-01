Imports System.IO

Public Class RemovableDVDInfo

    Private mDVDDrive As String
    Public Property DVDDrive() As String
        Get
            Return mDVDDrive
        End Get
        Set(ByVal value As String)
            mDVDDrive = value
        End Set
    End Property

    Private mDVDDriveExists As Boolean
    Public Property DVDDriveExists() As Boolean
        Get
            Return mDVDDriveExists
        End Get
        Set(ByVal value As Boolean)
            mDVDDriveExists = value
        End Set
    End Property

    Private mDVDInfo As DriveInfo
    Public Property DVDInfo() As DriveInfo
        Get
            Return mDVDInfo
        End Get
        Set(ByVal value As DriveInfo)
            mDVDInfo = value
        End Set
    End Property
    Private Sub ScanDrives()

        Dim allDrives() As DriveInfo = DriveInfo.GetDrives()
        Dim tmpinfo As DriveInfo

        mDVDDrive = "N/A"
        mDVDDriveExists = False
        Try
            For Each tmpinfo In allDrives
                If (tmpinfo.DriveType = DriveType.CDRom) Then
                    mDVDDrive = tmpinfo.Name
                    mDVDDriveExists = True
                    mDVDInfo = tmpinfo
                    Exit Sub
                End If
            Next
        Catch ex As Exception

        End Try


    End Sub

End Class
