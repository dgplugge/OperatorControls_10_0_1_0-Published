Imports System.IO

Public Class RemovablePathInfo

    Private mCurrentPath As String
    Public ReadOnly Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
    End Property

    Public Function GetVolume() As String

        GetVolume = "N/A"
        Try
            Dim uDrive = CurrentDriveInfo.Name.ToString.Substring(0, 2)
            Dim disk As System.Management.ManagementObject = New System.Management.ManagementObject("win32_logicaldisk.deviceid=""" + uDrive + """")
            disk.Get()
            GetVolume = disk("VolumeSerialNumber").ToString()
        Catch ex As Exception
            GetVolume = "N/A"
        End Try

    End Function

    Private mSerialNumber = Nothing
    Public ReadOnly Property SerialNumber() As String
        Get
            If mSerialNumber Is Nothing Then mSerialNumber = GetVolume()
            Return mSerialNumber
        End Get
    End Property

    Private Sub GetIdent()

        If CurrentDriveInfo.IsReady Then
            If CurrentDriveInfo.DriveType = DriveType.CDRom Then
                mCurrentIdent = GetVolume()
            Else
                If CurrentConfigInfo IsNot Nothing Then
                    mCurrentIdent = CurrentConfigInfo.Ident
                End If
            End If
        End If

    End Sub

    Private mCurrentIdent As String
    Public ReadOnly Property CurrentIdent() As String
        Get
            If mCurrentIdent = Nothing Then GetIdent
            Return mCurrentIdent
        End Get
    End Property

    Private mCurrentDriveInfo As DriveInfo
    Public ReadOnly Property CurrentDriveInfo() As DriveInfo
        Get
            Return mCurrentDriveInfo
        End Get
    End Property

    Private mCurrentConfigInfo As RemovableConfigInfo
    Public ReadOnly Property CurrentConfigInfo() As RemovableConfigInfo
        Get
            If mCurrentConfigInfo Is Nothing Then
                If CurrentDriveInfo.IsReady Then
                    Dim file = System.IO.Path.Combine(CurrentPath, "MediaConfig.xml")
                    If System.IO.File.Exists(file) Then
                        Dim RemoveableConfigStore = New RemovableExperInfoModel.RemovableConfigStore(file)
                        RemoveableConfigStore.Deserialize()
                        mCurrentConfigInfo = RemoveableConfigStore.CurrentConfigInfo()
                    End If
                End If
            End If
            Return mCurrentConfigInfo
        End Get
    End Property

    Public Sub New(path As String)

        mCurrentPath = path.Trim
        Try
            mCurrentDriveInfo = New DriveInfo(path)
        Catch ex As Exception

        End Try

    End Sub

End Class
