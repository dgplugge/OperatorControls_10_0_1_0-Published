Imports System.IO

Public Class DVDLocalDrive

    Private Shared mDVDDrive As String
    Public Shared ReadOnly Property DVDDrive() As String
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mDVDDrive
        End Get
    End Property

    Private Shared mDVDDriveExists = Nothing
    Public Shared ReadOnly Property DVDDriveExists() As Boolean
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mDVDDriveExists
        End Get
    End Property

    Private Shared mCDInfo As DriveInfo
    Public Shared ReadOnly Property CDInfo() As DriveInfo
        Get
            If mDVDDriveExists Is Nothing Then ScanDrives()
            Return mCDInfo
        End Get
    End Property

    Public Shared ReadOnly Property CDReady() As Boolean
        Get
            Return CDInfo.IsReady
        End Get
    End Property

    Public Shared Sub TestSetup()

        mDVDDrive = "D:\DVD Drive"
        mDVDDriveExists = True
        mCDInfo = New DriveInfo("D:\")

    End Sub

    Private Shared Sub ScanDrives()

        ' dgp rev 2/19/08 scan drives for valid locations
        Dim allDrives() As DriveInfo = DriveInfo.GetDrives()
        Dim tmpinfo As DriveInfo

        mDVDDrive = "N/A"
        mDVDDriveExists = False
        Try
            For Each tmpinfo In allDrives
                If (tmpinfo.DriveType = DriveType.CDRom) Then
                    mDVDDrive = tmpinfo.Name
                    mDVDDriveExists = True
                    mCDInfo = tmpinfo
                    Exit Sub
                End If
            Next
        Catch ex As Exception

        End Try
        '        TestSetup

    End Sub

    Public Sub GetVolume()

        Dim uDrive = "C"
        Dim disk As System.Management.ManagementObject = New System.Management.ManagementObject("win32_logicaldisk.deviceid=""" + uDrive + ":""")
        disk.Get()
        Dim SerialNumber As String = disk("VolumeSerialNumber").ToString()

    End Sub


End Class
