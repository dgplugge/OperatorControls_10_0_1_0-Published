Public Class LocalServerDivaInfo

    Public Sub New(svr As String, path As String)

        mServerPath = path
        mDriveLetter = path.Substring(0, 1)
        mServer = svr

    End Sub

    'Private mComputer As String
    'Public ReadOnly Property Computer() As String
    '    Get
    '        Return mComputer
    '    End Get
    'End Property

    Private mServer As String
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Private mServerPath As String
    Public ReadOnly Property ServerPath() As String
        Get
            Return mServerPath
        End Get
    End Property

    Private mDriveLetter As String
    Public ReadOnly Property DriveLetter() As String
        Get
            Return mDriveLetter
        End Get
    End Property

    Private mValidFlag = Nothing
    Public ReadOnly Property ValidFlag() As Boolean
        Get
            Return mValidFlag
        End Get
    End Property


End Class
