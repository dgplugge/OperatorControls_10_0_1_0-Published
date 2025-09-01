Public Class AppointmentSettings

    Private Shared mLocalPath As String = ""
    Public Shared Property LocalPath() As String
        Get
            If LocalConfigDatabase.LocalConfig.KeyExists("ExcelRoot") Then
                mLocalPath = LocalConfigDatabase.LocalConfig.GetValue("ExcelRoot")
            End If
            Return mLocalPath
        End Get
        Set(ByVal value As String)
            If System.IO.Directory.Exists(value) Then
                LocalConfigDatabase.LocalConfig.SetKey("ExcelRoot", value)
            End If
            mLocalPath = value
        End Set
    End Property

    Private Shared mServerPath = Nothing
    Public Shared ReadOnly Property ServerPath() As String
        Get
            If mServerPath Is Nothing Then
                If LocalConfigDatabase.GlobalConfig.KeyExists("ExcelRoot") Then
                    mServerPath = LocalConfigDatabase.GlobalConfig.GetValue("ExcelRoot")
                End If
            End If
            Return mServerPath
        End Get
    End Property

    Private Shared mCurrentPath As String = ""
    Public Shared Property CurrentPath() As String
        Get
            Return mCurrentPath
        End Get
        Set(ByVal value As String)
            mCurrentPath = value
        End Set
    End Property

    Private Shared mLocalFlag As Boolean = False
    Public Shared Property LocalFlag() As Boolean
        Get
            Return mLocalFlag
        End Get
        Set(ByVal value As Boolean)
            mLocalFlag = value
        End Set
    End Property

End Class
