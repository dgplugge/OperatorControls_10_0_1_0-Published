Imports System.IO

Public Class DriveInfoClass

    Private mDriveLetter = Nothing
    Public ReadOnly Property DriveLetter() As String
        Get
            Return mDriveLetter
        End Get
    End Property

    Private mMediaType = Nothing
    Public ReadOnly Property MediaType() As String
        Get
            Return mMediaType
        End Get
    End Property

    Private mInterfaceType = Nothing
    Public ReadOnly Property InterfaceType() As String
        Get
            Return mInterfaceType
        End Get
    End Property

    Private mSerialNumber = Nothing
    Public ReadOnly Property SerialNumber() As String
        Get
            Return mSerialNumber
        End Get
    End Property

    Private mModel = Nothing
    Public ReadOnly Property Model() As String
        Get
            Return mModel
        End Get
    End Property

    Private mErrorFlag As Boolean = False
    Public ReadOnly Property ErrorFlag() As Boolean
        Get
            Return mErrorFlag
        End Get
    End Property

    Private mErrorMessage As String = "N/A"
    Public ReadOnly Property ErrorMessage() As String
        Get
            Return mErrorMessage
        End Get
    End Property

    Private mCurrentDriveInfo = Nothing
    Public ReadOnly Property CurrentDriveInfo() As DriveInfo
        Get
            Return mCurrentDriveInfo
        End Get
    End Property

    Public Sub New(drv As String, sn As String, mt As String, it As String, md As String)

        mDriveLetter = drv
        mSerialNumber = sn
        mMediaType = mt
        mInterfaceType = it
        mModel = md
        Try
            mCurrentDriveInfo = New DriveInfo(drv)
        Catch ex As Exception
            mErrorFlag = True
            mErrorMessage = ex.Message
        End Try

    End Sub

End Class
